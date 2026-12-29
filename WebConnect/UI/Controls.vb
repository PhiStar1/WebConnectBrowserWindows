Imports System.ComponentModel
Imports System.Drawing.Drawing2D
Imports System.Text.RegularExpressions

'Eigene Bedienelemente. Alle erben von den normalen WinForms-Steuerelementen,
'damit Tastatur, Bildschirmleser und bestehende Ereignisse weiter funktionieren.

'Weicher Übergang zwischen zwei Zuständen, Amount läuft von 0 bis 1
Public Class Fader
    Implements IDisposable

    Private ReadOnly owner As Control
    Private ReadOnly clock As New Timer() With {.Interval = 15}
    Private target As Single
    Public Property Amount As Single

    Public Sub New(owner As Control)
        Me.owner = owner
        AddHandler clock.Tick, AddressOf Advance
        AddHandler owner.Disposed, Sub() Dispose()
    End Sub
    Public Sub Go(isOn As Boolean)
        target = If(isOn, 1, 0)
        If owner.IsHandleCreated AndAlso owner.Visible AndAlso Theme.AnimationsEnabled Then
            clock.Start()
        Else
            Amount = target
            owner.Invalidate()
        End If
    End Sub
    Private Sub Advance(sender As Object, e As EventArgs)
        Dim rest = target - Amount
        Amount = If(Math.Abs(rest) < 0.06F, target, Amount + rest * 0.35F)
        If Amount = target Then clock.Stop()
        owner.Invalidate()
    End Sub
    Public Sub Dispose() Implements IDisposable.Dispose
        clock.Dispose()
    End Sub
End Class

'Gemeinsame Basis für alle Schaltflächen
Public MustInherit Class PaintedButton
    Inherits Button

    Protected Hot As Boolean
    Protected Down As Boolean
    Protected ReadOnly HotFade As New Fader(Me)

    Protected Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        FlatStyle = FlatStyle.Flat
        FlatAppearance.BorderSize = 0
        Font = Theme.UiFont(10)
        Cursor = Cursors.Hand
    End Sub

    Protected Function S(value As Integer) As Integer
        Return LogicalToDeviceUnits(value)
    End Function
    Protected ReadOnly Property Ground As Color
        Get
            Return If(Parent Is Nothing, Theme.Surface, Parent.BackColor)
        End Get
    End Property
    Protected Overridable ReadOnly Property FocusColor As Color
        Get
            Return If(Ground = Theme.Toast, Theme.OnToast, Theme.Accent)
        End Get
    End Property
    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        Hot = True
        HotFade.Go(True)
        MyBase.OnMouseEnter(e)
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        Hot = False
        Down = False
        HotFade.Go(False)
        MyBase.OnMouseLeave(e)
    End Sub
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        Down = e.Button = MouseButtons.Left
        Invalidate()
        MyBase.OnMouseDown(e)
    End Sub
    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        Down = False
        Invalidate()
        MyBase.OnMouseUp(e)
    End Sub
    'Grundfläche: "rest" ist die Stärke im Ruhezustand, unter der Maus wird sie kräftiger
    Protected Sub PaintPlate(g As Graphics, area As Rectangle, radius As Integer, rest As Single)
        Dim amount = rest
        If Enabled Then amount += 0.07F * HotFade.Amount + If(Down, 0.06F, 0)
        If Theme.IsHighContrast Then
            If rest > 0 OrElse Hot Then Theme.FillRounded(g, area, radius, Ground, Theme.Ink, S(If(Hot, 2, 1)))
        ElseIf amount > 0 Then
            Theme.FillRounded(g, area, radius, Theme.Tint(Ground, amount))
        End If
    End Sub
    Protected Sub DrawFocus(g As Graphics, radius As Integer)
        If Focused AndAlso ShowFocusCues Then
            Theme.FillRounded(g, New Rectangle(0, 0, Width, Height), radius, Color.Transparent, FocusColor, S(2))
        End If
    End Sub
End Class

'Rundes Symbol in Werkzeugleiste und Dialogen
Public Class IconButton
    Inherits PaintedButton

    Private _glyph As String = ""
    Private _checked As Boolean

    Public Sub New()
        Font = Theme.IconFont(11)
        Size = New Size(34, 34)
    End Sub

    <DefaultValue("")>
    Public Property Glyph As String
        Get
            Return _glyph
        End Get
        Set(value As String)
            _glyph = value
            Invalidate()
        End Set
    End Property
    <DefaultValue(False)>
    Public Property Checked As Boolean
        Get
            Return _checked
        End Get
        Set(value As Boolean)
            _checked = value
            Invalidate()
        End Set
    End Property
    'Zeichnet statt eines Schriftsymbols den MagicAI-Stern
    <DefaultValue(False)>
    Public Property Spark As Boolean

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Ground)
        Dim area As New Rectangle(0, 0, Width, Height)
        If _checked Then
            Theme.FillRounded(g, area, Height \ 2, Theme.Lifted, If(Theme.IsHighContrast, Theme.Ink, Color.Empty), S(2))
        Else
            PaintPlate(g, area, Height \ 2, 0)
        End If
        If Spark Then
            Dim side = S(18)
            Theme.DrawSpark(g, New Rectangle((Width - side) \ 2, (Height - side) \ 2, side, side),
                If(Enabled, Theme.Accent, Theme.LineStrong), If(Enabled, Theme.SwitchOn, Theme.LineStrong))
        Else
            Theme.DrawGlyph(g, _glyph, Font, area, If(Enabled, Theme.InkOn(Ground), Theme.Blend(Ground, Theme.Ink, 0.32F)))
        End If
        DrawFocus(g, Height \ 2)
    End Sub
