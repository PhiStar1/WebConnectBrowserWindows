Imports System.ComponentModel
Imports System.Drawing.Drawing2D

'Basis für TabControls, die ihre Reiter selbst zeichnen und anordnen.
'Das native Steuerelement verwaltet weiterhin Seiten, Auswahl und Bedienungshilfen.
Public MustInherit Class PaintedTabControl
    Inherits TabControl

    Private Const WM_NCHITTEST As Integer = &H84
    Private Const WM_LBUTTONDOWN As Integer = &H201
    Private Const WM_LBUTTONDBLCLK As Integer = &H203

    Protected Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SizeMode = TabSizeMode.Fixed
        ItemSize = New Size(1, 1)
        Font = Theme.UiFont(9.5F)
    End Sub

    Protected Function S(value As Integer) As Integer
        Return LogicalToDeviceUnits(value)
    End Function

    'Bereich der Seiten innerhalb des Steuerelements
    Protected MustOverride Function PageArea() As Rectangle
    Public MustOverride Shadows Function GetTabRect(index As Integer) As Rectangle
    Protected MustOverride Sub OnPrimaryClick(e As MouseEventArgs)

    Public Overrides ReadOnly Property DisplayRectangle As Rectangle
        Get
            Return PageArea()
        End Get
    End Property

    Public Function TabIndexAt(point As Point) As Integer
        For i = 0 To TabCount - 1
            If GetTabRect(i).Contains(point) Then Return i
        Next
        Return -1
    End Function

    'Seiten nach einer Änderung der Maße neu ausrichten
    Protected Sub ArrangePages()
        Dim area = PageArea()
        For Each page As TabPage In TabPages
            If page.Bounds <> area Then page.Bounds = area
            ShapePage(page)
        Next
        Invalidate()
    End Sub
    Protected Overridable Sub ShapePage(page As TabPage)
    End Sub
    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        ArrangePages()
    End Sub
    Protected Overrides Sub OnSelectedIndexChanged(e As EventArgs)
        ArrangePages()
        MyBase.OnSelectedIndexChanged(e)
    End Sub
    Protected Overrides Sub OnControlAdded(e As ControlEventArgs)
        MyBase.OnControlAdded(e)
        AddHandler e.Control.TextChanged, AddressOf PageTextChanged
        ArrangePages()
    End Sub
    Protected Overrides Sub OnControlRemoved(e As ControlEventArgs)
        MyBase.OnControlRemoved(e)
        RemoveHandler e.Control.TextChanged, AddressOf PageTextChanged
        Invalidate()
    End Sub
    Private Sub PageTextChanged(sender As Object, e As EventArgs)
        Invalidate()
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = WM_NCHITTEST Then
            'Sonst meldet das native Steuerelement alles neben seinen eigenen Reitern als durchsichtig
            m.Result = New IntPtr(1)
            Return
        End If
        If m.Msg = WM_LBUTTONDOWN OrElse m.Msg = WM_LBUTTONDBLCLK Then
            'Das native Steuerelement kennt die gezeichneten Reiter nicht
            Dim position = m.LParam.ToInt64()
            Dim x = CInt(position And &HFFFF)
            Dim y = CInt((position >> 16) And &HFFFF)
            OnPrimaryClick(New MouseEventArgs(MouseButtons.Left, 1, x, y, 0))
            Return
        End If
        MyBase.WndProc(m)
    End Sub
End Class

'Zustand eines Browser-Tabs, abgelegt in TabPage.Tag
Public Class TabState
    Public Property Favicon As Image
    'Dunkle Symbole bekommen auf dunklem Grund eine helle Unterlage
    Public Property FaviconIsDark As Boolean
    Public Property IsLoading As Boolean
    'Gerade gezeichneter Platz in der Leiste und Stärke der Hervorhebung in Prozent
    Friend Property Left As Single
    Friend Property Width As Single
    Friend Property Glow As Single
    Friend Property IsPlaced As Boolean
End Class

'Rahmen des Browsers: Tabs, Fensterknöpfe und das Blatt, auf dem die Webseite liegt.
'Die Tabs sitzen in der Titelleiste, die Werkzeugleiste liegt auf derselben Fläche darunter.
Public Class BrowserTabs
    Inherits PaintedTabControl

    Public Const HitClient As Integer = 1
    Public Const HitCaption As Integer = 2
    Public Const HitMinimize As Integer = 8
    Public Const HitMaximize As Integer = 9
    Public Const HitClose As Integer = 20

    Public Event NewTabRequested As EventHandler
    Public Event MenuRequested As EventHandler
    Public Event CloseTabRequested(page As TabPage)

    Private Const StripUnits As Integer = 44
    Private Const ToolbarUnits As Integer = 44
    'Rand um das Blatt
    Private Const InsetUnits As Integer = 6
    'Beginn der Tabs, schmalster Tab und Platz für einen Pfeil zum Blättern
    Private Const TabsUnits As Integer = 62
    Private Const NarrowUnits As Integer = 36
    Private Const ScrollUnits As Integer = 28
    Private _chromeVisible As Boolean = True
    Private _sidebarWidth As Integer
    Private _emptyText As String = ""
    Private _windowActive As Boolean = True
    Private _hotButton As Integer
    Private _buttonDown As Boolean
    Private hotTab As Integer = -1
    Private hotClose As Boolean
    Private hotPlus As Boolean
    Private hotMenu As Boolean
    'Pfeil unter dem Mauszeiger: -1 links, 1 rechts
    Private hotScroll As Integer
    'Erster gezeigter Tab, wenn nicht alle nebeneinander passen
    Private firstTab As Integer
    Private wheelRest As Integer
    'Breite der Tabs, solange nach dem Schließen die Maus noch in der Leiste ist
    Private heldWidth As Integer
    'Zuletzt gezeichneter Stand der Leiste
    Private shownPage As TabPage
    Private shownCount As Integer
    Private plusLeft As Single
    'Hintergrund des gewählten Tabs. Nach einem Wechsel gleitet er vom alten zum neuen.
    Private pill As RectangleF
    Private pillShift As Single
    Private pillGrowth As Single
    'Gedrückter und gezogener Tab. Die Reihenfolge der Seiten ändert sich erst beim Loslassen.
    Private pressedTab As Integer = -1
    Private pressedAt As Integer
    Private grabOffset As Integer
    Private draggedTab As Integer = -1
    Private draggedSlot As Integer
    Private dragPointer As Integer
    Private dragPause As Long
    Private rotation As Single
    Private ReadOnly titleFont As Font = Theme.UiFont(9.5F)
    Private ReadOnly symbolFont As Font = Theme.IconFont(8.5F)
    Private ReadOnly captionFont As Font = Theme.IconFont(7.5F)
    Private WithEvents Spinner As New Timer() With {.Interval = 30}
    Private WithEvents Motion As New Timer() With {.Interval = 10}
    Private ReadOnly clock As New Stopwatch()

