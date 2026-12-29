Imports System.Runtime.InteropServices

'Hauptfenster ohne eigene Titelleiste: Die Tabs reichen bis an den oberen Rand.
'Schatten, Größenänderung, Andocken und Snap-Layouts kommen weiterhin von Windows.
Public Class BrowserWindow
    Inherits Form
    Implements IThemedWindow

    Private PaletteInUse As Color() = Theme.Palette

    Private Const WM_NCCALCSIZE As Integer = &H83
    Private Const WM_NCHITTEST As Integer = &H84
    Private Const WM_NCMOUSEMOVE As Integer = &HA0
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const WM_NCLBUTTONUP As Integer = &HA2
    Private Const WM_NCLBUTTONDBLCLK As Integer = &HA3
    Private Const WM_NCMOUSELEAVE As Integer = &H2A2

    'Welcher Teil des Fensters liegt unter diesem Punkt?
    Protected Overridable Function ChromeHitTest(point As Point) As Integer
        Return BrowserTabs.HitClient
    End Function
    'Maus über oder auf einem Fensterknopf (0 = keiner)
    Protected Overridable Sub ChromeHover(hit As Integer, pressed As Boolean)
    End Sub

    Private Shared Function IsCaptionButton(hit As Integer) As Boolean
        Return hit = BrowserTabs.HitMinimize OrElse hit = BrowserTabs.HitMaximize OrElse hit = BrowserTabs.HitClose
    End Function

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        Theme.StyleTitleBar(Handle, Theme.Chrome, Theme.Ink)
    End Sub
    Public Overridable Sub ApplyTheme() Implements IThemedWindow.ApplyTheme
        Theme.Recolor(Me, PaletteInUse)
        PaletteInUse = Theme.Palette
        If IsHandleCreated Then Theme.StyleTitleBar(Handle, Theme.Chrome, Theme.Ink)
        Invalidate(True)
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If FormBorderStyle = FormBorderStyle.None Then
            MyBase.WndProc(m)
            Return
        End If
        Select Case m.Msg
            Case WM_NCCALCSIZE
                If m.WParam <> IntPtr.Zero Then
                    'Ränder von Windows übernehmen, nur die Titelleiste oben weglassen
                    Dim top = Marshal.PtrToStructure(Of NativeRect)(m.LParam).Top
                    MyBase.WndProc(m)
                    Dim area = Marshal.PtrToStructure(Of NativeRect)(m.LParam)
                    area.Top = top + If(IsZoomed(Handle), FrameThickness(), 0)
                    Marshal.StructureToPtr(area, m.LParam, False)
                    m.Result = IntPtr.Zero
                    Return
                End If
            Case WM_NCHITTEST
                MyBase.WndProc(m)
                If m.Result.ToInt64() <> BrowserTabs.HitClient AndAlso m.Result.ToInt64() <> BrowserTabs.HitCaption Then Return
                Dim position = m.LParam.ToInt64()
                Dim point = PointToClient(New Point(BrowserTabs.SignedWord(position), BrowserTabs.SignedWord(position >> 16)))
                If WindowState = FormWindowState.Normal AndAlso point.Y < LogicalToDeviceUnits(5) Then
                    Dim corner = LogicalToDeviceUnits(12)
                    m.Result = New IntPtr(If(point.X < corner, 13, If(point.X > ClientSize.Width - corner, 14, 12)))
                Else
                    m.Result = New IntPtr(ChromeHitTest(point))
                End If
                Return
            Case WM_NCMOUSEMOVE
                Dim hit = m.WParam.ToInt32()
                ChromeHover(If(IsCaptionButton(hit), hit, 0), False)
                If IsCaptionButton(hit) Then
                    Dim track As New TrackMouse With {.Size = Marshal.SizeOf(Of TrackMouse)(), .Flags = &H12, .Window = Handle}
                    TrackMouseEvent(track)
                End If
            Case WM_NCMOUSELEAVE
                ChromeHover(0, False)
            Case WM_NCLBUTTONDOWN, WM_NCLBUTTONDBLCLK
                Dim hit = m.WParam.ToInt32()
                If IsCaptionButton(hit) Then
                    ChromeHover(hit, True)
                    m.Result = IntPtr.Zero
                    Return
                End If
            Case WM_NCLBUTTONUP
                Dim hit = m.WParam.ToInt32()
                If IsCaptionButton(hit) Then
                    ChromeHover(0, False)
                    m.Result = IntPtr.Zero
                    Select Case hit
                        Case BrowserTabs.HitMinimize
                            WindowState = FormWindowState.Minimized
                        Case BrowserTabs.HitMaximize
                            WindowState = If(WindowState = FormWindowState.Maximized, FormWindowState.Normal, FormWindowState.Maximized)
                        Case BrowserTabs.HitClose
                            Close()
                    End Select
                    Return
                End If
        End Select
        MyBase.WndProc(m)
    End Sub

    Private Function FrameThickness() As Integer
        Return GetSystemMetricsForDpi(33, DeviceDpi) + GetSystemMetricsForDpi(92, DeviceDpi)
    End Function

    <StructLayout(LayoutKind.Sequential)>
    Private Structure NativeRect
        Public Left, Top, Right, Bottom As Integer
    End Structure
    <StructLayout(LayoutKind.Sequential)>
    Private Structure TrackMouse
        Public Size As Integer
        Public Flags As Integer
        Public Window As IntPtr
        Public HoverTime As Integer
    End Structure
    <DllImport("user32.dll")>
    Private Shared Function IsZoomed(hWnd As IntPtr) As Boolean
    End Function
    <DllImport("user32.dll")>
    Private Shared Function GetSystemMetricsForDpi(index As Integer, dpi As Integer) As Integer
    End Function
    <DllImport("user32.dll")>
    Private Shared Function TrackMouseEvent(ByRef track As TrackMouse) As Boolean
    End Function
