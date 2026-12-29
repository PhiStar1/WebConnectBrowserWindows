<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ConnectToNAS
    Inherits ModernForm

    'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Wird vom Windows Form-Designer benötigt.
    Private components As System.ComponentModel.IContainer

    'Hinweis: Die folgende Prozedur ist für den Windows Form-Designer erforderlich.
    'Das Bearbeiten ist mit dem Windows Form-Designer möglich.  
    'Das Bearbeiten mit dem Code-Editor ist nicht möglich.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Header = New HeadingLabel()
        Synology = New AppTile()
        QNAP = New AppTile()
        Buffalo = New AppTile()
        WesternDigital = New AppTile()
        Asustor = New AppTile()
        FRITZNAS = New AppTile()
        Tiles = New TableLayoutPanel()
        ManualConnection = New ActionButton()
        Cancel = New ActionButton()
        Actions = New TableLayoutPanel()
        Root = New TableLayoutPanel()
        Tiles.SuspendLayout()
        Actions.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Header
        ' 
        Header.Margin = New Padding(23, 0, 36, 10)
        Header.Text = "ConnectToNAS.Header"
        Header.Name = "Header"
        Header.TabIndex = 0
        ' 
        ' Synology
        ' 
        Synology.BrandColor = Color.FromArgb(60, 70, 80)
        Synology.Logo = "synology"
        Synology.Text = "Synology"
        Synology.Name = "Synology"
        Synology.TabIndex = 1
        ' 
        ' QNAP
        ' 
        QNAP.BrandColor = Color.FromArgb(0, 137, 207)
        QNAP.Logo = "qnap"
        QNAP.Text = "QNAP"
        QNAP.Name = "QNAP"
        QNAP.TabIndex = 2
        ' 
        ' Buffalo
        ' 
        Buffalo.BrandColor = Color.FromArgb(200, 16, 46)
        Buffalo.Glyph = ChrW(&HEDA2)
        Buffalo.Text = "Buffalo"
        Buffalo.Name = "Buffalo"
        Buffalo.TabIndex = 3
        ' 
        ' WesternDigital
        ' 
        WesternDigital.BrandColor = Color.FromArgb(0, 81, 149)
        WesternDigital.Glyph = ChrW(&HEDA2)
        WesternDigital.Text = "Western Digital"
        WesternDigital.Name = "WesternDigital"
        WesternDigital.TabIndex = 4
        ' 
        ' Asustor
        ' 
        Asustor.BrandColor = Color.FromArgb(43, 43, 43)
        Asustor.Glyph = ChrW(&HEDA2)
        Asustor.Text = "Asustor"
        Asustor.Name = "Asustor"
        Asustor.TabIndex = 5
        ' 
        ' FRITZNAS
        ' 
        FRITZNAS.BrandColor = Color.FromArgb(226, 0, 26)
        FRITZNAS.Logo = "fritz"
        FRITZNAS.Text = "FRITZ!NAS"
        FRITZNAS.Name = "FRITZNAS"
        FRITZNAS.TabIndex = 6
        ' 
        ' Tiles
        ' 
        Tiles.AutoSize = True
        Tiles.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Tiles.ColumnCount = 6
        Tiles.ColumnStyles.Add(New ColumnStyle())
        Tiles.ColumnStyles.Add(New ColumnStyle())
        Tiles.ColumnStyles.Add(New ColumnStyle())
        Tiles.ColumnStyles.Add(New ColumnStyle())
        Tiles.ColumnStyles.Add(New ColumnStyle())
        Tiles.ColumnStyles.Add(New ColumnStyle())
        Tiles.Controls.Add(Synology, 0, 0)
        Tiles.Controls.Add(QNAP, 1, 0)
        Tiles.Controls.Add(Buffalo, 2, 0)
        Tiles.Controls.Add(WesternDigital, 3, 0)
        Tiles.Controls.Add(Asustor, 4, 0)
        Tiles.Controls.Add(FRITZNAS, 5, 0)
        Tiles.RowCount = 1
        Tiles.RowStyles.Add(New RowStyle())
        Tiles.Margin = New Padding(0)
        Tiles.Name = "Tiles"
        Tiles.TabIndex = 7
        ' 
        ' ManualConnection
        ' 
        ManualConnection.Margin = New Padding(0)
        ManualConnection.Text = "Enter IP address instead"
        ManualConnection.Name = "ManualConnection"
        ManualConnection.TabIndex = 8
        ' 
        ' Cancel
        ' 
        Cancel.Anchor = AnchorStyles.Right
        Cancel.Text = "Cancel"
        Cancel.Name = "Cancel"
        Cancel.TabIndex = 9
        ' 
        ' Actions
        ' 
        Actions.AutoSize = True
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Actions.ColumnCount = 2
        Actions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        Actions.ColumnStyles.Add(New ColumnStyle())
        Actions.Controls.Add(ManualConnection, 0, 0)
        Actions.Controls.Add(Cancel, 1, 0)
        Actions.RowCount = 1
        Actions.RowStyles.Add(New RowStyle())
        Actions.Dock = DockStyle.Fill
        Actions.Margin = New Padding(23, 12, 23, 0)
        Actions.Name = "Actions"
        Actions.TabIndex = 10
        ' 
        ' Root
        ' 
        Root.AutoSize = True
        Root.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Root.ColumnCount = 1
        Root.ColumnStyles.Add(New ColumnStyle())
        Root.Controls.Add(Header, 0, 0)
        Root.Controls.Add(Tiles, 0, 1)
        Root.Controls.Add(Actions, 0, 2)
        Root.RowCount = 3
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.Location = New Point(0, 0)
        Root.Padding = New Padding(5, 18, 5, 26)
        Root.Name = "Root"
        Root.TabIndex = 11
        ' 
        ' ConnectToNAS
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        Name = "ConnectToNAS"
        Text = "WebConnect.ConnectToNAS"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        Actions.ResumeLayout(False)
        Actions.PerformLayout()
        Tiles.ResumeLayout(False)
        Tiles.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Header As HeadingLabel
    Friend WithEvents Synology As AppTile
    Friend WithEvents QNAP As AppTile
    Friend WithEvents Buffalo As AppTile
    Friend WithEvents WesternDigital As AppTile
    Friend WithEvents Asustor As AppTile
    Friend WithEvents FRITZNAS As AppTile
    Friend WithEvents Tiles As TableLayoutPanel
    Friend WithEvents ManualConnection As ActionButton
    Friend WithEvents Cancel As ActionButton
    Friend WithEvents Actions As TableLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
End Class
