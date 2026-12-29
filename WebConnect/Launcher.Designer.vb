<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Launcher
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
        AI = New BodyLabel()
        ChatGPT = New AppTile()
        Copilot = New AppTile()
        DALLE = New AppTile()
        ImageCreator = New AppTile()
        Soundraw = New AppTile()
        AITiles = New FlowLayoutPanel()
        AIGroup = New TableLayoutPanel()
        Music = New BodyLabel()
        Spotify = New AppTile()
        AppleMusic = New AppTile()
        AmazonMusic = New AppTile()
        SoundCloud = New AppTile()
        YTMusic = New AppTile()
        MusicTiles = New FlowLayoutPanel()
        MusicGroup = New TableLayoutPanel()
        Videos = New BodyLabel()
        YouTube = New AppTile()
        Netflix = New AppTile()
        AmazonPrimeVideo = New AppTile()
        Sky = New AppTile()
        Disney = New AppTile()
        VideosTiles = New FlowLayoutPanel()
        VideosGroup = New TableLayoutPanel()
        Cloud = New BodyLabel()
        iCloud = New AppTile()
        OneDrive = New AppTile()
        Dropbox = New AppTile()
        GoogleDrive = New AppTile()
        CloudTiles = New FlowLayoutPanel()
        CloudGroup = New TableLayoutPanel()
        Chats = New BodyLabel()
        Discord = New AppTile()
        Teams = New AppTile()
        Snapchat = New AppTile()
        WhatsApp = New AppTile()
        ChatsTiles = New FlowLayoutPanel()
        ChatsGroup = New TableLayoutPanel()
        Fitness = New BodyLabel()
        GarminConnect = New AppTile()
        PolarFlow = New AppTile()
        Strava = New AppTile()
        FitnessTiles = New FlowLayoutPanel()
        FitnessGroup = New TableLayoutPanel()
        Devices = New BodyLabel()
        Router = New AppTile()
        NAS = New AppTile()
        DevicesTiles = New FlowLayoutPanel()
        DevicesGroup = New TableLayoutPanel()
        Important = New NoteLabel()
        ServicesPanel = New TableLayoutPanel()
        BackToServices = New IconButton()
        RouterQuestion = New HeadingLabel()
        RouterHeader = New FlowLayoutPanel()
        ASUS = New AppTile()
        FRITZBox = New AppTile()
        Synology = New AppTile()
        tplink = New AppTile()
        Cisco = New AppTile()
        DLink = New AppTile()
        TelekomSpeedport = New AppTile()
        Vodafone = New AppTile()
        RouterTiles = New TableLayoutPanel()
        ManualConnection = New ActionButton()
        RouterPanel = New TableLayoutPanel()
        Root = New TableLayoutPanel()
        AITiles.SuspendLayout()
        AIGroup.SuspendLayout()
        MusicTiles.SuspendLayout()
        MusicGroup.SuspendLayout()
        VideosTiles.SuspendLayout()
        VideosGroup.SuspendLayout()
        CloudTiles.SuspendLayout()
        CloudGroup.SuspendLayout()
        ChatsTiles.SuspendLayout()
        ChatsGroup.SuspendLayout()
        FitnessTiles.SuspendLayout()
        FitnessGroup.SuspendLayout()
        DevicesTiles.SuspendLayout()
        DevicesGroup.SuspendLayout()
        ServicesPanel.SuspendLayout()
        RouterHeader.SuspendLayout()
        RouterTiles.SuspendLayout()
        RouterPanel.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' AI
        ' 
        AI.Text = "AI"
        AI.Font = Theme.StrongFont(10.5F)
        AI.Margin = New Padding(23, 0, 0, 4)
        AI.Name = "AI"
        AI.TabIndex = 0
        ' 
        ' ChatGPT
        ' 
        ChatGPT.BrandColor = Color.FromArgb(16, 163, 127)
        ChatGPT.Glyph = ChrW(&HE8BD)
        ChatGPT.Text = "ChatGPT"
        ChatGPT.Name = "ChatGPT"
        ChatGPT.TabIndex = 1
        ' 
        ' Copilot
        ' 
        Copilot.BrandColor = Color.FromArgb(40, 112, 234)
        Copilot.Glyph = ChrW(&HE99A)
        Copilot.Text = "Copilot"
        Copilot.Name = "Copilot"
        Copilot.TabIndex = 2
        ' 
        ' DALLE
        ' 
        DALLE.BrandColor = Color.FromArgb(65, 41, 145)
        DALLE.Glyph = ChrW(&HE790)
        DALLE.Text = "DALL·E"
        DALLE.Name = "DALLE"
        DALLE.TabIndex = 3
        ' 
        ' ImageCreator
        ' 
        ImageCreator.BrandColor = Color.FromArgb(0, 128, 157)
        ImageCreator.Glyph = ChrW(&HEB9F)
        ImageCreator.Text = "Bing Image Creator"
        ImageCreator.Name = "ImageCreator"
        ImageCreator.TabIndex = 4
        ' 
        ' Soundraw
        ' 
        Soundraw.BrandColor = Color.FromArgb(242, 194, 48)
        Soundraw.Glyph = ChrW(&HE9E9)
        Soundraw.Text = "Soundraw"
        Soundraw.Name = "Soundraw"
        Soundraw.TabIndex = 5
        ' 
        ' AITiles
        ' 
        AITiles.AutoSize = True
        AITiles.AutoSizeMode = AutoSizeMode.GrowAndShrink
        AITiles.Controls.Add(ChatGPT)
        AITiles.Controls.Add(Copilot)
        AITiles.Controls.Add(DALLE)
        AITiles.Controls.Add(ImageCreator)
        AITiles.Controls.Add(Soundraw)
        AITiles.Margin = New Padding(0)
        AITiles.WrapContents = False
        AITiles.Name = "AITiles"
        AITiles.TabIndex = 6
        ' 
        ' AIGroup
        ' 
        AIGroup.AutoSize = True
        AIGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink
        AIGroup.ColumnCount = 1
        AIGroup.ColumnStyles.Add(New ColumnStyle())
        AIGroup.Controls.Add(AI, 0, 0)
        AIGroup.Controls.Add(AITiles, 0, 1)
        AIGroup.RowCount = 2
        AIGroup.RowStyles.Add(New RowStyle())
        AIGroup.RowStyles.Add(New RowStyle())
        AIGroup.Margin = New Padding(0, 0, 24, 14)
        AIGroup.Name = "AIGroup"
        AIGroup.TabIndex = 7
        ' 
        ' Music
        ' 
        Music.Text = "Music"
        Music.Font = Theme.StrongFont(10.5F)
        Music.Margin = New Padding(23, 0, 0, 4)
        Music.Name = "Music"
        Music.TabIndex = 8
        ' 
        ' Spotify
        ' 
        Spotify.BrandColor = Color.FromArgb(29, 185, 84)
        Spotify.Logo = "spotify"
        Spotify.Text = "Spotify"
        Spotify.Name = "Spotify"
        Spotify.TabIndex = 9
        ' 
        ' AppleMusic
        ' 
        AppleMusic.BrandColor = Color.FromArgb(250, 36, 60)
        AppleMusic.Logo = "applemusic"
        AppleMusic.Text = "Apple Music"
        AppleMusic.Name = "AppleMusic"
        AppleMusic.TabIndex = 10
        ' 
        ' AmazonMusic
        ' 
        AmazonMusic.BrandColor = Color.FromArgb(37, 209, 218)
        AmazonMusic.Glyph = ChrW(&HE7F6)
        AmazonMusic.Text = "Amazon Music"
        AmazonMusic.Name = "AmazonMusic"
        AmazonMusic.TabIndex = 11
        ' 
        ' SoundCloud
        ' 
        SoundCloud.BrandColor = Color.FromArgb(255, 85, 0)
        SoundCloud.Logo = "soundcloud"
        SoundCloud.Text = "SoundCloud"
        SoundCloud.Name = "SoundCloud"
        SoundCloud.TabIndex = 12
        ' 
        ' YTMusic
        ' 
        YTMusic.BrandColor = Color.FromArgb(230, 0, 0)
        YTMusic.Logo = "youtubemusic"
        YTMusic.Text = "YouTube Music"
        YTMusic.Name = "YTMusic"
        YTMusic.TabIndex = 13
        ' 
        ' MusicTiles
        ' 
        MusicTiles.AutoSize = True
        MusicTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink
        MusicTiles.Controls.Add(Spotify)
        MusicTiles.Controls.Add(AppleMusic)
        MusicTiles.Controls.Add(AmazonMusic)
        MusicTiles.Controls.Add(SoundCloud)
        MusicTiles.Controls.Add(YTMusic)
        MusicTiles.Margin = New Padding(0)
        MusicTiles.WrapContents = False
        MusicTiles.Name = "MusicTiles"
        MusicTiles.TabIndex = 14
        ' 
        ' MusicGroup
        ' 
        MusicGroup.AutoSize = True
        MusicGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink
        MusicGroup.ColumnCount = 1
        MusicGroup.ColumnStyles.Add(New ColumnStyle())
        MusicGroup.Controls.Add(Music, 0, 0)
        MusicGroup.Controls.Add(MusicTiles, 0, 1)
        MusicGroup.RowCount = 2
        MusicGroup.RowStyles.Add(New RowStyle())
        MusicGroup.RowStyles.Add(New RowStyle())
        MusicGroup.Margin = New Padding(0, 0, 24, 14)
        MusicGroup.Name = "MusicGroup"
        MusicGroup.TabIndex = 15
        ' 
        ' Videos
        ' 
        Videos.Text = "Videos"
        Videos.Font = Theme.StrongFont(10.5F)
        Videos.Margin = New Padding(23, 0, 0, 4)
        Videos.Name = "Videos"
        Videos.TabIndex = 16
        ' 
        ' YouTube
        ' 
        YouTube.BrandColor = Color.FromArgb(230, 0, 0)
        YouTube.Logo = "youtube"
        YouTube.Text = "YouTube"
        YouTube.Name = "YouTube"
        YouTube.TabIndex = 17
        ' 
        ' Netflix
        ' 
        Netflix.BrandColor = Color.FromArgb(178, 7, 16)
        Netflix.Logo = "netflix"
        Netflix.Text = "Netflix"
        Netflix.Name = "Netflix"
        Netflix.TabIndex = 18
        ' 
        ' AmazonPrimeVideo
        ' 
        AmazonPrimeVideo.BrandColor = Color.FromArgb(0, 168, 225)
        AmazonPrimeVideo.Glyph = ChrW(&HE768)
        AmazonPrimeVideo.Text = "Amazon Prime Video"
        AmazonPrimeVideo.Name = "AmazonPrimeVideo"
        AmazonPrimeVideo.TabIndex = 19
        ' 
        ' Sky
        ' 
        Sky.BrandColor = Color.FromArgb(0, 114, 201)
        Sky.Logo = "sky"
        Sky.Text = "Sky"
        Sky.Name = "Sky"
        Sky.TabIndex = 20
        ' 
        ' Disney
        ' 
        Disney.BrandColor = Color.FromArgb(17, 60, 207)
        Disney.Glyph = ChrW(&HE8B2)
        Disney.Text = "Disney+"
        Disney.Name = "Disney"
        Disney.TabIndex = 21
        ' 
        ' VideosTiles
        ' 
        VideosTiles.AutoSize = True
        VideosTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink
        VideosTiles.Controls.Add(YouTube)
        VideosTiles.Controls.Add(Netflix)
        VideosTiles.Controls.Add(AmazonPrimeVideo)
        VideosTiles.Controls.Add(Sky)
        VideosTiles.Controls.Add(Disney)
        VideosTiles.Margin = New Padding(0)
        VideosTiles.WrapContents = False
        VideosTiles.Name = "VideosTiles"
        VideosTiles.TabIndex = 22
        ' 
        ' VideosGroup
        ' 
        VideosGroup.AutoSize = True
        VideosGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink
        VideosGroup.ColumnCount = 1
        VideosGroup.ColumnStyles.Add(New ColumnStyle())
        VideosGroup.Controls.Add(Videos, 0, 0)
        VideosGroup.Controls.Add(VideosTiles, 0, 1)
        VideosGroup.RowCount = 2
        VideosGroup.RowStyles.Add(New RowStyle())
        VideosGroup.RowStyles.Add(New RowStyle())
        VideosGroup.Margin = New Padding(0, 0, 24, 14)
        VideosGroup.Name = "VideosGroup"
        VideosGroup.TabIndex = 23
        ' 
        ' Cloud
        ' 
        Cloud.Text = "Cloud"
        Cloud.Font = Theme.StrongFont(10.5F)
        Cloud.Margin = New Padding(23, 0, 0, 4)
        Cloud.Name = "Cloud"
        Cloud.TabIndex = 24
        ' 
        ' iCloud
        ' 
        iCloud.BrandColor = Color.FromArgb(54, 147, 243)
        iCloud.Logo = "icloud"
        iCloud.Text = "iCloud"
        iCloud.Name = "iCloud"
        iCloud.TabIndex = 25
        ' 
        ' OneDrive
        ' 
        OneDrive.BrandColor = Color.FromArgb(3, 100, 184)
        OneDrive.Glyph = ChrW(&HE8B7)
        OneDrive.Text = "OneDrive"
        OneDrive.Name = "OneDrive"
        OneDrive.TabIndex = 26
        ' 
        ' Dropbox
        ' 
        Dropbox.BrandColor = Color.FromArgb(0, 97, 255)
        Dropbox.Logo = "dropbox"
        Dropbox.Text = "Dropbox"
        Dropbox.Name = "Dropbox"
        Dropbox.TabIndex = 27
        ' 
        ' GoogleDrive
        ' 
        GoogleDrive.BrandColor = Color.FromArgb(24, 128, 56)
        GoogleDrive.Logo = "googledrive"
        GoogleDrive.Text = "Google Drive"
        GoogleDrive.Name = "GoogleDrive"
        GoogleDrive.TabIndex = 28
        ' 
        ' CloudTiles
        ' 
        CloudTiles.AutoSize = True
        CloudTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink
        CloudTiles.Controls.Add(iCloud)
        CloudTiles.Controls.Add(OneDrive)
        CloudTiles.Controls.Add(Dropbox)
        CloudTiles.Controls.Add(GoogleDrive)
        CloudTiles.Margin = New Padding(0)
        CloudTiles.WrapContents = False
        CloudTiles.Name = "CloudTiles"
        CloudTiles.TabIndex = 29
        ' 
        ' CloudGroup
        ' 
        CloudGroup.AutoSize = True
        CloudGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink
        CloudGroup.ColumnCount = 1
        CloudGroup.ColumnStyles.Add(New ColumnStyle())
        CloudGroup.Controls.Add(Cloud, 0, 0)
        CloudGroup.Controls.Add(CloudTiles, 0, 1)
        CloudGroup.RowCount = 2
        CloudGroup.RowStyles.Add(New RowStyle())
        CloudGroup.RowStyles.Add(New RowStyle())
        CloudGroup.Margin = New Padding(0, 0, 24, 14)
        CloudGroup.Name = "CloudGroup"
        CloudGroup.TabIndex = 30
        ' 
        ' Chats
        ' 
        Chats.Text = "Chats"
        Chats.Font = Theme.StrongFont(10.5F)
        Chats.Margin = New Padding(23, 0, 0, 4)
        Chats.Name = "Chats"
        Chats.TabIndex = 31
        ' 
        ' Discord
        ' 
        Discord.BrandColor = Color.FromArgb(88, 101, 242)
        Discord.Logo = "discord"
        Discord.Text = "Discord"
        Discord.Name = "Discord"
        Discord.TabIndex = 32
        ' 
        ' Teams
        ' 
        Teams.BrandColor = Color.FromArgb(98, 100, 167)
        Teams.Glyph = ChrW(&HE716)
        Teams.Text = "Teams"
        Teams.Name = "Teams"
        Teams.TabIndex = 33
        ' 
        ' Snapchat
        ' 
        Snapchat.BrandColor = Color.FromArgb(255, 252, 0)
        Snapchat.Logo = "snapchat"
        Snapchat.Text = "Snapchat"
        Snapchat.Name = "Snapchat"
        Snapchat.TabIndex = 34
        ' 
        ' WhatsApp
        ' 
        WhatsApp.BrandColor = Color.FromArgb(37, 211, 102)
        WhatsApp.Logo = "whatsapp"
        WhatsApp.Text = "WhatsApp"
        WhatsApp.Name = "WhatsApp"
        WhatsApp.TabIndex = 35
        ' 
        ' ChatsTiles
        ' 
        ChatsTiles.AutoSize = True
        ChatsTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink
        ChatsTiles.Controls.Add(Discord)
        ChatsTiles.Controls.Add(Teams)
        ChatsTiles.Controls.Add(Snapchat)
        ChatsTiles.Controls.Add(WhatsApp)
        ChatsTiles.Margin = New Padding(0)
        ChatsTiles.WrapContents = False
        ChatsTiles.Name = "ChatsTiles"
        ChatsTiles.TabIndex = 36
        ' 
        ' ChatsGroup
        ' 
        ChatsGroup.AutoSize = True
        ChatsGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink
        ChatsGroup.ColumnCount = 1
        ChatsGroup.ColumnStyles.Add(New ColumnStyle())
        ChatsGroup.Controls.Add(Chats, 0, 0)
        ChatsGroup.Controls.Add(ChatsTiles, 0, 1)
        ChatsGroup.RowCount = 2
        ChatsGroup.RowStyles.Add(New RowStyle())
        ChatsGroup.RowStyles.Add(New RowStyle())
        ChatsGroup.Margin = New Padding(0, 0, 24, 14)
        ChatsGroup.Name = "ChatsGroup"
        ChatsGroup.TabIndex = 37
        ' 
        ' Fitness
        ' 
        Fitness.Text = "Fitness"
        Fitness.Font = Theme.StrongFont(10.5F)
        Fitness.Margin = New Padding(23, 0, 0, 4)
        Fitness.Name = "Fitness"
        Fitness.TabIndex = 38
        ' 
        ' GarminConnect
        ' 
        GarminConnect.BrandColor = Color.FromArgb(0, 124, 195)
        GarminConnect.Logo = "garmin"
        GarminConnect.Text = "Garmin Connect"
        GarminConnect.Name = "GarminConnect"
        GarminConnect.TabIndex = 39
        ' 
        ' PolarFlow
        ' 
        PolarFlow.BrandColor = Color.FromArgb(209, 0, 39)
        PolarFlow.Glyph = ChrW(&HE95E)
        PolarFlow.Text = "Polar Flow"
        PolarFlow.Name = "PolarFlow"
        PolarFlow.TabIndex = 40
        ' 
        ' Strava
        ' 
        Strava.BrandColor = Color.FromArgb(252, 76, 2)
        Strava.Logo = "strava"
        Strava.Text = "Strava"
        Strava.Name = "Strava"
        Strava.TabIndex = 41
        ' 
        ' FitnessTiles
        ' 
        FitnessTiles.AutoSize = True
        FitnessTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink
        FitnessTiles.Controls.Add(GarminConnect)
        FitnessTiles.Controls.Add(PolarFlow)
        FitnessTiles.Controls.Add(Strava)
        FitnessTiles.Margin = New Padding(0)
        FitnessTiles.WrapContents = False
        FitnessTiles.Name = "FitnessTiles"
        FitnessTiles.TabIndex = 42
        ' 
        ' FitnessGroup
        ' 
        FitnessGroup.AutoSize = True
        FitnessGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink
        FitnessGroup.ColumnCount = 1
        FitnessGroup.ColumnStyles.Add(New ColumnStyle())
        FitnessGroup.Controls.Add(Fitness, 0, 0)
        FitnessGroup.Controls.Add(FitnessTiles, 0, 1)
        FitnessGroup.RowCount = 2
        FitnessGroup.RowStyles.Add(New RowStyle())
        FitnessGroup.RowStyles.Add(New RowStyle())
        FitnessGroup.Margin = New Padding(0, 0, 24, 14)
        FitnessGroup.Name = "FitnessGroup"
        FitnessGroup.TabIndex = 43
        ' 
        ' Devices
        ' 
        Devices.Text = "Devices"
        Devices.Font = Theme.StrongFont(10.5F)
        Devices.Margin = New Padding(23, 0, 0, 4)
        Devices.Name = "Devices"
        Devices.TabIndex = 44
        ' 
        ' Router
        ' 
        Router.BrandColor = Color.FromArgb(15, 76, 104)
        Router.Glyph = ChrW(&HE968)
        Router.Text = "Router"
        Router.Name = "Router"
        Router.TabIndex = 45
        ' 
        ' NAS
        ' 
        NAS.BrandColor = Color.FromArgb(15, 76, 104)
        NAS.Glyph = ChrW(&HEDA2)
        NAS.Text = "NAS"
        NAS.Name = "NAS"
        NAS.TabIndex = 46
        ' 
        ' DevicesTiles
        ' 
        DevicesTiles.AutoSize = True
        DevicesTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink
        DevicesTiles.Controls.Add(Router)
        DevicesTiles.Controls.Add(NAS)
        DevicesTiles.Margin = New Padding(0)
        DevicesTiles.WrapContents = False
        DevicesTiles.Name = "DevicesTiles"
        DevicesTiles.TabIndex = 47
        ' 
        ' DevicesGroup
        ' 
        DevicesGroup.AutoSize = True
        DevicesGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink
        DevicesGroup.ColumnCount = 1
        DevicesGroup.ColumnStyles.Add(New ColumnStyle())
        DevicesGroup.Controls.Add(Devices, 0, 0)
        DevicesGroup.Controls.Add(DevicesTiles, 0, 1)
        DevicesGroup.RowCount = 2
        DevicesGroup.RowStyles.Add(New RowStyle())
        DevicesGroup.RowStyles.Add(New RowStyle())
        DevicesGroup.Margin = New Padding(0, 0, 24, 14)
        DevicesGroup.Name = "DevicesGroup"
        DevicesGroup.TabIndex = 48
        ' 
        ' Important
        ' 
        Important.Anchor = AnchorStyles.Left Or AnchorStyles.Bottom
        Important.Margin = New Padding(23, 0, 0, 22)
        Important.MaximumSize = New Size(420, 0)
        Important.Text = "Shortcuts.Important"
        Important.Name = "Important"
        Important.TabIndex = 49
        ' 
        ' ServicesPanel
        ' 
        ServicesPanel.AutoSize = True
        ServicesPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink
        ServicesPanel.ColumnCount = 2
        ServicesPanel.ColumnStyles.Add(New ColumnStyle())
        ServicesPanel.ColumnStyles.Add(New ColumnStyle())
        ServicesPanel.Controls.Add(AIGroup, 0, 0)
        ServicesPanel.Controls.Add(VideosGroup, 0, 1)
        ServicesPanel.Controls.Add(ChatsGroup, 0, 2)
        ServicesPanel.Controls.Add(DevicesGroup, 0, 3)
        ServicesPanel.Controls.Add(MusicGroup, 1, 0)
        ServicesPanel.Controls.Add(CloudGroup, 1, 1)
        ServicesPanel.Controls.Add(FitnessGroup, 1, 2)
        ServicesPanel.Controls.Add(Important, 1, 3)
        ServicesPanel.RowCount = 4
        ServicesPanel.RowStyles.Add(New RowStyle())
        ServicesPanel.RowStyles.Add(New RowStyle())
        ServicesPanel.RowStyles.Add(New RowStyle())
        ServicesPanel.RowStyles.Add(New RowStyle())
        ServicesPanel.Margin = New Padding(0)
        ServicesPanel.Name = "ServicesPanel"
        ServicesPanel.TabIndex = 50
        ' 
        ' BackToServices
        ' 
        BackToServices.Glyph = ChrW(&HE72B)
        BackToServices.Margin = New Padding(15, 0, 6, 12)
        BackToServices.Name = "BackToServices"
        BackToServices.TabIndex = 51
        ' 
        ' RouterQuestion
        ' 
        RouterQuestion.Anchor = AnchorStyles.Left
        RouterQuestion.Font = Theme.StrongFont(12)
        RouterQuestion.Margin = New Padding(0, 0, 0, 12)
        RouterQuestion.Text = "Which router do you use?"
        RouterQuestion.Name = "RouterQuestion"
        RouterQuestion.TabIndex = 52
        ' 
        ' RouterHeader
        ' 
        RouterHeader.AutoSize = True
        RouterHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink
        RouterHeader.Controls.Add(BackToServices)
        RouterHeader.Controls.Add(RouterQuestion)
        RouterHeader.Margin = New Padding(0)
        RouterHeader.WrapContents = False
        RouterHeader.Name = "RouterHeader"
        RouterHeader.TabIndex = 53
        ' 
        ' ASUS
        ' 
        ASUS.BrandColor = Color.FromArgb(0, 83, 155)
        ASUS.Logo = "asus"
        ASUS.Text = "ASUS"
        ASUS.Name = "ASUS"
        ASUS.TabIndex = 54
        ' 
        ' FRITZBox
        ' 
        FRITZBox.BrandColor = Color.FromArgb(226, 0, 26)
        FRITZBox.Logo = "fritz"
        FRITZBox.Text = "FRITZ!Box"
        FRITZBox.Name = "FRITZBox"
        FRITZBox.TabIndex = 55
        ' 
        ' Synology
        ' 
        Synology.BrandColor = Color.FromArgb(60, 70, 80)
        Synology.Logo = "synology"
        Synology.Text = "Synology"
        Synology.Name = "Synology"
        Synology.TabIndex = 56
        ' 
        ' tplink
        ' 
        tplink.BrandColor = Color.FromArgb(74, 203, 214)
        tplink.Logo = "tplink"
        tplink.Text = "tp-link"
        tplink.Name = "tplink"
        tplink.TabIndex = 57
        ' 
        ' Cisco
        ' 
        Cisco.BrandColor = Color.FromArgb(27, 160, 215)
        Cisco.Logo = "cisco"
        Cisco.Text = "Cisco"
        Cisco.Name = "Cisco"
        Cisco.TabIndex = 58
        ' 
        ' DLink
        ' 
        DLink.BrandColor = Color.FromArgb(10, 122, 143)
        DLink.Glyph = ChrW(&HE968)
        DLink.Text = "D-Link"
        DLink.Name = "DLink"
        DLink.TabIndex = 59
        ' 
        ' TelekomSpeedport
        ' 
        TelekomSpeedport.BrandColor = Color.FromArgb(226, 0, 116)
        TelekomSpeedport.Logo = "deutschetelekom"
        TelekomSpeedport.Text = "Telekom Speedport"
        TelekomSpeedport.Name = "TelekomSpeedport"
        TelekomSpeedport.TabIndex = 60
        ' 
        ' Vodafone
        ' 
        Vodafone.BrandColor = Color.FromArgb(230, 0, 0)
        Vodafone.Logo = "vodafone"
        Vodafone.Text = "Vodafone"
        Vodafone.Name = "Vodafone"
        Vodafone.TabIndex = 61
        ' 
        ' RouterTiles
        ' 
        RouterTiles.AutoSize = True
        RouterTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink
        RouterTiles.ColumnCount = 4
        RouterTiles.ColumnStyles.Add(New ColumnStyle())
        RouterTiles.ColumnStyles.Add(New ColumnStyle())
        RouterTiles.ColumnStyles.Add(New ColumnStyle())
        RouterTiles.ColumnStyles.Add(New ColumnStyle())
        RouterTiles.Controls.Add(ASUS, 0, 0)
        RouterTiles.Controls.Add(FRITZBox, 1, 0)
        RouterTiles.Controls.Add(Synology, 2, 0)
        RouterTiles.Controls.Add(tplink, 3, 0)
        RouterTiles.Controls.Add(Cisco, 0, 1)
        RouterTiles.Controls.Add(DLink, 1, 1)
        RouterTiles.Controls.Add(TelekomSpeedport, 2, 1)
        RouterTiles.Controls.Add(Vodafone, 3, 1)
        RouterTiles.RowCount = 2
        RouterTiles.RowStyles.Add(New RowStyle())
        RouterTiles.RowStyles.Add(New RowStyle())
        RouterTiles.Margin = New Padding(0)
        RouterTiles.Name = "RouterTiles"
        RouterTiles.TabIndex = 62
        ' 
        ' ManualConnection
        ' 
        ManualConnection.Margin = New Padding(23, 18, 0, 8)
        ManualConnection.Text = "Enter IP address instead"
        ManualConnection.Name = "ManualConnection"
        ManualConnection.TabIndex = 63
        ' 
        ' RouterPanel
        ' 
        RouterPanel.AutoSize = True
        RouterPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink
        RouterPanel.ColumnCount = 1
        RouterPanel.ColumnStyles.Add(New ColumnStyle())
        RouterPanel.Controls.Add(RouterHeader, 0, 0)
        RouterPanel.Controls.Add(RouterTiles, 0, 1)
        RouterPanel.Controls.Add(ManualConnection, 0, 2)
        RouterPanel.RowCount = 3
        RouterPanel.RowStyles.Add(New RowStyle())
        RouterPanel.RowStyles.Add(New RowStyle())
        RouterPanel.RowStyles.Add(New RowStyle())
        RouterPanel.Margin = New Padding(0)
        RouterPanel.Visible = False
        RouterPanel.Name = "RouterPanel"
        RouterPanel.TabIndex = 64
        ' 
        ' Root
        ' 
        Root.AutoSize = True
        Root.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Root.ColumnCount = 1
        Root.ColumnStyles.Add(New ColumnStyle())
        Root.Controls.Add(ServicesPanel, 0, 0)
        Root.Controls.Add(RouterPanel, 0, 1)
        Root.RowCount = 2
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.Location = New Point(0, 64)
        Root.Padding = New Padding(5, 4, 10, 14)
        Root.Name = "Root"
        Root.TabIndex = 65
        ' 
        ' Launcher
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        ShowTitle = True
        Name = "Launcher"
        Text = "Shortcuts"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        RouterPanel.ResumeLayout(False)
        RouterPanel.PerformLayout()
        RouterTiles.ResumeLayout(False)
        RouterTiles.PerformLayout()
        RouterHeader.ResumeLayout(False)
        RouterHeader.PerformLayout()
        ServicesPanel.ResumeLayout(False)
        ServicesPanel.PerformLayout()
        DevicesGroup.ResumeLayout(False)
        DevicesGroup.PerformLayout()
        DevicesTiles.ResumeLayout(False)
        DevicesTiles.PerformLayout()
        FitnessGroup.ResumeLayout(False)
        FitnessGroup.PerformLayout()
        FitnessTiles.ResumeLayout(False)
        FitnessTiles.PerformLayout()
        ChatsGroup.ResumeLayout(False)
        ChatsGroup.PerformLayout()
        ChatsTiles.ResumeLayout(False)
        ChatsTiles.PerformLayout()
        CloudGroup.ResumeLayout(False)
        CloudGroup.PerformLayout()
        CloudTiles.ResumeLayout(False)
        CloudTiles.PerformLayout()
        VideosGroup.ResumeLayout(False)
        VideosGroup.PerformLayout()
        VideosTiles.ResumeLayout(False)
        VideosTiles.PerformLayout()
        MusicGroup.ResumeLayout(False)
        MusicGroup.PerformLayout()
        MusicTiles.ResumeLayout(False)
        MusicTiles.PerformLayout()
        AIGroup.ResumeLayout(False)
        AIGroup.PerformLayout()
        AITiles.ResumeLayout(False)
        AITiles.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents AI As BodyLabel
    Friend WithEvents ChatGPT As AppTile
    Friend WithEvents Copilot As AppTile
    Friend WithEvents DALLE As AppTile
    Friend WithEvents ImageCreator As AppTile
    Friend WithEvents Soundraw As AppTile
    Friend WithEvents AITiles As FlowLayoutPanel
    Friend WithEvents AIGroup As TableLayoutPanel
    Friend WithEvents Music As BodyLabel
    Friend WithEvents Spotify As AppTile
    Friend WithEvents AppleMusic As AppTile
    Friend WithEvents AmazonMusic As AppTile
    Friend WithEvents SoundCloud As AppTile
    Friend WithEvents YTMusic As AppTile
    Friend WithEvents MusicTiles As FlowLayoutPanel
    Friend WithEvents MusicGroup As TableLayoutPanel
    Friend WithEvents Videos As BodyLabel
    Friend WithEvents YouTube As AppTile
    Friend WithEvents Netflix As AppTile
    Friend WithEvents AmazonPrimeVideo As AppTile
    Friend WithEvents Sky As AppTile
    Friend WithEvents Disney As AppTile
    Friend WithEvents VideosTiles As FlowLayoutPanel
    Friend WithEvents VideosGroup As TableLayoutPanel
    Friend WithEvents Cloud As BodyLabel
    Friend WithEvents iCloud As AppTile
    Friend WithEvents OneDrive As AppTile
    Friend WithEvents Dropbox As AppTile
    Friend WithEvents GoogleDrive As AppTile
    Friend WithEvents CloudTiles As FlowLayoutPanel
    Friend WithEvents CloudGroup As TableLayoutPanel
    Friend WithEvents Chats As BodyLabel
    Friend WithEvents Discord As AppTile
    Friend WithEvents Teams As AppTile
    Friend WithEvents Snapchat As AppTile
    Friend WithEvents WhatsApp As AppTile
    Friend WithEvents ChatsTiles As FlowLayoutPanel
    Friend WithEvents ChatsGroup As TableLayoutPanel
    Friend WithEvents Fitness As BodyLabel
    Friend WithEvents GarminConnect As AppTile
    Friend WithEvents PolarFlow As AppTile
    Friend WithEvents Strava As AppTile
    Friend WithEvents FitnessTiles As FlowLayoutPanel
    Friend WithEvents FitnessGroup As TableLayoutPanel
    Friend WithEvents Devices As BodyLabel
    Friend WithEvents Router As AppTile
    Friend WithEvents NAS As AppTile
    Friend WithEvents DevicesTiles As FlowLayoutPanel
    Friend WithEvents DevicesGroup As TableLayoutPanel
    Friend WithEvents Important As NoteLabel
    Friend WithEvents ServicesPanel As TableLayoutPanel
    Friend WithEvents BackToServices As IconButton
    Friend WithEvents RouterQuestion As HeadingLabel
    Friend WithEvents RouterHeader As FlowLayoutPanel
    Friend WithEvents ASUS As AppTile
    Friend WithEvents FRITZBox As AppTile
    Friend WithEvents Synology As AppTile
    Friend WithEvents tplink As AppTile
    Friend WithEvents Cisco As AppTile
    Friend WithEvents DLink As AppTile
    Friend WithEvents TelekomSpeedport As AppTile
    Friend WithEvents Vodafone As AppTile
    Friend WithEvents RouterTiles As TableLayoutPanel
    Friend WithEvents ManualConnection As ActionButton
    Friend WithEvents RouterPanel As TableLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
End Class