#Region "Einstellungen"
    'Im Vollbild werden Tableiste und Werkzeugleiste ausgeblendet
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property ChromeVisible As Boolean
        Get
            Return _chromeVisible
        End Get
        Set(value As Boolean)
            If value = _chromeVisible Then Return
            _chromeVisible = value
            ArrangePages()
        End Set
    End Property
    'Breite des zweiten Blatts rechts neben der Seite (MagicAI Link)
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SidebarWidth As Integer
        Get
            Return _sidebarWidth
        End Get
        Set(value As Integer)
            If value = _sidebarWidth Then Return
            _sidebarWidth = value
            ArrangePages()
        End Set
    End Property
    'Text, wenn kein Tab geöffnet ist, zugleich Titel für noch leere Tabs
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property EmptyText As String
        Get
            Return _emptyText
        End Get
        Set(value As String)
            _emptyText = value
            Invalidate()
        End Set
    End Property
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property WindowActive As Boolean
        Get
            Return _windowActive
        End Get
        Set(value As Boolean)
            _windowActive = value
            InvalidateStrip()
        End Set
    End Property
    Public ReadOnly Property StripHeight As Integer
        Get
            Return S(StripUnits)
        End Get
    End Property
    Public ReadOnly Property ToolbarHeight As Integer
        Get
            Return S(ToolbarUnits)
        End Get
    End Property
#End Region

