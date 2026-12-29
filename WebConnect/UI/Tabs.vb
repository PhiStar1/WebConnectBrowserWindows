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
    Private rotation As Single
    Private ReadOnly titleFont As Font = Theme.UiFont(9.5F)
    Private ReadOnly symbolFont As Font = Theme.IconFont(8.5F)
    Private ReadOnly captionFont As Font = Theme.IconFont(7.5F)
    Private WithEvents Spinner As New Timer() With {.Interval = 50}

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
    Private Function TabWidth() As Integer
        'Rechts bleibt immer Platz für den Plus-Knopf und zum Ziehen des Fensters
        Dim room = CaptionRect(HitMinimize).X - S(48) - S(62) - S(40)
        Return Math.Max(S(36), Math.Min(S(226), room \ Math.Max(1, TabCount)))
    End Function
    Public Overrides Function GetTabRect(index As Integer) As Rectangle
        Dim w = TabWidth()
        Return New Rectangle(S(62) + index * w, S(7), w - S(4), S(32))
    End Function
    Private Function CloseRect(index As Integer) As Rectangle
        Dim tab = GetTabRect(index)
        If tab.Width < S(76) Then Return Rectangle.Empty
        Return New Rectangle(tab.Right - S(28), tab.Y + (tab.Height - S(22)) \ 2, S(22), S(22))
    End Function
    Private Function PlusRect() As Rectangle
        Return New Rectangle(S(62) + TabCount * TabWidth(), S(7), S(32), S(32))
    End Function
    Private Function IconRect(index As Integer) As Rectangle
        Dim tab = GetTabRect(index)
        Dim x = If(tab.Width < S(56), tab.X + (tab.Width - S(16)) \ 2, tab.X + S(13))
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
        Return HitCaption
    End Function
    Public ReadOnly Property MenuAnchor As Point
        Get
            Return New Point(MenuRect().X, MenuRect().Bottom + S(4))
        End Get
    End Property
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
        Else
            Dim index = TabIndexAt(e.Location)
            If index < 0 Then Return
            If CloseRect(index).Contains(e.Location) Then
                RaiseEvent CloseTabRequested(TabPages(index))
            Else
                SelectedIndex = index
                OnMouseDown(e)
            End If
        End If
    End Sub
    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Dim index = If(_chromeVisible, TabIndexAt(e.Location), -1)
        Dim close = index >= 0 AndAlso CloseRect(index).Contains(e.Location)
        Dim plus = _chromeVisible AndAlso PlusRect().Contains(e.Location)
        Dim menu = _chromeVisible AndAlso MenuRect().Contains(e.Location)
        If index = hotTab AndAlso close = hotClose AndAlso plus = hotPlus AndAlso menu = hotMenu Then Return
        hotTab = index
        hotClose = close
        hotPlus = plus
        hotMenu = menu
        InvalidateStrip()
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        hotTab = -1
        hotClose = False
        hotPlus = False
        hotMenu = False
        InvalidateStrip()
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
        rotation = (rotation + 5) Mod 360
        Dim any = False
        For i = 0 To TabCount - 1
            If StateOf(TabPages(i)).IsLoading Then
                any = True
                Invalidate(Rectangle.Inflate(IconRect(i), 2, 2))
            End If
        Next
        If Not any Then Spinner.Stop()
    End Sub
    Private Sub InvalidateStrip()
        Invalidate(New Rectangle(0, 0, Width, StripHeight))
    End Sub
    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then Spinner.Dispose()
        MyBase.Dispose(disposing)
    End Sub
#End Region

#Region "Zeichnen"
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Theme.Chrome)
        If Not _chromeVisible Then
            If TabCount = 0 Then PaintEmpty(g)
            Return
        End If
        PaintSheet(g, PageArea())
        If _sidebarWidth > 0 Then PaintSheet(g, SidebarArea)
        If TabCount = 0 Then PaintEmpty(g)
        PaintMenuButton(g)
        For i = 0 To TabCount - 1
            PaintTab(g, i)
        Next
        If hotPlus Then PaintHover(g, PlusRect())
        Theme.DrawGlyph(g, ChrW(&HE710), symbolFont, PlusRect(), Theme.Ink)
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
    Private Sub PaintTab(g As Graphics, index As Integer)
        Dim tab = GetTabRect(index)
        Dim active = index = SelectedIndex
        Dim state = StateOf(TabPages(index))
        Dim radius = tab.Height \ 2
        If active Then
            Theme.DrawShadow(g, tab, radius, S(2))
            Theme.FillRounded(g, tab, radius, Theme.Lifted, If(Theme.IsHighContrast, Theme.Ink, Color.Empty), S(2))
        ElseIf index = hotTab Then
            PaintHover(g, tab)
        End If

        Dim icon = IconRect(index)
        If state.IsLoading Then
            Globe.Draw(g, Rectangle.Inflate(icon, S(1), S(1)), rotation)
        ElseIf state.Favicon IsNot Nothing Then
            If state.FaviconIsDark AndAlso Theme.IsDark Then Theme.FillRounded(g, Rectangle.Inflate(icon, S(2), S(2)), S(10), Theme.OnToast)
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            g.DrawImage(state.Favicon, icon)
        Else
            Theme.DrawGlyph(g, ChrW(&HE774), symbolFont, icon, Theme.Muted)
        End If
        If tab.Width < S(56) Then Return

        Dim close = CloseRect(index)
        Dim showClose = Not close.IsEmpty AndAlso (active OrElse index = hotTab)
        Dim right = If(showClose, close.X - S(4), tab.Right - S(14))
        Dim title = If(TabPages(index).Text = "", _emptyText, Theme.SingleLine(TabPages(index).Text))
        Dim textColor = If(active OrElse index = hotTab, Theme.Ink, Theme.Muted)
        TextRenderer.DrawText(g, title, titleFont, New Rectangle(icon.Right + S(8), tab.Y, Math.Max(0, right - icon.Right - S(8)), tab.Height), textColor,
            TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine)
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
    'Ohne Tabs geht der Globus als Horizont auf. Ein Klick auf das Blatt öffnet einen neuen Tab.
    Private Sub PaintEmpty(g As Graphics)
        Dim area = PageArea()
        Dim state = g.Save()
        Using sheet = Theme.RoundedPath(area, If(_chromeVisible, S(Theme.SheetRadius), 1))
            g.SetClip(sheet)
        End Using
        Dim side = Math.Min(area.Height * 0.9F, area.Width * 0.9F)
        Globe.Draw(g, New RectangleF(area.X + (area.Width - side) / 2.0F, area.Y + area.Height * 0.4F, side, side), 0, area)
        g.Restore(state)
        Using label = Theme.UiFont(11)
            Dim text = TextRenderer.MeasureText(_emptyText, label, Size.Empty, TextFormatFlags.NoPrefix)
            Dim button As New Rectangle(0, 0, text.Width + S(62), S(44))
            button.Location = New Point(area.X + (area.Width - button.Width) \ 2, area.Y + CInt(area.Height * 0.2F) - button.Height \ 2)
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