End Class

'Schließen-Knopf oben rechts in jedem Dialog
Public Class CloseButton
    Inherits IconButton

    Public Sub New()
        Glyph = ChrW(&HE8BB)
        Font = Theme.IconFont(8.5F)
    End Sub
    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        FindForm()?.Close()
    End Sub
End Class

'Schaltfläche am Fuß eines Dialogs
Public Class ActionButton
    Inherits PaintedButton

    Public Sub New()
        AutoSize = True
        MinimumSize = New Size(92, 36)
        Margin = New Padding(8, 0, 0, 0)
    End Sub

    'Hauptaktion des Fensters
    <DefaultValue(False)>
    Public Property Primary As Boolean

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim text = TextRenderer.MeasureText(Theme.SingleLine(Me.Text), Font, Size.Empty, TextFormatFlags.NoPrefix)
        Return New Size(Math.Max(MinimumSize.Width, text.Width + S(34)), Math.Max(MinimumSize.Height, text.Height + S(12)))
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Ground)
        Dim area As New Rectangle(0, 0, Width, Height)
        If Primary Then
            Theme.FillRounded(g, area, Height \ 2, Theme.Blend(Theme.Accent, Theme.AccentHover, If(Down, 1, HotFade.Amount)))
        Else
            PaintPlate(g, area, Height \ 2, 0.08F)
        End If
        TextRenderer.DrawText(g, Theme.SingleLine(Text), Font, area, If(Primary, Theme.OnAccent, Theme.InkOn(Ground)),
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis)
        If Primary AndAlso Focused AndAlso ShowFocusCues Then
            Theme.FillRounded(g, Rectangle.Inflate(area, -S(3), -S(3)), Height \ 2, Color.Transparent, Theme.OnAccent, S(2))
        Else
            DrawFocus(g, Height \ 2)
        End If
    End Sub
End Class

'Auswahlfläche, zum Beispiel für die Sprache
Public Class TileButton
    Inherits PaintedButton

    Private _checked As Boolean

    Public Sub New()
        Size = New Size(116, 36)
        Margin = New Padding(0, 0, 8, 8)
    End Sub

    <DefaultValue(False)>
    Public Property Checked As Boolean
        Get
            Return _checked
        End Get
        Set(value As Boolean)
            _checked = value
            Invalidate()
        End Set
    End Property
    'Der Rand in Akzentfarbe zeigt schon die Auswahl
    Protected Overrides ReadOnly Property FocusColor As Color
        Get
            Return Theme.Ink
        End Get
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Ground)
        Dim area As New Rectangle(0, 0, Width, Height)
        If _checked Then
            Theme.FillRounded(g, area, Height \ 2, Theme.AccentSoft, Theme.Accent, S(2))
        Else
            PaintPlate(g, area, Height \ 2, 0.06F)
        End If
        TextRenderer.DrawText(g, Text, Font, area, Theme.Ink,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis)
        DrawFocus(g, Height \ 2)
    End Sub
End Class

'Auswahl des Designs mit einer kleinen Vorschau des Hauptfensters
Public Class ThemeTile
    Inherits TileButton

    Public Sub New()
        Size = New Size(128, 108)
        Margin = New Padding(8, 0, 0, 0)
    End Sub

    <DefaultValue(ThemeMode.Auto)>
    Public Property Preview As ThemeMode

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Ground)
        Dim radius = S(10)
        Dim frame As New Rectangle(0, 0, Width, Height - S(26))
        If Checked Then
            Theme.FillRounded(g, frame, S(13), Theme.Accent)
        Else
            PaintPlate(g, frame, S(13), 0.1F)
        End If
        Dim picture = Rectangle.Inflate(frame, -S(3), -S(3))
        Using image As New Bitmap(picture.Width, picture.Height)
            Using canvas = Graphics.FromImage(image)
                PaintWindow(canvas, image.Size, Preview = ThemeMode.Dark)
                If Preview = ThemeMode.Auto Then
                    'System: rechts unten beginnt die Nacht
                    Using night As New Bitmap(picture.Width, picture.Height)
                        Using nightCanvas = Graphics.FromImage(night)
                            PaintWindow(nightCanvas, night.Size, True)
                        End Using
                        Using half As New TextureBrush(night)
                            canvas.SmoothingMode = SmoothingMode.AntiAlias
                            canvas.FillPolygon(half, {New PointF(picture.Width * 0.62F, 0), New PointF(picture.Width, 0), New PointF(picture.Width, picture.Height), New PointF(picture.Width * 0.38F, picture.Height)})
                        End Using
                    End Using
                End If
            End Using
            Using fill As New TextureBrush(image), path = Theme.RoundedPath(picture, radius)
                fill.TranslateTransform(picture.X, picture.Y)
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.FillPath(fill, path)
                g.SmoothingMode = SmoothingMode.Default
            End Using
        End Using
        TextRenderer.DrawText(g, Text, Font, New Rectangle(0, frame.Bottom + S(4), Width, Height - frame.Bottom - S(4)), If(Checked, Theme.Ink, Theme.Muted),
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis)
        If Focused AndAlso ShowFocusCues Then Theme.FillRounded(g, frame, S(13), Color.Transparent, Theme.Ink, S(2))
    End Sub
    Private Sub PaintWindow(g As Graphics, area As Size, night As Boolean)
        g.Clear(Color.FromArgb(255, Color.FromArgb(If(night, &H131A1F, &HD5E0E7))))
        Dim raised = Color.FromArgb(255, Color.FromArgb(If(night, &H35434D, &HFFFFFF)))
        Dim sheet = Color.FromArgb(255, Color.FromArgb(If(night, &H1F2930, &HFFFFFF)))
        Theme.FillRounded(g, New Rectangle(S(7), S(6), S(30), S(7)), S(4), raised)
        Theme.FillRounded(g, New Rectangle(S(28), S(17), area.Width - S(56), S(7)), S(4), raised)
        Dim page As New Rectangle(S(5), S(28), area.Width - S(10), area.Height)
        Theme.FillRounded(g, page, S(5), sheet)
        Dim ball = S(58)
        Globe.Draw(g, New RectangleF((area.Width - ball) / 2.0F, S(38), ball, ball), 0)
    End Sub
