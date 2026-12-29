Imports System.ComponentModel
Imports System.Drawing.Drawing2D

'Zeichnet das App-Logo als Vektorgrafik: eine Weltkugel, deren Küstenlinie ein W bildet.
Public Module Globe

    'Die Küstenlinie wiederholt sich alle 90 Grad. Bei jedem Vielfachen davon steht das W mittig.
    Private Const HalfPeriod As Single = 45

    Public Sub Draw(g As Graphics, bounds As RectangleF, rotation As Single)
        Draw(g, bounds, rotation, bounds)
    End Sub
    'Zeichnet nur den sichtbaren Teil, damit auch ein sehr großer Globus schnell bleibt
    Public Sub Draw(g As Graphics, bounds As RectangleF, rotation As Single, visible As RectangleF)
        Dim side = Math.Min(bounds.Width, bounds.Height)
        If side < 1 Then Return
        Dim ball As New RectangleF(bounds.X + (bounds.Width - side) / 2.0F, bounds.Y + (bounds.Height - side) / 2.0F, side, side)
        Dim part = RectangleF.Intersect(ball, visible)
        Dim area = Rectangle.FromLTRB(CInt(Math.Floor(part.Left)), CInt(Math.Floor(part.Top)), CInt(Math.Ceiling(part.Right)), CInt(Math.Ceiling(part.Bottom)))
        If area.Width < 1 OrElse area.Height < 1 Then Return
        Dim state = g.Save()
        g.SetClip(area, CombineMode.Intersect)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.Half
        'Als Füllmuster gezeichnet, weil ein Clip auf den Kreis keine geglätteten Ränder hätte
        Using surface As New Bitmap(area.Width, area.Height)
            Using canvas = Graphics.FromImage(surface)
                canvas.TranslateTransform(ball.X - area.X, ball.Y - area.Y)
                PaintSurface(canvas, side, rotation)
            End Using
            Using fill As New TextureBrush(surface, WrapMode.TileFlipXY)
                fill.TranslateTransform(area.X, area.Y)
                g.FillEllipse(fill, ball)
            End Using
        End Using
        'Auf hellem Grund verliefe sich die weiße Brandung am Rand, eine feine Linie schließt den Kreis
        If side >= 90 Then
            Dim width = Math.Max(1.0F, side * 0.006F)
            Using rim As New Pen(Color.FromArgb(60, Theme.GlobeSeaDeep), width)
                g.DrawEllipse(rim, RectangleF.Inflate(ball, -width / 2, -width / 2))
            End Using
        End If
        g.Restore(state)
    End Sub

    Private Sub PaintSurface(g As Graphics, side As Single, rotation As Single)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.Half
        Dim r = side / 2.0F
        Dim coast = CoastLine(r, rotation)
        Dim land As New List(Of PointF)(coast)
        land.Add(New PointF(side * 2, side * 2))
        land.Add(New PointF(-side, side * 2))
        Using sea As New LinearGradientBrush(New PointF(0, -1), New PointF(0, side + 1), Theme.GlobeSea, Theme.GlobeSeaDeep),
              ground As New LinearGradientBrush(New PointF(0, r * 0.45F), New PointF(0, r * 2.45F), Theme.GlobeLand, Theme.GlobeLandDeep),
              surf As New Pen(Color.White, r * If(side < 40, 0.24F, 0.2F)) With {.LineJoin = LineJoin.Round}
            ground.WrapMode = WrapMode.TileFlipXY
            g.FillRectangle(sea, -1, 0, side + 2, side + 1)
            g.FillPolygon(ground, land.ToArray())
            g.DrawLines(surf, coast)
        End Using
    End Sub

    Private Function CoastLine(r As Single, rotation As Single) As PointF()
        Const Steps = 8
        Dim points As New List(Of PointF)
        Dim shift = rotation Mod (HalfPeriod * 2)
        For i = -5 * Steps To 5 * Steps
            Dim position = i / Steps
            'Zickzack zwischen Gipfel (1) und Bucht (-1)
            Dim height = Math.Abs(Math.Abs(position) Mod 2 - 1) * 2 - 1
            Dim lat = (height * 31 - 1) * Math.PI / 180
            Dim lon = position * HalfPeriod + shift
            'Zu den Polen hin enger, damit die Linie der Kugelform folgt
            Dim x = lon / 90 * (1 - 0.374 * (1 - Math.Cos(lat)))
            points.Add(New PointF(CSng(r + x * r), CSng(r - Math.Sin(lat) * r)))
        Next
        Return points.ToArray()
    End Function
End Module

'Globus als Steuerelement: auf dem Startbildschirm Fortschrittsanzeige, sonst Bild
Public Class GlobeView
    Inherits Control

    Private _value As Integer
    Private _rotation As Single

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw Or ControlStyles.SupportsTransparentBackColor, True)
        SetStyle(ControlStyles.Selectable, False)
        BackColor = Color.Transparent
        TabStop = False
        AccessibleRole = AccessibleRole.Graphic
    End Sub

    'Fortschritt von 0 bis 100. Nach jedem Viertel dreht sich der Globus weiter, bis das W wieder mittig steht.
    <DefaultValue(0)>
    Public Property Value As Integer
        Get
            Return _value
        End Get
        Set(newValue As Integer)
            newValue = Math.Max(0, Math.Min(100, newValue))
            If newValue = _value Then Return
            Dim target = (newValue \ 25) * 90.0F
            _value = newValue
            If IsHandleCreated AndAlso Visible AndAlso Theme.AnimationsEnabled Then
                While _rotation < target
                    _rotation = Math.Min(target, _rotation + 12)
                    Refresh()
                End While
            End If
            _rotation = target
            Refresh()
        End Set
    End Property

    'Größe des Globus im Verhältnis zur Breite. Über 1 ragt er wie ein Horizont ins Bild.
    <DefaultValue(0.0F)>
    Public Property Horizon As Single

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        TryCast(FindForm(), ModernForm)?.StartDrag(e)
    End Sub
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        If Horizon <= 0 Then
            Globe.Draw(e.Graphics, New RectangleF(1, 1, Width - 2, Height - 2), _rotation)
        Else
            Dim side = Width * Horizon
            Globe.Draw(e.Graphics, New RectangleF((Width - side) / 2.0F, 2, side, side), _rotation, New RectangleF(0, 0, Width, Height))
        End If
    End Sub
End Class
