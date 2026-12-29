Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports System.Text.RegularExpressions
Imports Microsoft.Web.WebView2.WinForms
Imports Microsoft.Win32

'Auto richtet sich nach dem App-Modus von Windows
Public Enum ThemeMode
    Auto
    Light
    Dark
End Enum

'Fenster, die einen Wechsel zwischen hell und dunkel im laufenden Betrieb übernehmen
Public Interface IThemedWindow
    Sub ApplyTheme()
End Interface

'Farben, Schriften und Zeichenhilfen für die gesamte Oberfläche.
'Formensprache: Alles Bedienbare ist rund wie der Globus im Logo (Kreis oder Kapsel),
'alles mit Inhalt ist ein Blatt mit weichen Ecken, das auf dem Rahmen liegt.
'Blau (Meer) steht für Auswahl und Aktionen, Grün (Land) für eingeschaltet.
Public Module Theme

    'Eckenradius der Blätter in logischen Pixeln
    Public Const SheetRadius As Integer = 12

    Private Const SettingsPath As String = "HKEY_CURRENT_USER\Software\WebConnect\User\Settings\DisplaySettings"
    Private _mode As ThemeMode
    Private _isDark As Boolean
    Private highContrast As Boolean

    'Ebenen von hinten nach vorn: Rahmen, Fenster, Karte. Lifted ist die aktive Kapsel auf dem Rahmen.
    Public Chrome, Surface, Card, Lifted, Field As Color
    Public Line, LineStrong As Color
    'Text
    Public Ink, Muted As Color
    'Auswahl und Aktionen
    Public Accent, AccentHover, AccentSoft, OnAccent As Color
    Public SwitchOn, OnSwitch, CloseHover As Color
    'Kurze Hinweise über der Seite
    Public Toast, OnToast, OnToastMuted As Color
    'Farben, die Steuerelementen fest zugewiesen werden und beim Wechsel ersetzt werden müssen
    Public Palette As Color()

    'Farben des Logos, identisch mit ico\WebConnect.ico
    Public ReadOnly Property GlobeSea As Color = Color.FromArgb(&H1E, &H9F, &HDF)
    Public ReadOnly Property GlobeSeaDeep As Color = Color.FromArgb(&HA, &H6F, &HA8)
    Public ReadOnly Property GlobeLand As Color = Color.FromArgb(&H7E, &HD9, &HA4)
    Public ReadOnly Property GlobeLandDeep As Color = Color.FromArgb(&H2F, &HA3, &H6B)

    Sub New()
        Dim saved = TryCast(Registry.GetValue(SettingsPath, "Theme", Nothing), String)
        If Not [Enum].TryParse(saved, _mode) Then _mode = ThemeMode.Auto
        LoadPalette()
    End Sub

    Public ReadOnly Property IsDark As Boolean
        Get
            Return _isDark
        End Get
    End Property

    'Auswahl aus den Einstellungen. Eine Änderung gilt sofort in allen Fenstern.
    Public Property Mode As ThemeMode
        Get
            Return _mode
        End Get
        Set(value As ThemeMode)
            If value = _mode Then Return
            _mode = value
            Try
                Registry.SetValue(SettingsPath, "Theme", value.ToString())
            Catch ex As Exception
                Debug.WriteLine("Design konnte nicht gespeichert werden: " & ex.Message)
            End Try
            UpdateWindows()
        End Set
    End Property

    'Nach einer Änderung in den Windows-Einstellungen aufrufen
    Public Sub FollowWindows()
        If highContrast <> SystemInformation.HighContrast OrElse _isDark <> WantsDark() Then UpdateWindows()
    End Sub

    Private Sub UpdateWindows()
        LoadPalette()
        For Each window In Application.OpenForms.OfType(Of IThemedWindow)().ToArray()
            window.ApplyTheme()
        Next
    End Sub

    Private Function WantsDark() As Boolean
        Return _mode = ThemeMode.Dark OrElse (_mode = ThemeMode.Auto AndAlso WindowsUsesDarkApps())
    End Function

    Private Sub LoadPalette()
        _isDark = WantsDark()
        highContrast = SystemInformation.HighContrast
        Chrome = Pick(&HE1E9EE, &H131A1F, SystemColors.Control)
        Surface = Pick(&HF5F8FA, &H1B2329, SystemColors.Window)
        Card = Pick(&HFFFFFF, &H252F36, SystemColors.Window)
        Lifted = Pick(&HFFFFFF, &H2D3941, SystemColors.Window)
        Field = Pick(&HFFFFFF, &H11181C, SystemColors.Window)
        Line = Pick(&HDCE5EA, &H34414A, SystemColors.WindowFrame)
        LineStrong = Pick(&H768B97, &H7F929D, SystemColors.WindowFrame)
        Ink = Pick(&HD1F2A, &HEDF3F6, SystemColors.WindowText)
        Muted = Pick(&H50636E, &HA5B6C0, SystemColors.WindowText)
        Accent = Pick(&HA68A4, &H62C0F2, SystemColors.Highlight)
        AccentHover = Pick(&H85688, &H8AD1F6, SystemColors.Highlight)
        AccentSoft = Pick(&HDDEEF8, &H1D3F53, SystemColors.Window)
        OnAccent = Pick(&HFFFFFF, &H6202E, SystemColors.HighlightText)
        SwitchOn = Pick(&H1C8555, &H5FD39A, SystemColors.Highlight)
        OnSwitch = Pick(&HFFFFFF, &H6281A, SystemColors.HighlightText)
        CloseHover = Pick(&HC42B1C, &HC42B1C, SystemColors.Highlight)
        Toast = Pick(&H16262F, &H303D46, SystemColors.Window)
        OnToast = Pick(&HF1F6F9, &HF1F6F9, SystemColors.WindowText)
        OnToastMuted = Pick(&HB4C4CD, &HB4C4CD, SystemColors.WindowText)
        Palette = {Surface, Chrome, Card, Ink, Muted, Toast, OnToast, OnToastMuted}
    End Sub

    'Ersetzt in einem Fenster die Farben der vorherigen Palette
    Public Sub Recolor(control As Control, before As Color())
        If TypeOf control Is WebView2 Then Return
        If TypeOf control Is FieldBox Then
            DirectCast(control, FieldBox).ApplyColors()
            Return
        End If
        Dim back = Array.IndexOf(before, control.BackColor)
        If back >= 0 Then control.BackColor = Palette(back)
        Dim fore = Array.IndexOf(before, control.ForeColor)
        If fore >= 0 Then control.ForeColor = Palette(fore)
        Dim link = TryCast(control, LinkLabel)
        If link IsNot Nothing Then
            link.LinkColor = Accent
            link.ActiveLinkColor = AccentHover
        End If
        If TypeOf control Is InfoText Then
            DirectCast(control, InfoText).Restyle()
            Return
        End If
        For Each child As Control In control.Controls
            Recolor(child, before)
        Next
    End Sub

    Private ReadOnly TextFamily As String = FirstInstalled("Segoe UI Variable Text", "Segoe UI")
    Private ReadOnly StrongFamily As String = FirstInstalled("Segoe UI Variable Text Semibold", "Segoe UI Semibold")
    Private ReadOnly SmallFamily As String = FirstInstalled("Segoe UI Variable Small", "Segoe UI")
    'Windows kürzt Schriftnamen auf 31 Zeichen
    Private ReadOnly HeadingFamily As String = FirstInstalled("Segoe UI Variable Display Semib", "Segoe UI Semibold")
    Private ReadOnly IconFamily As String = FirstInstalled("Segoe Fluent Icons", "Segoe MDL2 Assets")

    'Segoe UI Variable hat eigene Schnitte für kleine, normale und große Schrift. Windows 10 nutzt Segoe UI.
    Public Function UiFont(size As Single) As Font
        Return New Font(TextFamily, size)
    End Function
    Public Function StrongFont(size As Single) As Font
        Return New Font(StrongFamily, size)
    End Function
    Public Function SmallFont(size As Single) As Font
        Return New Font(SmallFamily, size)
    End Function
    Public Function HeadingFont(size As Single) As Font
        Return New Font(HeadingFamily, size)
    End Function
    Public Function IconFont(size As Single) As Font
        Return New Font(IconFamily, size)
    End Function

    Public ReadOnly Property IsHighContrast As Boolean
        Get
            Return highContrast
        End Get
    End Property

    Public Function Blend(from As Color, toward As Color, amount As Single) As Color
        Dim t = Math.Max(0.0F, Math.Min(1.0F, amount))
        Return Color.FromArgb(CInt(from.R + (CInt(toward.R) - from.R) * t), CInt(from.G + (CInt(toward.G) - from.G) * t), CInt(from.B + (CInt(toward.B) - from.B) * t))
    End Function
    'Lesbare Textfarbe für eine Fläche
    Public Function InkOn(back As Color) As Color
        Return If(back = Toast, OnToast, Ink)
    End Function
    'Fläche, die sich von ihrem Untergrund leicht abhebt
    Public Function Tint(back As Color, amount As Single) As Color
        If highContrast Then Return back
        If _isDark OrElse back = Toast Then Return Blend(back, OnToast, amount)
        Return Blend(back, Color.FromArgb(0, 62, 96), amount * 1.1F)
    End Function
    Private Function Pick(day As Integer, night As Integer, contrast As Color) As Color
        If highContrast Then Return contrast
        Return Color.FromArgb(255, Color.FromArgb(If(_isDark, night, day)))
    End Function

    Private Function FirstInstalled(ParamArray names As String()) As String
        For Each name In names
            Using probe As New Font(name, 9)
                If String.Equals(probe.Name, name, StringComparison.OrdinalIgnoreCase) Then Return name
            End Using
        Next
        Return names(names.Length - 1)
    End Function

    Private Function WindowsUsesDarkApps() As Boolean
        Try
            Dim value = Registry.GetValue("HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1)
            Return value IsNot Nothing AndAlso CInt(value) = 0
        Catch ex As Exception
            Return False
        End Try
    End Function

    'Die Übersetzungen enthalten feste Umbrüche mit Einrückung. Überschriften brechen selbst um.
    Public Function SingleLine(text As String) As String
        If text Is Nothing Then Return ""
        Return Regex.Replace(text, "\s*\r?\n\s*", " ").Trim()
    End Function

    'Form für Seiten, die als Blatt auf dem Rahmen liegen
    Public Function RoundedRegion(size As Size, radius As Integer) As Region
        Using path = RoundedPath(New Rectangle(Point.Empty, size), radius)
            Return New Region(path)
        End Using
    End Function
    'Weicher Schatten aus wenigen durchsichtigen Lagen
    Public Sub DrawShadow(g As Graphics, bounds As Rectangle, radius As Integer, depth As Integer)
        If highContrast Then Return
        Dim shade = Color.FromArgb(If(_isDark, 16, 7), 6, 24, 36)
        For i = 1 To depth
            FillRounded(g, New Rectangle(bounds.X - i, bounds.Y - i \ 2, bounds.Width + i * 2, bounds.Height + i + i \ 2), radius + i, shade)
        Next
    End Sub

    Public Function RoundedPath(bounds As Rectangle, radius As Integer, Optional topOnly As Boolean = False) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d = Math.Max(1, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)))
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90)
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90)
        If topOnly Then
            path.AddLine(bounds.Right, bounds.Bottom, bounds.X, bounds.Bottom)
        Else
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90)
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90)
        End If
        path.CloseFigure()
        Return path
    End Function

    Public Sub FillRounded(g As Graphics, bounds As Rectangle, radius As Integer, fill As Color, Optional border As Color = Nothing, Optional borderWidth As Integer = 1)
        Dim oldMode = g.SmoothingMode
        Dim oldOffset = g.PixelOffsetMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.Half
        Dim inner = bounds
        If border.A > 0 Then
            'Rahmen als Fläche zwischen zwei Rechtecken, damit alle Kanten gleich stark sind
            inner = Rectangle.Inflate(bounds, -borderWidth, -borderWidth)
            Using ring = RoundedPath(bounds, radius), hole = RoundedPath(inner, Math.Max(1, radius - borderWidth)), b As New SolidBrush(border)
                ring.AddPath(hole, False)
                g.FillPath(b, ring)
            End Using
            radius = Math.Max(1, radius - borderWidth)
        End If
        If fill.A > 0 Then
            Using path = RoundedPath(inner, radius), b As New SolidBrush(fill)
                g.FillPath(b, path)
            End Using
        End If
        g.PixelOffsetMode = oldOffset
        g.SmoothingMode = oldMode
    End Sub

    Public Sub DrawGlyph(g As Graphics, glyph As String, font As Font, bounds As Rectangle, color As Color)
        TextRenderer.DrawText(g, glyph, font, bounds, color,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix Or TextFormatFlags.PreserveGraphicsClipping)
    End Sub

    'Vierzackiger Stern für MagicAI Link, mit Verlauf von Meer zu Land
    Public Sub DrawSpark(g As Graphics, bounds As Rectangle, first As Color, last As Color)
        Dim oldMode = g.SmoothingMode
        g.SmoothingMode = SmoothingMode.AntiAlias
        Using b As New LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), first, last, 45)
            FillStar(g, b, bounds.X + bounds.Width * 0.42F, bounds.Y + bounds.Height * 0.56F, bounds.Width * 0.42F)
            FillStar(g, b, bounds.X + bounds.Width * 0.84F, bounds.Y + bounds.Height * 0.17F, bounds.Width * 0.17F)
        End Using
        g.SmoothingMode = oldMode
    End Sub
    Private Sub FillStar(g As Graphics, b As Brush, cx As Single, cy As Single, r As Single)
        Dim k = r * 0.16F
        Using path As New GraphicsPath()
            path.AddBezier(cx, cy - r, cx + k, cy - k, cx + k, cy - k, cx + r, cy)
            path.AddBezier(cx + r, cy, cx + k, cy + k, cx + k, cy + k, cx, cy + r)
            path.AddBezier(cx, cy + r, cx - k, cy + k, cx - k, cy + k, cx - r, cy)
            path.AddBezier(cx - r, cy, cx - k, cy - k, cx - k, cy - k, cx, cy - r)
            g.FillPath(b, path)
        End Using
    End Sub

    'Bewegung nur, wenn sie in Windows nicht abgeschaltet ist
    Public ReadOnly Property AnimationsEnabled As Boolean
        Get
            Dim enabled As Boolean = True
            If Not SystemParametersInfo(&H1042, 0, enabled, 0) Then Return True
            Return enabled
        End Get
    End Property

    Public Sub StyleTitleBar(handle As IntPtr, caption As Color, text As Color)
        If SystemInformation.HighContrast Then Return
        SetDwm(handle, 20, If(IsDark, 1, 0))                   'dunkler Fensterrahmen (Windows 10/11)
        SetDwm(handle, 35, ColorTranslator.ToWin32(caption))   'Titelleiste (Windows 11)
        SetDwm(handle, 36, ColorTranslator.ToWin32(text))
    End Sub
    'Runde Ecken, Schatten und Randlinie von Windows 11
    Public Sub StyleBorderless(handle As IntPtr)
        SetDwm(handle, 20, If(IsDark, 1, 0))
        SetDwm(handle, 33, 2)
        If Not highContrast Then SetDwm(handle, 34, ColorTranslator.ToWin32(Line))
    End Sub
    Private Sub SetDwm(handle As IntPtr, attribute As Integer, value As Integer)
        Try
            DwmSetWindowAttribute(handle, attribute, value, 4)
        Catch ex As Exception
            'Ältere Windows-Versionen kennen das Attribut nicht
        End Try
    End Sub

    <DllImport("dwmapi.dll")>
    Private Function DwmSetWindowAttribute(hWnd As IntPtr, attribute As Integer, ByRef value As Integer, size As Integer) As Integer
    End Function
    <DllImport("user32.dll", EntryPoint:="SystemParametersInfoW")>
    Private Function SystemParametersInfo(action As Integer, param As Integer, ByRef value As Boolean, flags As Integer) As Boolean
    End Function
End Module