End Class

'Dienst oder Gerät als App-Symbol mit Namen darunter
Public Class AppTile
    Inherits PaintedButton

    Private ReadOnly NameFont As Font = Theme.SmallFont(9)

    Public Sub New()
        Size = New Size(92, 96)
        Margin = New Padding(0)
    End Sub

    'Kennfarbe des Dienstes
    <DefaultValue(GetType(Color), "Empty")>
    Public Property BrandColor As Color = Color.Empty
    'Name des Logos in Logos.vb
    <DefaultValue("")>
    Public Property Logo As String = ""
    'Symbol für alles, wofür es kein Logo gibt
    <DefaultValue("")>
    Public Property Glyph As String = ""

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(Ground)
        PaintPlate(g, New Rectangle(0, 0, Width, Height), S(Theme.SheetRadius), 0)
        Dim side = S(46)
        Dim icon As New Rectangle((Width - side) \ 2, S(8), side, side)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.Half
        Using path = Theme.RoundedPath(icon, S(14)), fill As New LinearGradientBrush(Rectangle.Inflate(icon, 0, 1), Theme.Blend(BrandColor, Color.White, 0.16F), Theme.Blend(BrandColor, Color.Black, 0.08F), 90)
            g.FillPath(fill, path)
        End Using
        g.PixelOffsetMode = PixelOffsetMode.Default
        g.SmoothingMode = SmoothingMode.Default
        Dim bright = BrandColor.R * 0.299 + BrandColor.G * 0.587 + BrandColor.B * 0.114 > 160
        Dim markColor = If(bright, Color.FromArgb(24, 24, 24), Color.White)
        If Logos.Contains(Logo) Then
            Logos.Draw(g, Logo, icon, markColor)
        Else
            Using markFont = If(Glyph = "", Theme.HeadingFont(17), Theme.IconFont(17))
                Dim mark = If(Glyph = "", Text.Substring(0, Math.Min(1, Text.Length)).ToUpperInvariant(), Glyph)
                Theme.DrawGlyph(g, mark, markFont, icon, markColor)
            End Using
        End If
        TextRenderer.DrawText(g, Text, NameFont, New Rectangle(S(3), icon.Bottom + S(5), Width - S(6), Height - icon.Bottom - S(6)), Theme.Ink,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
        DrawFocus(g, S(Theme.SheetRadius))
    End Sub
End Class

'Zeile mit Ein/Aus-Schalter: Text links, Schalter am rechten Rand
Public Class ToggleSwitch
    Inherits CheckBox

    Private ReadOnly KnobFade As New Fader(Me)
    Private Const TextFlags As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPadding

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Font = Theme.UiFont(10)
        AutoSize = True
        Cursor = Cursors.Hand
        Margin = New Padding(0)
    End Sub
    Private Function S(value As Integer) As Integer
        Return LogicalToDeviceUnits(value)
    End Function
    Protected Overrides Sub OnCheckedChanged(e As EventArgs)
        MyBase.OnCheckedChanged(e)
        KnobFade.Go(Checked)
    End Sub
    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim room = If(proposedSize.Width > S(120) AndAlso proposedSize.Width < 10000, proposedSize.Width - S(60), S(560))
        Dim text = TextRenderer.MeasureText(Theme.SingleLine(Me.Text), Font, New Size(room, Integer.MaxValue), TextFlags)
        Return New Size(S(60) + text.Width, Math.Max(S(28), text.Height + S(6)))
    End Function
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.Clear(If(Parent Is Nothing, Theme.Surface, Parent.BackColor))
        Dim label = Theme.SingleLine(Text)
        Dim room As New Size(Width - S(60), Height)
        Dim needed = TextRenderer.MeasureText(g, label, Font, room, TextFlags)
        TextRenderer.DrawText(g, label, Font, New Rectangle(0, (Height - needed.Height) \ 2, room.Width, needed.Height), Theme.Ink, TextFlags)

        Dim t = KnobFade.Amount
        Dim track As New Rectangle(Width - S(44), (Height - S(24)) \ 2, S(42), S(24))
        Dim offFill = Theme.Tint(If(Parent Is Nothing, Theme.Surface, Parent.BackColor), 0.08F)
        Theme.FillRounded(g, track, S(12), Theme.Blend(offFill, Theme.SwitchOn, t), Theme.Blend(Theme.LineStrong, Theme.SwitchOn, t), S(1))
        Dim knob = S(14) + CInt(S(4) * t)
        Dim middle = track.X + S(12) + (track.Width - S(24)) * t
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.Half
        Using b As New SolidBrush(Theme.Blend(Theme.LineStrong, Theme.OnSwitch, t))
            g.FillEllipse(b, middle - knob / 2.0F, track.Y + (track.Height - knob) / 2.0F, knob, knob)
        End Using
        g.PixelOffsetMode = PixelOffsetMode.Default
        g.SmoothingMode = SmoothingMode.Default
        If Focused AndAlso ShowFocusCues Then Theme.FillRounded(g, Rectangle.Inflate(track, S(2), S(2)), S(14), Color.Transparent, Theme.Ink, S(2))
    End Sub
End Class

'Schiene für mehrere Möglichkeiten, von denen genau eine gilt
Public Class SegmentBar
    Inherits FlowLayoutPanel

    Public Sub New()
        DoubleBuffered = True
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        BackColor = Theme.Chrome
        Padding = New Padding(3)
        Margin = New Padding(0)
        WrapContents = False
    End Sub
    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        e.Graphics.Clear(If(Parent Is Nothing, Theme.Surface, Parent.BackColor))
        Theme.FillRounded(e.Graphics, New Rectangle(0, 0, Width, Height), Height \ 2, BackColor)
    End Sub
End Class
Public Class ChoiceRadio
    Inherits RadioButton

    Private hot As Boolean

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Font = Theme.UiFont(10)
        AutoSize = True
        Cursor = Cursors.Hand
        Margin = New Padding(0)
    End Sub
    Private Function S(value As Integer) As Integer
        Return LogicalToDeviceUnits(value)
    End Function
    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim text = TextRenderer.MeasureText(Me.Text, Font, Size.Empty, TextFormatFlags.NoPrefix)
        Return New Size(S(30) + text.Width, S(32))
    End Function
    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        hot = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        hot = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        Dim ground = If(Parent Is Nothing, Theme.Chrome, Parent.BackColor)
        Dim area As New Rectangle(0, 0, Width, Height)
        g.Clear(ground)
        If TypeOf Parent Is SegmentBar Then
            'Die runden Enden der Schiene reichen bis unter diesen Knopf
            g.Clear(Parent.Parent.BackColor)
            Theme.FillRounded(g, New Rectangle(-Left, -Top, Parent.Width, Parent.Height), Parent.Height \ 2, ground)
        End If
        If Checked Then
            Theme.FillRounded(g, area, Height \ 2, Theme.Lifted, If(Theme.IsHighContrast, Theme.Ink, Color.Empty), S(2))
        ElseIf hot Then
            Theme.FillRounded(g, area, Height \ 2, Theme.Tint(ground, 0.07F))
        End If
        TextRenderer.DrawText(g, Text, Font, area, If(Checked, Theme.Ink, Theme.Muted),
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        If Focused AndAlso ShowFocusCues Then Theme.FillRounded(g, area, Height \ 2, Color.Transparent, Theme.Accent, S(2))
    End Sub
End Class

'Blatt, auf dem zusammengehörige Einstellungen stehen
Public Class Card
    Inherits TableLayoutPanel

    Public Sub New()
        DoubleBuffered = True
        ResizeRedraw = True
        BackColor = Theme.Card
        Padding = New Padding(20, 16, 20, 16)
        Margin = New Padding(0, 0, 0, 10)
    End Sub
    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        e.Graphics.Clear(If(Parent Is Nothing, Theme.Surface, Parent.BackColor))
        Theme.FillRounded(e.Graphics, New Rectangle(0, 0, Width, Height), LogicalToDeviceUnits(Theme.SheetRadius), BackColor, Theme.Line, LogicalToDeviceUnits(1))
    End Sub
End Class

'Rahmen um ein Textfeld. Das Textfeld selbst bleibt ein normales TextBox-Element.
Public Class FieldBox
    Inherits Panel

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Fill
        Size = New Size(320, 40)
        Margin = New Padding(0, 0, 8, 0)
        Cursor = Cursors.IBeam
    End Sub
    Protected Function S(value As Integer) As Integer
        Return LogicalToDeviceUnits(value)
    End Function
    Protected Overridable ReadOnly Property Fill As Color
        Get
            Return Theme.Field
        End Get
    End Property
    Protected Overridable ReadOnly Property RestBorder As Color
        Get
            Return Theme.LineStrong
        End Get
    End Property
    Protected Overridable ReadOnly Property InnerLeft As Integer
        Get
            Return S(16)
        End Get
    End Property
    Protected Overridable ReadOnly Property InnerRight As Integer
        Get
            Return S(16)
        End Get
    End Property
    Protected ReadOnly Property Input As TextBox
        Get
            Return Controls.OfType(Of TextBox)().FirstOrDefault()
        End Get
    End Property
    Public Sub ApplyColors()
        BackColor = Fill
        If Input Is Nothing Then Return
        Input.BackColor = Fill
        Input.ForeColor = Theme.Ink
    End Sub
    Protected Overrides Sub OnControlAdded(e As ControlEventArgs)
        MyBase.OnControlAdded(e)
        Dim box = TryCast(e.Control, TextBox)
        If box Is Nothing Then Return
        box.BorderStyle = BorderStyle.None
        ApplyColors()
        AddHandler box.GotFocus, Sub() Invalidate()
        AddHandler box.LostFocus, Sub() Invalidate()
    End Sub
    Protected Overrides Sub OnLayout(e As LayoutEventArgs)
        MyBase.OnLayout(e)
        Dim box = Input
        If box IsNot Nothing Then box.SetBounds(InnerLeft, (Height - box.Height) \ 2, Math.Max(10, Width - InnerLeft - InnerRight), box.Height)
    End Sub
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        Input?.Focus()
        MyBase.OnMouseDown(e)
    End Sub
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(If(Parent Is Nothing, Theme.Surface, Parent.BackColor))
        Dim active = ContainsFocus
        Theme.FillRounded(e.Graphics, New Rectangle(0, 0, Width, Height), Height \ 2, Fill, If(active, Theme.Accent, RestBorder), If(active, S(2), S(1)))
    End Sub
End Class

'Adressleiste mit Verbindungssymbol links und Suchknopf rechts
Public Class AddressBar
    Inherits FieldBox

    Private _address As String = ""
    Private ReadOnly SymbolFont As Font = Theme.IconFont(10)

    'Adresse der aktuellen Seite, bestimmt das Symbol
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Address As String
        Get
            Return _address
        End Get
        Set(value As String)
            _address = If(value, "")
            Invalidate()
        End Set
    End Property
    Protected Overrides ReadOnly Property Fill As Color
        Get
            Return Theme.Lifted
        End Get
    End Property
    Protected Overrides ReadOnly Property RestBorder As Color
        Get
            Return If(Theme.IsHighContrast, Theme.Ink, Color.Empty)
        End Get
    End Property
    Protected Overrides ReadOnly Property InnerLeft As Integer
        Get
            Return S(38)
        End Get
    End Property
    Protected Overrides ReadOnly Property InnerRight As Integer
        Get
            Return S(42)
        End Get
    End Property
    Protected Overrides Sub OnLayout(e As LayoutEventArgs)
        MyBase.OnLayout(e)
        For Each button In Controls.OfType(Of IconButton)()
            'So weit innen, dass die Ecken des Knopfs nicht in die Rundung ragen
            button.SetBounds(Width - S(36), (Height - S(26)) \ 2, S(26), S(26))
        Next
    End Sub
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim glyph = ChrW(&HE774)
        If _address.StartsWith("https://", StringComparison.OrdinalIgnoreCase) Then glyph = ChrW(&HE72E)
        If _address.StartsWith("http://", StringComparison.OrdinalIgnoreCase) Then glyph = ChrW(&HE785)
        Theme.DrawGlyph(e.Graphics, glyph, SymbolFont, New Rectangle(S(8), 0, S(28), Height), Theme.Muted)
    End Sub
End Class

'Textfeld für die Adresse. Solange niemand tippt, steht die Domain im Vordergrund.
Public Class AddressBox
    Inherits TextBox

    Private Const WM_PAINT As Integer = &HF

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub
    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub
    Protected Overrides Sub OnTextChanged(e As EventArgs)
        MyBase.OnTextChanged(e)
        If Not Focused Then Invalidate()
    End Sub
    Protected Overrides Sub WndProc(ByRef m As Message)
        MyBase.WndProc(m)
        If m.Msg = WM_PAINT AndAlso Not Focused AndAlso TextLength > 0 Then PaintAddress()
    End Sub
    Private Sub PaintAddress()
        Dim parts = Regex.Match(Text, "^(?<scheme>https?://)([^/?#]*@)?(www\.)?(?<host>[^/?#]+)(?<rest>.*)$", RegexOptions.IgnoreCase Or RegexOptions.Singleline)
        If Not parts.Success Then Return
        Const Flags = TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis
        Dim host = parts.Groups("host").Value
        Dim rest = parts.Groups("rest").Value
        If rest = "/" Then rest = ""
        'Unverschlüsselte Seiten behalten ihr http://, damit man sie nicht übersieht
        Dim prefix = If(parts.Groups("scheme").Value.Length = 7, "http://", "")
        Using g = Graphics.FromHwnd(Handle)
            g.Clear(BackColor)
            Dim used = 0
            If prefix <> "" Then
                TextRenderer.DrawText(g, prefix, Font, New Rectangle(0, 0, ClientSize.Width, ClientSize.Height), Theme.Muted, Flags)
                used = TextRenderer.MeasureText(g, prefix, Font, ClientSize, Flags).Width
            End If
            TextRenderer.DrawText(g, host, Font, New Rectangle(used, 0, ClientSize.Width - used, ClientSize.Height), Theme.Ink, Flags)
            used += TextRenderer.MeasureText(g, host, Font, ClientSize, Flags).Width
            If rest <> "" AndAlso used < ClientSize.Width Then
                TextRenderer.DrawText(g, rest, Font, New Rectangle(used, 0, ClientSize.Width - used, ClientSize.Height), Theme.Muted, Flags)
            End If
        End Using
    End Sub
End Class

'Schmaler Balken, der die verbleibende Zeit eines Hinweises zeigt
Public Class CountdownBar
    Inherits Control

    Private _value As Integer

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SetStyle(ControlStyles.Selectable, False)
        TabStop = False
    End Sub

    <DefaultValue(0)>
    Public Property Value As Integer
        Get
            Return _value
        End Get
        Set(newValue As Integer)
            _value = Math.Max(0, Math.Min(100, newValue))
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(If(Parent Is Nothing, Theme.Toast, Parent.BackColor))
        Dim rest = Width * (100 - _value) \ 100
        If rest > Height Then Theme.FillRounded(e.Graphics, New Rectangle(0, 0, rest, Height), Height \ 2, Theme.OnToastMuted)
    End Sub
End Class

'Text ohne den Innenabstand normaler Labels, damit er bündig mit Feldern und Schaltflächen steht
Public MustInherit Class FlushLabel
    Inherits Label

    Protected Sub New()
        SetStyle(ControlStyles.ResizeRedraw, True)
        AutoSize = True
        ForeColor = Theme.Ink
        UseMnemonic = False
    End Sub
    Private ReadOnly Property Flags As TextFormatFlags
        Get
            Return TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix Or
                If(AutoEllipsis, TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis, TextFormatFlags.WordBreak)
        End Get
    End Property
    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        If Text = "" Then Return Size.Empty
        Dim room = If(MaximumSize.Width > 0, MaximumSize.Width, Integer.MaxValue)
        Dim needed = TextRenderer.MeasureText(Text, Font, New Size(room, Integer.MaxValue), Flags)
        Return New Size(Math.Min(needed.Width, room), needed.Height)
    End Function
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor, Flags)
    End Sub
End Class

'Überschrift eines Fensters. Rechts bleibt Platz für den Schließen-Knopf.
Public Class HeadingLabel
    Inherits FlushLabel

    Public Sub New()
        Font = Theme.HeadingFont(16)
        MaximumSize = New Size(500, 0)
        Margin = New Padding(0, 0, 36, 14)
    End Sub
    Public Overrides Property Text As String
        Get
            Return MyBase.Text
        End Get
        Set(value As String)
            MyBase.Text = Theme.SingleLine(value)
        End Set
    End Property
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        TryCast(FindForm(), ModernForm)?.StartDrag(e)
    End Sub
End Class

'Fließtext und Feldbeschriftungen
Public Class BodyLabel
    Inherits FlushLabel

    Public Sub New()
        Font = Theme.UiFont(10)
        MaximumSize = New Size(560, 0)
        Margin = New Padding(0, 0, 0, 12)
    End Sub
End Class

'Kleingedrucktes. Feste Umbrüche und Spiegelstriche aus den Übersetzungen entfallen.
Public Class NoteLabel
    Inherits BodyLabel

    Public Sub New()
        Font = Theme.SmallFont(9)
        ForeColor = Theme.Muted
        Margin = New Padding(0)
    End Sub
    Public Overrides Property Text As String
        Get
            Return MyBase.Text
        End Get
        Set(value As String)
            MyBase.Text = Regex.Replace(Theme.SingleLine(value), "^-\s+", "")
        End Set
    End Property
End Class

'Schlanker Scrollbalken, der ein Textfeld mit eigenem, verdecktem Balken steuert
Public Class SlimScroll
    Inherits Control

    Private Const WM_USER As Integer = &H400
    Private ReadOnly target As RichTextBox
    Private ReadOnly HotFade As New Fader(Me)
    Private grabbedAt As Integer = -1

    Public Sub New(target As RichTextBox)
        Me.target = target
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        SetStyle(ControlStyles.Selectable, False)
        TabStop = False
        AddHandler target.VScroll, Sub() Invalidate()
        AddHandler target.Resize, Sub() Invalidate()
    End Sub
    Private Function Info() As ScrollInfo
        Dim state As New ScrollInfo With {.Size = Runtime.InteropServices.Marshal.SizeOf(Of ScrollInfo)(), .Mask = &H17}
        If target.IsHandleCreated Then GetScrollInfo(target.Handle, 1, state)
        Return state
    End Function
    Private Function Thumb(state As ScrollInfo) As Rectangle
        Dim range = state.Max - state.Min + 1
        If state.Page <= 0 OrElse range <= state.Page Then Return Rectangle.Empty
        Dim wide = LogicalToDeviceUnits(4) + CInt(LogicalToDeviceUnits(2) * HotFade.Amount)
        Dim length = Math.Max(LogicalToDeviceUnits(28), CInt(CLng(Height) * state.Page \ range))
        Dim top = CInt(CLng(Height - length) * state.Position \ Math.Max(1, range - state.Page))
        Return New Rectangle(Width - LogicalToDeviceUnits(4) - wide, Math.Min(top, Height - length), wide, length)
    End Function
    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        HotFade.Go(True)
        MyBase.OnMouseEnter(e)
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        If grabbedAt < 0 Then HotFade.Go(False)
        MyBase.OnMouseLeave(e)
    End Sub
    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        Dim bar = Thumb(Info())
        If bar.IsEmpty OrElse e.Button <> MouseButtons.Left Then Return
        'Neben dem Griff: an die angeklickte Stelle springen
        grabbedAt = If(e.Y >= bar.Top AndAlso e.Y < bar.Bottom, e.Y - bar.Top, bar.Height \ 2)
        ScrollTo(e.Y)
    End Sub
    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        If grabbedAt >= 0 Then ScrollTo(e.Y)
    End Sub
    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        grabbedAt = -1
        If Not ClientRectangle.Contains(e.Location) Then HotFade.Go(False)
    End Sub
    Private Sub ScrollTo(y As Integer)
        Dim state = Info()
        Dim bar = Thumb(state)
        If bar.IsEmpty Then Return
        Dim room = Math.Max(1, Height - bar.Height)
        Dim share = Math.Max(0, Math.Min(room, y - grabbedAt))
        Dim position As New Point(0, CInt(CLng(state.Max - state.Min + 1 - state.Page) * share \ room))
        SetScrollPosition(target.Handle, WM_USER + 222, IntPtr.Zero, position)
        Invalidate()
    End Sub
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.Clear(target.BackColor)
        Dim bar = Thumb(Info())
        If Not bar.IsEmpty Then Theme.FillRounded(e.Graphics, bar, bar.Width \ 2, Theme.Blend(target.BackColor, Theme.LineStrong, 0.65F + 0.35F * HotFade.Amount))
    End Sub

    <Runtime.InteropServices.StructLayout(Runtime.InteropServices.LayoutKind.Sequential)>
    Private Structure ScrollInfo
        Public Size, Mask, Min, Max, Page, Position, TrackPosition As Integer
    End Structure
    <Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function GetScrollInfo(hWnd As IntPtr, bar As Integer, ByRef state As ScrollInfo) As Boolean
    End Function
    <Runtime.InteropServices.DllImport("user32.dll", EntryPoint:="SendMessageW")>
    Private Shared Function SetScrollPosition(hWnd As IntPtr, message As Integer, wParam As IntPtr, ByRef position As Point) As IntPtr
    End Function
End Class

'Längere Texte zum Lesen. Zwischentitel, Aufzählungen und "Name: Wert" werden aus dem reinen Text erkannt.
Public Class InfoText
    Inherits Panel

    Private Const WM_SETREDRAW As Integer = &HB
    Private Const EM_SETPARAFORMAT As Integer = &H447
    Private ReadOnly TitleFont As Font = Theme.StrongFont(11)
    Private ReadOnly Reader As New RichTextBox() With {.BorderStyle = BorderStyle.None, .[ReadOnly] = True, .ScrollBars = RichTextBoxScrollBars.ForcedVertical, .DetectUrls = False}
    Private ReadOnly Rail As New SlimScroll(Reader)
    Private content As String = ""

    Public Sub New()
        BackColor = Theme.Card
        ForeColor = Theme.Ink
        Font = Theme.UiFont(9.5F)
        Margin = New Padding(0)
        Controls.Add(Rail)
        Controls.Add(Reader)
        AddHandler Reader.HandleCreated, Sub() Restyle()
    End Sub
    'Name und Wert in getrennten Farben, zum Beispiel "Lizenz: MIT"
    <DefaultValue(False)>
    Public Property KeyValues As Boolean

    Public Overrides Property Text As String
        Get
            Return content
        End Get
        Set(value As String)
            content = If(value, "")
            Restyle()
        End Set
    End Property
    Protected Overrides Sub OnLayout(e As LayoutEventArgs)
        MyBase.OnLayout(e)
        'Der eigene Balken des Textfelds liegt außerhalb der sichtbaren Fläche
        Dim gap = LogicalToDeviceUnits(18)
        Reader.SetBounds(0, 0, Math.Max(10, Width - gap + SystemInformation.GetVerticalScrollBarWidthForDpi(DeviceDpi)), Height)
        Rail.SetBounds(Width - gap, 0, gap, Height)
    End Sub
    Public Sub Restyle()
        Reader.BackColor = BackColor
        If Not Reader.IsHandleCreated Then Return
        SendMessage(Reader.Handle, WM_SETREDRAW, 0, 0)
        Dim rows = Regex.Replace(content.Trim(), "(\r?\n[ \t]*){3,}", vbLf & vbLf).Replace(vbCr, "").Split(vbLf(0))
        Dim levels(rows.Length - 1) As Integer
        Dim titles(rows.Length - 1) As Boolean
        For i = 0 To rows.Length - 1
            Dim indent = rows(i).Length - rows(i).TrimStart().Length
            Dim body = rows(i).Trim()
            titles(i) = Regex.IsMatch(rows(i), "^(\S.*:|v\d{4}\.\d+\.\d+|Changelog)\s*$")
            If body.StartsWith("- ") Then
                levels(i) = indent \ 2 + 1
                body = "• " & body.Substring(2).TrimStart()
            ElseIf indent > 0 AndAlso i > 0 Then
                levels(i) = levels(i - 1) 'Fortsetzung der Zeile darüber
            End If
            rows(i) = If(titles(i), body.TrimEnd(":"c), body)
        Next
        Reader.Text = String.Join(vbLf, rows)
        Reader.SelectAll()
        Reader.SelectionFont = Font
        Reader.SelectionColor = ForeColor
        SetSpacing(0)
        Dim start = 0
        For i = 0 To rows.Length - 1
            Dim colon = rows(i).IndexOf(": ")
            Reader.Select(start, rows(i).Length)
            If titles(i) Then
                Reader.SelectionFont = TitleFont
                SetSpacing(If(i = 0, 0, 160))
            ElseIf levels(i) > 0 Then
                Dim hang = LogicalToDeviceUnits(10)
                Reader.SelectionIndent = LogicalToDeviceUnits(16) * (levels(i) - 1) + If(rows(i).StartsWith("•"), 0, hang)
                Reader.SelectionHangingIndent = If(rows(i).StartsWith("•"), hang, 0)
            ElseIf KeyValues AndAlso colon > 0 Then
                Reader.Select(start, colon + 1)
                Reader.SelectionColor = Theme.Muted
            End If
            start += rows(i).Length + 1
        Next
        Reader.Select(0, 0)
        SendMessage(Reader.Handle, WM_SETREDRAW, 1, 0)
        Reader.Invalidate()
        Rail.Invalidate()
    End Sub
    '1,2-facher Zeilenabstand für die Auswahl, dazu Abstand davor in Zwanzigstelpunkt
    Private Sub SetSpacing(before As Integer)
        Dim format(187) As Byte 'PARAFORMAT2
        BitConverter.GetBytes(format.Length).CopyTo(format, 0)
        BitConverter.GetBytes(&H140).CopyTo(format, 4)
        BitConverter.GetBytes(before).CopyTo(format, 156)
        BitConverter.GetBytes(24).CopyTo(format, 164)
        format(170) = 5
        SendFormat(Reader.Handle, EM_SETPARAFORMAT, IntPtr.Zero, format)
    End Sub
    <Runtime.InteropServices.DllImport("user32.dll", EntryPoint:="SendMessageW")>
    Private Shared Function SendMessage(hWnd As IntPtr, message As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function
    <Runtime.InteropServices.DllImport("user32.dll", EntryPoint:="SendMessageW")>
    Private Shared Function SendFormat(hWnd As IntPtr, message As Integer, wParam As IntPtr, format As Byte()) As IntPtr
    End Function
End Class

Public Class ModernToolTip
    Inherits ToolTip

    Private ReadOnly TipFont As Font = Theme.SmallFont(9)

    Public Sub New()
        OwnerDraw = True
        AddHandler Popup, Sub(sender, e)
                              Dim text = TextRenderer.MeasureText(GetToolTip(e.AssociatedControl), TipFont, New Size(e.AssociatedControl.LogicalToDeviceUnits(300), 0), TextFormatFlags.WordBreak)
                              e.ToolTipSize = New Size(text.Width + e.AssociatedControl.LogicalToDeviceUnits(12), text.Height + e.AssociatedControl.LogicalToDeviceUnits(10))
                          End Sub
        AddHandler Draw, Sub(sender, e)
                             e.Graphics.Clear(Theme.Toast)
                             TextRenderer.DrawText(e.Graphics, e.ToolTipText, TipFont, e.Bounds, Theme.OnToast,
                                 TextFormatFlags.WordBreak Or TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
                         End Sub
    End Sub
End Class

'Menüs in den Farben der Oberfläche. Das Symbol eines Eintrags steht in dessen Tag.
Public Class MenuPainter
    Inherits ToolStripProfessionalRenderer

    Private ReadOnly SymbolFont As Font = Theme.IconFont(10)
    Private ReadOnly ArrowFont As Font = Theme.IconFont(7)
    Private Shared ReadOnly SymbolSpace As New Bitmap(1, 1)

    Public Shared Sub Apply(menu As ToolStripDropDown)
        menu.Renderer = New MenuPainter()
        Recolor(menu)
        menu.Font = Theme.UiFont(10)
        'Platz für die Symbole freihalten, gezeichnet werden sie im Hintergrund
        menu.ImageScalingSize = New Size(menu.LogicalToDeviceUnits(32), menu.LogicalToDeviceUnits(16))
        AddHandler menu.HandleCreated, Sub() Theme.StyleBorderless(menu.Handle)
        If menu.IsHandleCreated Then Theme.StyleBorderless(menu.Handle)
        For Each item In menu.Items.OfType(Of ToolStripMenuItem)()
            item.Image = SymbolSpace
            item.Padding = New Padding(0, menu.LogicalToDeviceUnits(6), 0, menu.LogicalToDeviceUnits(6))
            If item.HasDropDownItems Then Apply(item.DropDown)
        Next
        If menu.Items.Count = 0 Then Return
        menu.Items(0).Margin = New Padding(0, menu.LogicalToDeviceUnits(6), 0, 0)
        menu.Items(menu.Items.Count - 1).Margin = New Padding(0, 0, 0, menu.LogicalToDeviceUnits(6))
    End Sub
    Public Shared Sub Recolor(menu As ToolStripDropDown)
        menu.BackColor = Theme.Card
        menu.ForeColor = Theme.Ink
        For Each item In menu.Items.OfType(Of ToolStripMenuItem)()
            If item.HasDropDownItems Then Recolor(item.DropDown)
        Next
    End Sub
    Protected Overrides Sub OnRenderToolStripBackground(e As ToolStripRenderEventArgs)
        e.Graphics.Clear(Theme.Card)
    End Sub
    Protected Overrides Sub OnRenderToolStripBorder(e As ToolStripRenderEventArgs)
    End Sub
    Protected Overrides Sub OnRenderImageMargin(e As ToolStripRenderEventArgs)
    End Sub
    Protected Overrides Sub OnRenderItemImage(e As ToolStripItemImageRenderEventArgs)
    End Sub
    Protected Overrides Sub OnRenderMenuItemBackground(e As ToolStripItemRenderEventArgs)
        Dim marked = e.Item.Selected AndAlso e.Item.Enabled
        Dim inset = e.ToolStrip.LogicalToDeviceUnits(6)
        If marked Then Theme.FillRounded(e.Graphics, New Rectangle(inset, 0, e.Item.Width - inset * 2, e.Item.Height), e.ToolStrip.LogicalToDeviceUnits(8), Theme.Tint(Theme.Card, 0.08F), If(Theme.IsHighContrast, Theme.Ink, Color.Empty))
        Dim glyph = TryCast(e.Item.Tag, String)
        If glyph IsNot Nothing Then
            Theme.DrawGlyph(e.Graphics, glyph, SymbolFont, New Rectangle(inset, 0, e.ToolStrip.LogicalToDeviceUnits(32), e.Item.Height), If(marked, Theme.Ink, If(e.Item.Enabled, Theme.Muted, Theme.Blend(Theme.Card, Theme.Ink, 0.3F))))
        End If
    End Sub
    Protected Overrides Sub OnRenderSeparator(e As ToolStripSeparatorRenderEventArgs)
        Using p As New Pen(Theme.Line)
            Dim inset = e.ToolStrip.LogicalToDeviceUnits(14)
            e.Graphics.DrawLine(p, inset, e.Item.Height \ 2, e.Item.Width - inset, e.Item.Height \ 2)
        End Using
    End Sub
    Protected Overrides Sub OnRenderItemText(e As ToolStripItemTextRenderEventArgs)
        e.TextColor = If(e.Item.Enabled, Theme.Ink, Theme.Blend(Theme.Card, Theme.Ink, 0.4F))
        e.TextRectangle = New Rectangle(e.TextRectangle.X, 0, e.TextRectangle.Width, e.Item.Height)
        e.TextFormat = (e.TextFormat And Not TextFormatFlags.Bottom) Or TextFormatFlags.VerticalCenter
        MyBase.OnRenderItemText(e)
    End Sub
    Protected Overrides Sub OnRenderArrow(e As ToolStripArrowRenderEventArgs)
        Dim side = e.ArrowRectangle
        Theme.DrawGlyph(e.Graphics, ChrW(&HE76C), ArrowFont, New Rectangle(side.X - side.Width, 0, side.Width * 2, e.Item.Height), If(e.Item.Enabled, Theme.Muted, Theme.Blend(Theme.Card, Theme.Ink, 0.3F)))
    End Sub
End Class
