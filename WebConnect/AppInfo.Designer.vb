<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AppInfo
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
        Description = New BodyLabel()
        AppName = New HeadingLabel()
        TwitchLink = New LinkLabel()
        YouTubeLink = New LinkLabel()
        TikTokLink = New LinkLabel()
        InstagramLink = New LinkLabel()
        SideLayout = New TableLayoutPanel()
        Picture = New GlobeView()
        SidePanel = New Panel()
        VersionInfo = New InfoText()
        ExitAppInfo = New CloseButton()
        SideLayout.SuspendLayout()
        SidePanel.SuspendLayout()
        SuspendLayout()
        ' 
        ' Description
        ' 
        Description.Visible = False
        Description.Name = "Description"
        Description.TabIndex = 0
        ' 
        ' AppName
        ' 
        AppName.Font = Theme.HeadingFont(24)
        AppName.Margin = New Padding(2, 0, 0, 14)
        AppName.Text = "WebConnect"
        AppName.Name = "AppName"
        AppName.TabIndex = 1
        ' 
        ' TwitchLink
        ' 
        TwitchLink.ActiveLinkColor = Theme.AccentHover
        TwitchLink.AutoSize = True
        TwitchLink.LinkBehavior = LinkBehavior.HoverUnderline
        TwitchLink.LinkColor = Theme.Accent
        TwitchLink.Margin = New Padding(0, 0, 0, 7)
        TwitchLink.Text = "TwitchLink"
        TwitchLink.Name = "TwitchLink"
        TwitchLink.TabIndex = 2
        ' 
        ' YouTubeLink
        ' 
        YouTubeLink.ActiveLinkColor = Theme.AccentHover
        YouTubeLink.AutoSize = True
        YouTubeLink.LinkBehavior = LinkBehavior.HoverUnderline
        YouTubeLink.LinkColor = Theme.Accent
        YouTubeLink.Margin = New Padding(0, 0, 0, 7)
        YouTubeLink.Text = "YouTubeLink"
        YouTubeLink.Name = "YouTubeLink"
        YouTubeLink.TabIndex = 3
        ' 
        ' TikTokLink
        ' 
        TikTokLink.ActiveLinkColor = Theme.AccentHover
        TikTokLink.AutoSize = True
        TikTokLink.LinkBehavior = LinkBehavior.HoverUnderline
        TikTokLink.LinkColor = Theme.Accent
        TikTokLink.Margin = New Padding(0, 0, 0, 7)
        TikTokLink.Text = "TikTokLink"
        TikTokLink.Name = "TikTokLink"
        TikTokLink.TabIndex = 4
        ' 
        ' InstagramLink
        ' 
        InstagramLink.ActiveLinkColor = Theme.AccentHover
        InstagramLink.AutoSize = True
        InstagramLink.LinkBehavior = LinkBehavior.HoverUnderline
        InstagramLink.LinkColor = Theme.Accent
        InstagramLink.Margin = New Padding(0, 0, 0, 7)
        InstagramLink.Text = "InstagramLink"
        InstagramLink.Name = "InstagramLink"
        InstagramLink.TabIndex = 5
        ' 
        ' SideLayout
        ' 
        SideLayout.AutoSize = True
        SideLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink
        SideLayout.ColumnCount = 1
        SideLayout.ColumnStyles.Add(New ColumnStyle())
        SideLayout.Controls.Add(AppName, 0, 0)
        SideLayout.Controls.Add(TwitchLink, 0, 1)
        SideLayout.Controls.Add(YouTubeLink, 0, 2)
        SideLayout.Controls.Add(TikTokLink, 0, 3)
        SideLayout.Controls.Add(InstagramLink, 0, 4)
        SideLayout.Controls.Add(Description, 0, 5)
        SideLayout.RowCount = 6
        SideLayout.RowStyles.Add(New RowStyle())
        SideLayout.RowStyles.Add(New RowStyle())
        SideLayout.RowStyles.Add(New RowStyle())
        SideLayout.RowStyles.Add(New RowStyle())
        SideLayout.RowStyles.Add(New RowStyle())
        SideLayout.RowStyles.Add(New RowStyle())
        SideLayout.Location = New Point(30, 30)
        SideLayout.Name = "SideLayout"
        SideLayout.TabIndex = 6
        ' 
        ' Picture
        ' 
        Picture.Dock = DockStyle.Bottom
        Picture.Horizon = 1.25F
        Picture.Size = New Size(320, 300)
        Picture.Name = "Picture"
        Picture.TabIndex = 7
        ' 
        ' SidePanel
        ' 
        SidePanel.Controls.Add(SideLayout)
        SidePanel.Controls.Add(Picture)
        SidePanel.BackColor = Theme.Chrome
        SidePanel.Dock = DockStyle.Left
        SidePanel.Size = New Size(320, 540)
        SidePanel.Name = "SidePanel"
        SidePanel.TabIndex = 8
        ' 
        ' VersionInfo
        ' 
        VersionInfo.BackColor = Theme.Surface
        VersionInfo.KeyValues = True
        VersionInfo.Location = New Point(350, 72)
        VersionInfo.Size = New Size(500, 446)
        VersionInfo.Name = "VersionInfo"
        VersionInfo.TabIndex = 9
        ' 
        ' ExitAppInfo
        ' 
        ExitAppInfo.Text = "OK"
        ExitAppInfo.Name = "ExitAppInfo"
        ExitAppInfo.TabIndex = 10
        ' 
        ' AppInfo
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AcceptButton = ExitAppInfo
        CancelButton = ExitAppInfo
        ClientSize = New Size(860, 540)
        Controls.Add(ExitAppInfo)
        Controls.Add(VersionInfo)
        Controls.Add(SidePanel)
        ShowTitle = True
        TitleLeft = 350
        Name = "AppInfo"
        Text = "WebConnect.AppInfo"
        SidePanel.ResumeLayout(False)
        SidePanel.PerformLayout()
        SideLayout.ResumeLayout(False)
        SideLayout.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Description As BodyLabel
    Friend WithEvents AppName As HeadingLabel
    Friend WithEvents TwitchLink As LinkLabel
    Friend WithEvents YouTubeLink As LinkLabel
    Friend WithEvents TikTokLink As LinkLabel
    Friend WithEvents InstagramLink As LinkLabel
    Friend WithEvents SideLayout As TableLayoutPanel
    Friend WithEvents Picture As GlobeView
    Friend WithEvents SidePanel As Panel
    Friend WithEvents VersionInfo As InfoText
    Friend WithEvents ExitAppInfo As CloseButton
End Class