#Region "Maße"
    Protected Overrides Function PageArea() As Rectangle
        If Not _chromeVisible Then Return New Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height))
        Dim inset = S(InsetUnits)
        Dim top = StripHeight + ToolbarHeight
        Dim side = If(_sidebarWidth > 0, _sidebarWidth + inset, 0)
        Return New Rectangle(inset, top, Math.Max(1, Width - inset * 2 - side), Math.Max(1, Height - top - inset))
    End Function
    Public ReadOnly Property SidebarArea As Rectangle
        Get
            Dim page = PageArea()
            Return New Rectangle(page.Right + S(InsetUnits), page.Y, Math.Max(1, _sidebarWidth), page.Height)
        End Get
    End Property
    Protected Overrides Sub ShapePage(page As TabPage)
        page.Region = If(_chromeVisible, Theme.RoundedRegion(page.Size, S(Theme.SheetRadius)), Nothing)
    End Sub
    Private Function MenuRect() As Rectangle
        Return New Rectangle(S(8), S(7), S(48), S(32))
    End Function
    Private Function CaptionRect(hit As Integer) As Rectangle
        Dim w = S(46)
        Dim slot = If(hit = HitClose, 1, If(hit = HitMaximize, 2, 3))
        Return New Rectangle(Width - slot * w, 0, w, StripHeight)
    End Function
    Private Function TabRoom() As Integer
        'Rechts bleibt immer Platz für den Plus-Knopf und zum Ziehen des Fensters
        Return CaptionRect(HitMinimize).X - S(48) - S(TabsUnits) - S(40)
    End Function
    'Passen die Tabs auch ganz schmal nicht mehr nebeneinander, wird zwischen zwei Pfeilen geblättert
    Private Function Overflows() As Boolean
        Return TabCount > 1 AndAlso TabCount * S(NarrowUnits) > TabRoom()
    End Function
    Private Function VisibleTabs() As Integer
        If Not Overflows() Then Return TabCount
        Return Math.Max(1, (TabRoom() - S(ScrollUnits) * 2) \ S(NarrowUnits))
    End Function
    Private Function FirstVisibleTab() As Integer
        Return Math.Max(0, Math.Min(firstTab, TabCount - VisibleTabs()))
    End Function
    Private Function TabsLeft() As Integer
        Return S(TabsUnits) + If(Overflows(), S(ScrollUnits), 0)
    End Function
    Private Function TabWidth() As Integer
        If Overflows() Then Return Math.Max(S(NarrowUnits), (TabRoom() - S(ScrollUnits) * 2) \ VisibleTabs())
        If heldWidth > 0 AndAlso heldWidth * TabCount <= TabRoom() Then Return heldWidth
        Return Math.Max(S(NarrowUnits), Math.Min(S(226), TabRoom() \ Math.Max(1, TabCount)))
    End Function
    'Beim Ziehen rücken die anderen Tabs schon zur Seite
    Private Function SlotOf(index As Integer) As Integer
        If draggedTab < 0 Then Return index
        If index = draggedTab Then Return draggedSlot
        If index > draggedTab AndAlso index <= draggedSlot Then Return index - 1
        If index < draggedTab AndAlso index >= draggedSlot Then Return index + 1
        Return index
    End Function
    'Endgültiger Platz des Tabs, auch wenn er noch dorthin gleitet. Leer, wenn er gerade weggeblättert ist.
    Public Overrides Function GetTabRect(index As Integer) As Rectangle
        Dim place = SlotOf(index) - FirstVisibleTab()
        If place < 0 OrElse place >= VisibleTabs() Then Return Rectangle.Empty
        Dim w = TabWidth()
        Return New Rectangle(TabsLeft() + place * w, S(7), w - S(4), S(32))
    End Function
    'Platz, an dem der Tab im Moment gezeichnet wird
    Private Function ShownRect(index As Integer) As Rectangle
        Dim state = StateOf(TabPages(index))
        Dim x = CInt(state.Left)
        Return New Rectangle(x, S(7), Math.Max(0, CInt(state.Left + state.Width) - x - S(4)), S(32))
    End Function
    Private Function ScrollRect(direction As Integer) As Rectangle
        If Not Overflows() Then Return Rectangle.Empty
        Return New Rectangle(If(direction < 0, S(TabsUnits) - S(2), TabsLeft() + VisibleTabs() * TabWidth() - S(2)), S(10), S(26), S(26))
    End Function
    Private Function CanScroll(direction As Integer) As Boolean
        Return If(direction < 0, FirstVisibleTab() > 0, FirstVisibleTab() + VisibleTabs() < TabCount)
    End Function
    Private Sub ScrollTabs(count As Integer)
        firstTab = Math.Max(0, Math.Min(FirstVisibleTab() + count, TabCount - VisibleTabs()))
        UpdateHover(PointToClient(MousePosition))
        StartMoving()
    End Sub
    Private Sub ShowSelectedTab()
        Dim first = FirstVisibleTab()
        If SelectedIndex >= 0 Then first = Math.Max(SelectedIndex - VisibleTabs() + 1, Math.Min(first, SelectedIndex))
        firstTab = first
    End Sub
    Private Function CloseRect(tab As Rectangle) As Rectangle
        If tab.Width < S(76) Then Return Rectangle.Empty
        Return New Rectangle(tab.Right - S(28), tab.Y + (tab.Height - S(22)) \ 2, S(22), S(22))
    End Function
    Private Function PlusRect() As Rectangle
        Return New Rectangle(TabsLeft() + VisibleTabs() * TabWidth() + If(Overflows(), S(ScrollUnits), 0), S(7), S(32), S(32))
    End Function
    'Schmale Tabs zeigen ihr Symbol in der Mitte, breite am Anfang. Dazwischen wandert es.
    Private Function IconRect(tab As Rectangle) As Rectangle
        Dim part = Math.Max(0, Math.Min(1, (tab.Width - S(60)) / S(24)))
        Dim x = tab.X + CInt((1 - part) * (tab.Width - S(16)) / 2 + part * S(13))
        Return New Rectangle(x, tab.Y + (tab.Height - S(16)) \ 2, S(16), S(16))
    End Function

    'Sagt dem Fenster, was unter dem Mauszeiger liegt (Titelleiste, Fensterknopf oder Inhalt)
    Public Function ChromeHitTest(point As Point) As Integer
        If Not _chromeVisible OrElse point.Y >= StripHeight + ToolbarHeight Then Return HitClient
        'Freie Stellen der Werkzeugleiste verschieben das Fenster ebenfalls
        If point.Y >= StripHeight Then Return HitCaption
        For Each hit In {HitClose, HitMaximize, HitMinimize}
            If CaptionRect(hit).Contains(point) Then Return hit
        Next
        If MenuRect().Contains(point) OrElse PlusRect().Contains(point) OrElse TabIndexAt(point) >= 0 Then Return HitClient
        If ScrollRect(-1).Contains(point) OrElse ScrollRect(1).Contains(point) Then Return HitClient
        Return HitCaption
    End Function
    Public ReadOnly Property MenuAnchor As Point
        Get
            Return New Point(MenuRect().X, MenuRect().Bottom + S(4))
        End Get
    End Property
#End Region