End Class

'Basis für alle Dialoge: ein Blatt ohne Titelleiste, mit eigener Überschrift und rundem Schließen-Knopf.
'Verschieben lässt es sich an jeder freien Stelle.
Public Class ModernForm
    Inherits Form
    Implements IThemedWindow

    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const CS_DROPSHADOW As Integer = &H20000
    Private LastSize As Size
    Private PaletteInUse As Color() = Theme.Palette
    Private Closer As CloseButton
    Private ReadOnly TitleFont As Font = Theme.HeadingFont(15)

    Public Sub New()
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.ResizeRedraw, True)
        BackColor = Theme.Surface
        ForeColor = Theme.Ink
        Font = Theme.UiFont(10)
        FormBorderStyle = FormBorderStyle.None
        StartPosition = FormStartPosition.CenterParent
        MaximizeBox = False
        MinimizeBox = False
        ShowIcon = False
        ShowInTaskbar = False
        KeyPreview = True
    End Sub

    'Zeigt den Fenstertitel als Überschrift. Fenster mit eigener Überschrift brauchen ihn nicht.
    <ComponentModel.DefaultValue(False)>
    Public Property ShowTitle As Boolean
    'Linker Rand der Überschrift
    <ComponentModel.DefaultValue(28)>
    Public Property TitleLeft As Integer = 28

    Private Function S(value As Integer) As Integer
        Return LogicalToDeviceUnits(value)
    End Function
    Public Overrides Property Text As String
        Get
            Return MyBase.Text
        End Get
        Set(value As String)
            MyBase.Text = Theme.SingleLine(value)
            FitTitle()
            Invalidate()
        End Set
    End Property
    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim params = MyBase.CreateParams
            'Windows 11 zeichnet den Schatten selbst
            If Environment.OSVersion.Version.Build < 22000 Then params.ClassStyle = params.ClassStyle Or CS_DROPSHADOW
            Return params
        End Get
    End Property
    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        'Geschlossene Dialoge werden wiederverwendet, das Design kann sich inzwischen geändert haben
        ApplyTheme()
    End Sub
    Public Sub ApplyTheme() Implements IThemedWindow.ApplyTheme
        If PaletteInUse IsNot Theme.Palette Then
            Theme.Recolor(Me, PaletteInUse)
            PaletteInUse = Theme.Palette
            Invalidate(True)
        End If
        If IsHandleCreated Then Theme.StyleBorderless(Handle)
    End Sub

    Protected Overrides Sub OnControlAdded(e As ControlEventArgs)
        MyBase.OnControlAdded(e)
        If TypeOf e.Control Is Panel Then AddHandler e.Control.MouseDown, Sub(sender, args) StartDrag(args)
    End Sub
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        StartDrag(e)
    End Sub
    Public Sub StartDrag(e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return
        ReleaseCapture()
        SendMessage(Handle, WM_NCLBUTTONDOWN, New IntPtr(BrowserTabs.HitCaption), IntPtr.Zero)
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        If ControlBox AndAlso Closer Is Nothing Then
            Closer = Controls.OfType(Of CloseButton)().FirstOrDefault()
            If Closer Is Nothing Then
                Closer = New CloseButton() With {.Name = "Closer", .TabIndex = 1000}
                Controls.Add(Closer)
            End If
            If CancelButton Is Nothing Then CancelButton = Closer
        End If
        MyBase.OnLoad(e)
        If Closer IsNot Nothing Then Closer.AccessibleName = CloseText(CStr(Form1.Language))
        FitTitle()
        PlaceCloser()
    End Sub
    'Der Inhalt ist mindestens so breit wie die Überschrift, sonst stünden die Schaltflächen nicht am Rand
    Private Sub FitTitle()
        Dim content = Controls("Root")
        If Not ShowTitle OrElse content Is Nothing OrElse Not IsHandleCreated Then Return
        content.MinimumSize = New Size(S(TitleLeft + 72) + TextRenderer.MeasureText(Text, TitleFont).Width - content.Left, 0)
    End Sub
    Private Shared Function CloseText(language As String) As String
        Select Case language
            Case "de" : Return "Schließen"
            Case "fr" : Return "Fermer"
            Case "es" : Return "Cerrar"
            Case "it" : Return "Chiudi"
            Case "tr" : Return "Kapat"
            Case Else : Return "Close"
        End Select
    End Function
    Private Sub PlaceCloser()
        If Closer Is Nothing Then Return
        Closer.SetBounds(ClientSize.Width - S(48), S(14), S(34), S(34))
        Closer.BringToFront()
    End Sub
    'Die Größe folgt dem Inhalt. Der Schließen-Knopf zählt nicht dazu, weil er selbst am Rand hängt.
    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim content = Controls("Root")
        If content Is Nothing Then Return MyBase.GetPreferredSize(proposedSize)
        Dim wanted = content.PreferredSize
        Return New Size(content.Left + wanted.Width, content.Top + wanted.Height)
    End Function
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        If Not ShowTitle Then Return
        TextRenderer.DrawText(e.Graphics, Text, TitleFont, New Rectangle(S(TitleLeft), 0, ClientSize.Width - S(TitleLeft + 56), S(64)), Theme.Ink,
            TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
    End Sub
    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        'Die Übersetzung wird erst beim Laden gesetzt und kann die Größe ändern
        If StartPosition = FormStartPosition.CenterParent Then CenterToParent()
        LastSize = Size
    End Sub
    'Ändert sich der Inhalt, wächst oder schrumpft das Fenster um seine Mitte
    Protected Overrides Sub OnSizeChanged(e As EventArgs)
        MyBase.OnSizeChanged(e)
        PlaceCloser()
        If Not AutoSize OrElse LastSize.IsEmpty OrElse Not Visible Then Return
        Dim screenArea = Screen.FromControl(Me).WorkingArea
        Dim target As New Point(Left + (LastSize.Width - Width) \ 2, Top + (LastSize.Height - Height) \ 2)
        LastSize = Size
        Location = New Point(Math.Max(screenArea.Left, target.X), Math.Max(screenArea.Top, target.Y))
    End Sub

    <DllImport("user32.dll")>
    Private Shared Function ReleaseCapture() As Boolean
    End Function
    <DllImport("user32.dll", EntryPoint:="SendMessageW")>
    Private Shared Function SendMessage(hWnd As IntPtr, message As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function
End Class