#Region "Bewegung"
    'Alles gleitet an seinen Platz. Der Abstand zum Ziel schrumpft mit jedem Bild um denselben Anteil,
    'deshalb darf sich das Ziel mitten in der Bewegung ändern, ohne dass sie stockt.
    Private Sub StartMoving()
        If Not Theme.AnimationsEnabled Then Glide(1)
        InvalidateStrip()
        If Motion.Enabled Then Return
        clock.Restart()
        Motion.Start()
    End Sub
    Private Sub Motion_Tick(sender As Object, e As EventArgs) Handles Motion.Tick
        'War das Programm kurz beschäftigt, läuft die Bewegung danach weiter statt ans Ende zu springen
        Dim elapsed = Math.Min(32, clock.ElapsedMilliseconds)
        clock.Restart()
        If draggedTab >= 0 Then ScrollWhileDragging(elapsed)
        Dim moving = Glide(If(Theme.AnimationsEnabled, 1 - Math.Exp(-elapsed / 45), 1))
        If Not moving AndAlso draggedTab < 0 Then Motion.Stop()
        InvalidateStrip()
    End Sub
    'Bringt alles um den angegebenen Anteil näher ans Ziel. Falsch, sobald alles angekommen ist.
    Private Function Glide(share As Double) As Boolean
        Dim moving = False
        Dim w = TabWidth()
        For i = 0 To TabCount - 1
            Dim state = StateOf(TabPages(i))
            If i = draggedTab Then
                state.Left = DraggedLeft()
            Else
                state.Left = Approach(state.Left, TabsLeft() + (SlotOf(i) - FirstVisibleTab()) * w, share, moving)
            End If
            state.Width = Approach(state.Width, w, share, moving)
            state.Glow = Approach(state.Glow, If(i = hotTab, 100, 0), share, moving)
        Next
        plusLeft = Approach(plusLeft, PlusRect().X, share, moving)
        pillShift = Approach(pillShift, 0, share, moving)
        pillGrowth = Approach(pillGrowth, 0, share, moving)
        Return moving
    End Function
    Private Shared Function Approach(value As Single, goal As Single, share As Double, ByRef moving As Boolean) As Single
        If Math.Abs(goal - value) < 0.5F Then Return goal
        moving = True
        Return CSng(value + (goal - value) * share)
    End Function
    'Gleicht die Leiste mit den Seiten ab. Vor dem Zeichnen, weil das native Steuerelement nicht jede Auswahl meldet.
    Private Sub SyncTabs()
        Dim page = SelectedTab
        If page Is shownPage AndAlso TabCount = shownCount Then Return
        If TabCount <> shownCount Then
            pressedTab = -1
            draggedTab = -1
            If TabCount > shownCount Then heldWidth = 0
        End If
        If page IsNot shownPage Then ShowSelectedTab()
        'Neue Tabs wachsen neben ihrem Nachbarn aus dem Nichts
        Dim right As Single = TabsLeft()
        For Each tab As TabPage In TabPages
            Dim state = StateOf(tab)
            If Not state.IsPlaced Then
                state.Left = right
                state.Width = 0
                state.IsPlaced = True
            End If
            right = state.Left + state.Width
        Next
        If page IsNot Nothing AndAlso page IsNot shownPage Then
            Dim state = StateOf(page)
            pillShift = If(shownPage Is Nothing, 0, pill.X - state.Left)
            pillGrowth = If(shownPage Is Nothing, 0, pill.Width - state.Width)
        End If
        shownPage = page
        shownCount = TabCount
        StartMoving()
    End Sub
    'Setzt einen Tab an eine andere Stelle, ohne seine Seite neu zu laden
    Public Sub MoveTab(index As Integer, target As Integer)
        If index = target OrElse index < 0 OrElse target < 0 OrElse index >= TabCount OrElse target >= TabCount Then Return
        Dim selected = SelectedTab
        Dim moved = TabPages(index)
        Dim direction = Math.Sign(target - index)
        For i = index To target - direction Step direction
            TabPages(i) = TabPages(i + direction)
        Next
        TabPages(target) = moved
        'RemoveAt geht nach der Reihenfolge der Steuerelemente, sie muss also dieselbe sein
        For i = 0 To TabCount - 1
            Controls.SetChildIndex(TabPages(i), i)
        Next
        SelectedTab = selected
        ShowSelectedTab()
        StartMoving()
    End Sub

    Private Sub DragTab(e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then
            EndDrag(False)
            Return
        End If
        If draggedTab < 0 Then
            If TabCount < 2 OrElse Math.Abs(e.X - pressedAt) < S(6) Then Return
            draggedTab = pressedTab
            draggedSlot = pressedTab
            pillShift = 0
            pillGrowth = 0
        End If
        dragPointer = e.X - grabOffset
        PlaceDraggedTab()
        StartMoving()
    End Sub
    Private Function DraggedLeft() As Integer
        Return Math.Max(TabsLeft(), Math.Min(dragPointer, TabsLeft() + (VisibleTabs() - 1) * TabWidth()))
    End Function
    Private Sub PlaceDraggedTab()
        Dim place = CInt((DraggedLeft() - TabsLeft()) / TabWidth())
        draggedSlot = Math.Max(0, Math.Min(TabCount - 1, FirstVisibleTab() + place))
    End Sub
    'Am Rand einer vollen Leiste blättert der gezogene Tab weiter
    Private Sub ScrollWhileDragging(elapsed As Long)
        Dim direction = 0
        If dragPointer < TabsLeft() - S(8) Then direction = -1
        If dragPointer > TabsLeft() + (VisibleTabs() - 1) * TabWidth() + S(8) Then direction = 1
        If direction = 0 OrElse Not Overflows() OrElse Not CanScroll(direction) Then
            dragPause = 0
            Return
        End If
        dragPause += elapsed
        If dragPause < 180 Then Return
        dragPause = 0
        firstTab = FirstVisibleTab() + direction
        PlaceDraggedTab()
    End Sub
    Private Sub EndDrag(keepPlace As Boolean)
        Dim index = draggedTab
        Dim target = draggedSlot
        pressedTab = -1
        draggedTab = -1
        Capture = False
        If index < 0 Then Return
        If keepPlace Then MoveTab(index, target)
        StartMoving()
    End Sub
    Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
        MyBase.OnMouseCaptureChanged(e)
        If pressedTab >= 0 AndAlso Not Capture Then EndDrag(False)
    End Sub
    'Nach dem Schließen ist der Nachbar gewählt. Das native Steuerelement springt sonst zum ersten Tab.
    Protected Overrides Sub OnControlRemoved(e As ControlEventArgs)
        Dim index = TabPages.IndexOf(DirectCast(e.Control, TabPage))
        If index >= 0 AndAlso index = SelectedIndex AndAlso TabCount > 1 AndAlso Not Disposing Then
            SelectedIndex = If(index < TabCount - 1, index + 1, index - 1)
        End If
        MyBase.OnControlRemoved(e)
    End Sub
#End Region

#Region "Maus"
    Public Sub HoverCaptionButton(hit As Integer, pressed As Boolean)
        If hit = _hotButton AndAlso pressed = _buttonDown Then Return
        _hotButton = hit
        _buttonDown = pressed
        InvalidateStrip()
    End Sub
    'Beim Tabwechsel den Fokus direkt an die Seite geben. Sonst springt er wie bei der Tabulatortaste auf deren ersten Link.
    Protected Overrides Sub OnSelecting(e As TabControlCancelEventArgs)
        MyBase.OnSelecting(e)
        If Not e.Cancel AndAlso e.TabPage IsNot Nothing AndAlso e.TabPage.HasChildren Then e.TabPage.Controls(0).TabStop = False
    End Sub
    'Beim Ändern der Fenstergröße folgen die Tabs sofort
    Protected Overrides Sub OnResize(e As EventArgs)
        heldWidth = 0
        ShowSelectedTab()
        Glide(1)
        MyBase.OnResize(e)
    End Sub
    Protected Overrides Sub OnSelectedIndexChanged(e As EventArgs)
        MyBase.OnSelectedIndexChanged(e)
        If SelectedTab Is Nothing OrElse Not SelectedTab.HasChildren Then Return
        SelectedTab.Controls(0).TabStop = True
        If ContainsFocus Then SelectedTab.Controls(0).Focus()
    End Sub
    Protected Overrides Sub OnPrimaryClick(e As MouseEventArgs)
        If TabCount = 0 AndAlso PageArea().Contains(e.Location) Then
            RaiseEvent NewTabRequested(Me, EventArgs.Empty)
        ElseIf Not _chromeVisible Then
            Return
        ElseIf MenuRect().Contains(e.Location) Then
            RaiseEvent MenuRequested(Me, EventArgs.Empty)
        ElseIf PlusRect().Contains(e.Location) Then
            RaiseEvent NewTabRequested(Me, EventArgs.Empty)
        ElseIf ScrollRect(-1).Contains(e.Location) Then
            ScrollTabs(-Math.Max(1, VisibleTabs() - 1))
        ElseIf ScrollRect(1).Contains(e.Location) Then
            ScrollTabs(Math.Max(1, VisibleTabs() - 1))
        Else
            Dim index = TabIndexAt(e.Location)
            If index < 0 Then Return
            If CloseRect(GetTabRect(index)).Contains(e.Location) Then
                'Breite halten, damit der nächste Tab mit seinem Kreuz unter die Maus rückt
                heldWidth = TabWidth()
                RaiseEvent CloseTabRequested(TabPages(index))
            Else
                SelectedIndex = index
                pressedTab = index
                pressedAt = e.X
                grabOffset = e.X - GetTabRect(index).X
                Capture = True
            End If
        End If
    End Sub
    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        If pressedTab >= 0 Then DragTab(e) Else UpdateHover(e.Location)
    End Sub
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        'Die mittlere Taste schließt den Tab
        If e.Button = MouseButtons.Middle AndAlso TabIndexAt(e.Location) >= 0 Then heldWidth = TabWidth()
        MyBase.OnMouseDown(e)
    End Sub
    Private Sub UpdateHover(point As Point)
        Dim index = If(_chromeVisible, TabIndexAt(point), -1)
        Dim close = index >= 0 AndAlso CloseRect(GetTabRect(index)).Contains(point)
        Dim plus = _chromeVisible AndAlso PlusRect().Contains(point)
        Dim menu = _chromeVisible AndAlso MenuRect().Contains(point)
        Dim arrow = If(Not _chromeVisible, 0, If(ScrollRect(-1).Contains(point), -1, If(ScrollRect(1).Contains(point), 1, 0)))
        If index = hotTab AndAlso close = hotClose AndAlso plus = hotPlus AndAlso menu = hotMenu AndAlso arrow = hotScroll Then Return
        hotTab = index
        hotClose = close
        hotPlus = plus
        hotMenu = menu
        hotScroll = arrow
        StartMoving()
    End Sub
    'Das Mausrad blättert durch die Tabs, eine Raste um drei. Touchpads melden kleinere Schritte.
    Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
        MyBase.OnMouseWheel(e)
        If Not _chromeVisible OrElse e.Y >= StripHeight OrElse Not Overflows() Then Return
        wheelRest += e.Delta
        Dim count = wheelRest \ 40
        wheelRest -= count * 40
        If count <> 0 Then ScrollTabs(-count)
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        hotTab = -1
        hotClose = False
        hotPlus = False
        hotMenu = False
        hotScroll = 0
        heldWidth = 0
        StartMoving()
    End Sub
    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = &H84 Then 'WM_NCHITTEST
            Dim position = m.LParam.ToInt64()
            Dim point = PointToClient(New Point(CShort(SignedWord(position)), CShort(SignedWord(position >> 16))))
            Dim window = FindForm()
            Dim atEdge = window IsNot Nothing AndAlso window.WindowState = FormWindowState.Normal AndAlso _chromeVisible AndAlso point.Y < S(5)
            'Titelleiste und Fensterknöpfe gehören dem Fenster, nicht dem TabControl
            m.Result = New IntPtr(If(atEdge OrElse ChromeHitTest(point) <> HitClient, -1, HitClient))
            Return
        End If
        If m.Msg = &H202 AndAlso pressedTab >= 0 Then EndDrag(True) 'WM_LBUTTONUP
        MyBase.WndProc(m)
    End Sub
    Friend Shared Function SignedWord(value As Long) As Integer
        Dim word = CInt(value And &HFFFF)
        Return If(word > 32767, word - 65536, word)
    End Function
#End Region

#Region "Zustand der Tabs"
    Public Shared Function StateOf(page As TabPage) As TabState
        Dim state = TryCast(page.Tag, TabState)
        If state Is Nothing Then
            state = New TabState()
            page.Tag = state
        End If
        Return state
    End Function
    Public Sub SetLoading(page As TabPage, loading As Boolean)
        StateOf(page).IsLoading = loading
        If loading AndAlso Theme.AnimationsEnabled Then Spinner.Start()
        InvalidateStrip()
    End Sub
    Private Shared Function IsDark(picture As Bitmap) As Boolean
        If picture Is Nothing Then Return False
        Dim brightness As Single
        Dim count As Integer
        For x = 0 To picture.Width - 1 Step Math.Max(1, picture.Width \ 16)
            For y = 0 To picture.Height - 1 Step Math.Max(1, picture.Height \ 16)
                Dim pixel = picture.GetPixel(x, y)
                If pixel.A < 128 Then Continue For
                brightness += pixel.GetBrightness()
                count += 1
            Next
        Next
        Return count > 0 AndAlso brightness / count < 0.3F
    End Function
    Public Sub SetFavicon(page As TabPage, icon As Image)
        Dim state = StateOf(page)
        Dim old = state.Favicon
        state.Favicon = icon
        state.FaviconIsDark = IsDark(TryCast(icon, Bitmap))
        old?.Dispose()
        InvalidateStrip()
    End Sub
    Private Sub Spinner_Tick(sender As Object, e As EventArgs) Handles Spinner.Tick
        rotation = (rotation + 3.5F) Mod 360
        Dim any = False
        For i = 0 To TabCount - 1
            If StateOf(TabPages(i)).IsLoading Then
                any = True
                Invalidate(Rectangle.Inflate(IconRect(ShownRect(i)), S(2), S(2)))
            End If
        Next
        If Not any Then Spinner.Stop()
    End Sub
    Private Sub InvalidateStrip()
        Invalidate(New Rectangle(0, 0, Width, StripHeight))
    End Sub
    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            Spinner.Dispose()
            Motion.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub
#End Region

#Region "Zeichnen"
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        SyncTabs()
        g.Clear(Theme.Chrome)
        If Not _chromeVisible Then
            If TabCount = 0 Then PaintEmpty(g)
            Return
        End If
        'Solange sich nur die Tabs bewegen, bleibt das Blatt unberührt
        If e.ClipRectangle.Bottom > StripHeight + ToolbarHeight \ 2 Then
            PaintSheet(g, PageArea())
            If _sidebarWidth > 0 Then PaintSheet(g, SidebarArea)
            If TabCount = 0 Then PaintEmpty(g)
        End If
        PaintMenuButton(g)
        PaintTabs(g)
        If Overflows() Then
            PaintScrollButton(g, -1, ChrW(&HE76B))
            PaintScrollButton(g, 1, ChrW(&HE76C))
        End If
        Dim plus = PlusRect()
        plus.X = CInt(plusLeft)
        If hotPlus Then PaintHover(g, plus)
        Theme.DrawGlyph(g, ChrW(&HE710), symbolFont, plus, Theme.Ink)
        PaintCaptionButton(g, HitMinimize, ChrW(&HE921))
        PaintCaptionButton(g, HitMaximize, If(FindForm()?.WindowState = FormWindowState.Maximized, ChrW(&HE923), ChrW(&HE922)))
        PaintCaptionButton(g, HitClose, ChrW(&HE8BB))
    End Sub
    Private Sub PaintSheet(g As Graphics, area As Rectangle)
        Dim radius = S(Theme.SheetRadius)
        Theme.DrawShadow(g, area, radius, S(3))
        Theme.FillRounded(g, Rectangle.Inflate(area, S(1), S(1)), radius + S(1), Theme.Line)
        Theme.FillRounded(g, area, radius, Theme.Surface)
    End Sub
    Private Sub PaintHover(g As Graphics, area As Rectangle)
        Theme.FillRounded(g, area, area.Height \ 2, Theme.Tint(Theme.Chrome, 0.08F), If(Theme.IsHighContrast, Theme.Ink, Color.Empty), S(2))
    End Sub
    Private Sub PaintMenuButton(g As Graphics)
        Dim area = MenuRect()
        If hotMenu Then PaintHover(g, area)
        Globe.Draw(g, New RectangleF(area.X + S(5), area.Y + S(5), S(22), S(22)), 0)
        Theme.DrawGlyph(g, ChrW(&HE70D), captionFont, New Rectangle(area.X + S(29), area.Y, S(14), area.Height), Theme.Muted)
    End Sub
    Private Sub PaintScrollButton(g As Graphics, direction As Integer, glyph As String)
        Dim area = ScrollRect(direction)
        Dim enabled = CanScroll(direction)
        If enabled AndAlso hotScroll = direction Then PaintHover(g, area)
        Theme.DrawGlyph(g, glyph, captionFont, area, If(enabled, Theme.Ink, Theme.LineStrong))
    End Sub
    Private Sub PaintTabs(g As Graphics)
        If TabCount = 0 Then Return
        Dim clip = g.Save()
        Dim left = TabsLeft() - S(3)
        Dim right = If(Overflows(), TabsLeft() + VisibleTabs() * TabWidth(), CaptionRect(HitMinimize).X)
        g.SetClip(New Rectangle(left, 0, Math.Max(1, right - left), StripHeight), CombineMode.Intersect)
        For i = 0 To TabCount - 1
            PaintGlow(g, i)
        Next
        'Beim Wechsel gleitet der Hintergrund unter den Symbolen durch, ein gezogener Tab liegt dagegen oben
        If draggedTab < 0 Then PaintPill(g)
        For i = 0 To TabCount - 1
            If i <> SelectedIndex Then PaintTab(g, i)
        Next
        If draggedTab >= 0 Then PaintPill(g)
        If SelectedIndex >= 0 Then PaintTab(g, SelectedIndex)
        g.Restore(clip)
    End Sub
    Private Sub PaintGlow(g As Graphics, index As Integer)
        Dim tab = ShownRect(index)
        Dim glow = StateOf(TabPages(index)).Glow
        If index = SelectedIndex OrElse glow <= 1 OrElse tab.Width < S(8) Then Return
        Theme.FillRounded(g, tab, tab.Height \ 2, Theme.Tint(Theme.Chrome, 0.0008F * glow), If(Theme.IsHighContrast, Theme.Ink, Color.Empty), S(2))
    End Sub
    Private Sub PaintPill(g As Graphics)
        If SelectedIndex < 0 Then Return
        Dim state = StateOf(TabPages(SelectedIndex))
        pill = New RectangleF(state.Left + pillShift, 0, state.Width + pillGrowth, 0)
        Dim x = CInt(pill.X)
        Dim area As New Rectangle(x, S(7), CInt(pill.Right) - x - S(4), S(32))
        If area.Width < S(8) Then Return
        Theme.DrawShadow(g, area, area.Height \ 2, S(2))
        Theme.FillRounded(g, area, area.Height \ 2, Theme.Lifted, If(Theme.IsHighContrast, Theme.Ink, Color.Empty), S(2))
    End Sub
    Private Sub PaintTab(g As Graphics, index As Integer)
        Dim tab = ShownRect(index)
        If tab.Width < S(8) OrElse tab.Right < 0 OrElse tab.X > Width Then Return
        Dim active = index = SelectedIndex
        Dim state = StateOf(TabPages(index))
        'Während ein Tab wächst, ragt sein Inhalt nicht heraus
        Dim clip = g.Save()
        If tab.Width < S(32) Then g.SetClip(tab, CombineMode.Intersect)

        Dim icon = IconRect(tab)
        If state.IsLoading Then
            Globe.Draw(g, Rectangle.Inflate(icon, S(1), S(1)), rotation)
        ElseIf state.Favicon IsNot Nothing Then
            If state.FaviconIsDark AndAlso Theme.IsDark Then Theme.FillRounded(g, Rectangle.Inflate(icon, S(2), S(2)), S(10), Theme.OnToast)
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            g.DrawImage(state.Favicon, icon)
        Else
            Theme.DrawGlyph(g, ChrW(&HE774), symbolFont, icon, Theme.Muted)
        End If
        g.Restore(clip)

        Dim close = CloseRect(tab)
        Dim showClose = Not close.IsEmpty AndAlso (active OrElse index = hotTab)
        Dim room = If(showClose, close.X - S(4), tab.Right - S(14)) - icon.Right - S(8)
        If room >= S(16) Then
            Dim title = If(TabPages(index).Text = "", _emptyText, Theme.SingleLine(TabPages(index).Text))
            TextRenderer.DrawText(g, title, titleFont, New Rectangle(icon.Right + S(8), tab.Y, room, tab.Height), If(active OrElse index = hotTab, Theme.Ink, Theme.Muted),
                TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine Or TextFormatFlags.PreserveGraphicsClipping)
        End If
        If showClose Then
            If index = hotTab AndAlso hotClose Then Theme.FillRounded(g, close, close.Height \ 2, Theme.Tint(If(active, Theme.Lifted, Theme.Chrome), If(active, 0.1F, 0.18F)))
            Theme.DrawGlyph(g, ChrW(&HE8BB), captionFont, close, Theme.Ink)
        End If
    End Sub
    Private Sub PaintCaptionButton(g As Graphics, hit As Integer, glyph As String)
        Dim area = CaptionRect(hit)
        Dim color = If(_windowActive, Theme.Ink, Theme.LineStrong)
        If _hotButton = hit Then
            Using b As New SolidBrush(If(hit = HitClose, Theme.CloseHover, Theme.Tint(Theme.Chrome, 0.08F)))
                g.FillRectangle(b, area)
            End Using
            color = If(hit = HitClose, Color.White, Theme.Ink)
        End If
        Theme.DrawGlyph(g, glyph, captionFont, area, color)
    End Sub
    'Ohne Tabs steht das Logo in der Mitte. Ein Klick auf das Blatt öffnet einen neuen Tab.
    Private Sub PaintEmpty(g As Graphics)
        Dim area = PageArea()
        Dim side = Math.Min(S(280), CInt(Math.Min(area.Width, area.Height) * 0.42F))
        Dim gap = Math.Min(S(36), side \ 4)
        Dim top = area.Y + (area.Height - side - gap - S(44)) \ 2
        Globe.Draw(g, New RectangleF(area.X + (area.Width - side) \ 2, top, side, side), 0)
        Using label = Theme.UiFont(11)
            Dim text = TextRenderer.MeasureText(_emptyText, label, Size.Empty, TextFormatFlags.NoPrefix)
            Dim button As New Rectangle(0, 0, text.Width + S(62), S(44))
            button.Location = New Point(area.X + (area.Width - button.Width) \ 2, top + side + gap)
            Theme.FillRounded(g, button, button.Height \ 2, Theme.Accent)
            Theme.DrawGlyph(g, ChrW(&HE710), symbolFont, New Rectangle(button.X + S(16), button.Y, S(20), button.Height), Theme.OnAccent)
            TextRenderer.DrawText(g, _emptyText, label, New Rectangle(button.X + S(38), button.Y, text.Width, button.Height), Theme.OnAccent, TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        End Using
    End Sub
#End Region
End Class

'Fläche der Werkzeugleiste. Freie Stellen verhalten sich wie eine Titelleiste.
Public Class ChromeBar
    Inherits Panel

    Protected Overrides Sub WndProc(ByRef m As Message)
        MyBase.WndProc(m)
        If m.Msg = &H84 Then m.Result = New IntPtr(-1) 'WM_NCHITTEST an die Tableiste weiterreichen
    End Sub
End Class

'Einstellungen: links der Rahmen mit der Navigation, rechts die gewählte Seite mit Überschrift.
'Das Symbol eines Eintrags steht in dessen Tag, "*" zeichnet den MagicAI-Stern.
Public Class SideTabs
    Inherits PaintedTabControl

    Private Const HeadUnits As Integer = 64
    Private hotTab As Integer = -1
    Private ReadOnly itemFont As Font = Theme.UiFont(10)
    Private ReadOnly windowFont As Font = Theme.HeadingFont(15)
    Private ReadOnly pageFont As Font = Theme.HeadingFont(15)
    Private ReadOnly symbolFont As Font = Theme.IconFont(11)

    'Breite der Navigation, richtet sich nach dem längsten Eintrag
    Private Function RailWidth() As Integer
        Dim widest = S(204)
        For Each page As TabPage In TabPages
            widest = Math.Max(widest, TextRenderer.MeasureText(page.Text, itemFont).Width + S(58))
        Next
        Return widest + S(24)
    End Function
    Protected Overrides Function PageArea() As Rectangle
        Dim rail = RailWidth()
        Return New Rectangle(rail, S(HeadUnits), Math.Max(1, Width - rail), Math.Max(1, Height - S(HeadUnits)))
    End Function
    Public Overrides Function GetTabRect(index As Integer) As Rectangle
        Return New Rectangle(S(12), S(HeadUnits) + index * S(42), RailWidth() - S(24), S(38))
    End Function
    Protected Overrides Sub OnPrimaryClick(e As MouseEventArgs)
        Dim index = TabIndexAt(e.Location)
        If index < 0 Then
            If e.Y < S(HeadUnits) Then TryCast(FindForm(), ModernForm)?.StartDrag(e)
            Return
        End If
        SelectedIndex = index
        Focus()
    End Sub
    Protected Overrides Sub OnControlAdded(e As ControlEventArgs)
        MyBase.OnControlAdded(e)
        e.Control.BackColor = Theme.Surface
        e.Control.ForeColor = Theme.Ink
        AddHandler e.Control.TextChanged, Sub() ArrangePages()
    End Sub
    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Dim index = TabIndexAt(e.Location)
        If index = hotTab Then Return
        hotTab = index
        Cursor = If(index >= 0, Cursors.Hand, Cursors.Default)
        Invalidate()
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        hotTab = -1
        Invalidate()
    End Sub
    Protected Overrides Function ProcessDialogKey(keyData As Keys) As Boolean
        If Focused AndAlso (keyData = Keys.Down OrElse keyData = Keys.Up) Then
            Dim target = SelectedIndex + If(keyData = Keys.Down, 1, -1)
            If target >= 0 AndAlso target < TabCount Then SelectedIndex = target
            Return True
        End If
        Return MyBase.ProcessDialogKey(keyData)
    End Function
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Dim rail = RailWidth()
        Const Flags = TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding
        g.Clear(Theme.Surface)
        Using b As New SolidBrush(Theme.Chrome)
            g.FillRectangle(b, 0, 0, rail, Height)
        End Using
        TextRenderer.DrawText(g, FindForm()?.Text, windowFont, New Rectangle(S(26), 0, rail - S(32), S(HeadUnits)), Theme.Ink, Flags)
        If SelectedTab IsNot Nothing Then
            TextRenderer.DrawText(g, SelectedTab.Text, pageFont, New Rectangle(rail + S(28), 0, Width - rail - S(84), S(HeadUnits)), Theme.Ink, Flags)
        End If
        For i = 0 To TabCount - 1
            Dim tab = GetTabRect(i)
            Dim active = i = SelectedIndex
            If active Then
                Dim ring = If(Focused AndAlso ShowFocusCues OrElse Theme.IsHighContrast, Theme.Ink, Color.Empty)
                Theme.FillRounded(g, tab, tab.Height \ 2, Theme.Lifted, ring, S(2))
            ElseIf i = hotTab Then
                Theme.FillRounded(g, tab, tab.Height \ 2, Theme.Tint(Theme.Chrome, 0.07F))
            End If
            Dim symbol = TryCast(TabPages(i).Tag, String)
            Dim place As New Rectangle(tab.X + S(14), tab.Y + (tab.Height - S(18)) \ 2, S(18), S(18))
            If symbol = "*" Then
                Theme.DrawSpark(g, Rectangle.Inflate(place, -S(1), -S(1)), If(active, Theme.Accent, Theme.Muted), If(active, Theme.SwitchOn, Theme.Muted))
            ElseIf symbol <> "" Then
                Theme.DrawGlyph(g, symbol, symbolFont, place, If(active, Theme.Accent, Theme.Muted))
            End If
            TextRenderer.DrawText(g, TabPages(i).Text, itemFont, New Rectangle(tab.X + S(42), tab.Y, tab.Width - S(50), tab.Height), Theme.Ink, Flags)
        Next
    End Sub
End Class
