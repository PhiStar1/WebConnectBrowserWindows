<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Settings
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
        ThemeChoice = New BodyLabel()
        ThemeAuto = New ThemeTile()
        ThemeLight = New ThemeTile()
        ThemeDark = New ThemeTile()
        ThemeTiles = New FlowLayoutPanel()
        ThemeCard = New Card()
        Language = New BodyLabel()
        German = New TileButton()
        English = New TileButton()
        Español = New TileButton()
        Français = New TileButton()
        Italiano = New TileButton()
        Türkçe = New TileButton()
        LanguageTiles = New TableLayoutPanel()
        LanguageCard = New Card()
        DefaultSearchEngine = New BodyLabel()
        GoogleDefault = New ChoiceRadio()
        BingDefault = New ChoiceRadio()
        SearchEngines = New SegmentBar()
        SearchCard = New Card()
        DisplayLayout = New TableLayoutPanel()
        DisplaySettings = New TabPage()
        DefaultChatBot = New BodyLabel()
        MicrosoftCopilotRadioButton = New ChoiceRadio()
        GoogleGeminiRadioButton = New ChoiceRadio()
        ChatGPTRadioButton = New ChoiceRadio()
        ChatBots = New SegmentBar()
        ChatBotCard = New Card()
        MagicAILayout = New TableLayoutPanel()
        MagicAILinkButton = New TabPage()
        VersionInfo = New BodyLabel()
        Version = New BodyLabel()
        VersionLayout = New TableLayoutPanel()
        SearchForSoftwareUpdate = New ActionButton()
        VersionCard = New Card()
        SearchForUpdatesOnApplicationBoot = New ToggleSwitch()
        AutoUpdateEdgeEngineInfo = New NoteLabel()
        AutoUpdateCard = New Card()
        Changelog = New InfoText()
        ChangelogCard = New Card()
        Label3 = New BodyLabel()
        UpdateLayout = New TableLayoutPanel()
        SoftwareUpdate = New TabPage()
        CheckBox1 = New ToggleSwitch()
        CheckBox2 = New ToggleSwitch()
        DeveloperCard = New Card()
        DeveloperLayout = New TableLayoutPanel()
        TabPage1 = New TabPage()
        SettingsTabPage = New SideTabs()
        Terminate = New CloseButton()
        ThemeTiles.SuspendLayout()
        ThemeCard.SuspendLayout()
        LanguageTiles.SuspendLayout()
        LanguageCard.SuspendLayout()
        SearchEngines.SuspendLayout()
        SearchCard.SuspendLayout()
        DisplayLayout.SuspendLayout()
        DisplaySettings.SuspendLayout()
        ChatBots.SuspendLayout()
        ChatBotCard.SuspendLayout()
        MagicAILayout.SuspendLayout()
        MagicAILinkButton.SuspendLayout()
        VersionLayout.SuspendLayout()
        VersionCard.SuspendLayout()
        AutoUpdateCard.SuspendLayout()
        ChangelogCard.SuspendLayout()
        UpdateLayout.SuspendLayout()
        SoftwareUpdate.SuspendLayout()
        DeveloperCard.SuspendLayout()
        DeveloperLayout.SuspendLayout()
        TabPage1.SuspendLayout()
        SettingsTabPage.SuspendLayout()
        SuspendLayout()
        ' 
        ' ThemeChoice
        ' 
        ThemeChoice.Text = "Theme"
        ThemeChoice.Anchor = AnchorStyles.Left
        ThemeChoice.Margin = New Padding(0, 0, 24, 0)
        ThemeChoice.Name = "ThemeChoice"
        ThemeChoice.TabIndex = 0
        ' 
        ' ThemeAuto
        ' 
        ThemeAuto.Preview = ThemeMode.Auto
        ThemeAuto.Text = "System"
        ThemeAuto.Name = "ThemeAuto"
        ThemeAuto.TabIndex = 1
        ' 
        ' ThemeLight
        ' 
        ThemeLight.Preview = ThemeMode.Light
        ThemeLight.Text = "Light"
        ThemeLight.Name = "ThemeLight"
        ThemeLight.TabIndex = 2
        ' 
        ' ThemeDark
        ' 
        ThemeDark.Preview = ThemeMode.Dark
        ThemeDark.Text = "Dark"
        ThemeDark.Name = "ThemeDark"
        ThemeDark.TabIndex = 3
        ' 
        ' ThemeTiles
        ' 
        ThemeTiles.AutoSize = True
        ThemeTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink
        ThemeTiles.Controls.Add(ThemeAuto)
        ThemeTiles.Controls.Add(ThemeLight)
        ThemeTiles.Controls.Add(ThemeDark)
        ThemeTiles.Margin = New Padding(0)
        ThemeTiles.WrapContents = False
        ThemeTiles.Name = "ThemeTiles"
        ThemeTiles.TabIndex = 4
        ' 
        ' ThemeCard
        ' 
        ThemeCard.AutoSize = True
        ThemeCard.AutoSizeMode = AutoSizeMode.GrowAndShrink
        ThemeCard.ColumnCount = 2
        ThemeCard.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        ThemeCard.ColumnStyles.Add(New ColumnStyle())
        ThemeCard.Controls.Add(ThemeChoice, 0, 0)
        ThemeCard.Controls.Add(ThemeTiles, 1, 0)
        ThemeCard.RowCount = 1
        ThemeCard.RowStyles.Add(New RowStyle())
        ThemeCard.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        ThemeCard.Name = "ThemeCard"
        ThemeCard.TabIndex = 5
        ' 
        ' Language
        ' 
        Language.Text = "Language"
        Language.Anchor = AnchorStyles.Left
        Language.Margin = New Padding(0, 0, 24, 0)
        Language.Name = "Language"
        Language.TabIndex = 6
        ' 
        ' German
        ' 
        German.Margin = New Padding(8, 0, 0, 0)
        German.Size = New Size(128, 36)
        German.Text = "Deutsch"
        German.Name = "German"
        German.TabIndex = 7
        ' 
        ' English
        ' 
        English.Margin = New Padding(8, 0, 0, 0)
        English.Size = New Size(128, 36)
        English.Text = "English"
        English.Name = "English"
        English.TabIndex = 8
        ' 
        ' Español
        ' 
        Español.Margin = New Padding(8, 0, 0, 0)
        Español.Size = New Size(128, 36)
        Español.Text = "Español"
        Español.Name = "Español"
        Español.TabIndex = 9
        ' 
        ' Français
        ' 
        Français.Margin = New Padding(8, 8, 0, 0)
        Français.Size = New Size(128, 36)
        Français.Text = "Français"
        Français.Name = "Français"
        Français.TabIndex = 10
        ' 
        ' Italiano
        ' 
        Italiano.Margin = New Padding(8, 8, 0, 0)
        Italiano.Size = New Size(128, 36)
        Italiano.Text = "Italiano"
        Italiano.Name = "Italiano"
        Italiano.TabIndex = 11
        ' 
        ' Türkçe
        ' 
        Türkçe.Margin = New Padding(8, 8, 0, 0)
        Türkçe.Size = New Size(128, 36)
        Türkçe.Text = "Türkçe"
        Türkçe.Name = "Türkçe"
        Türkçe.TabIndex = 12
        ' 
        ' LanguageTiles
        ' 
        LanguageTiles.AutoSize = True
        LanguageTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink
        LanguageTiles.ColumnCount = 3
        LanguageTiles.ColumnStyles.Add(New ColumnStyle())
        LanguageTiles.ColumnStyles.Add(New ColumnStyle())
        LanguageTiles.ColumnStyles.Add(New ColumnStyle())
        LanguageTiles.Controls.Add(German, 0, 0)
        LanguageTiles.Controls.Add(English, 1, 0)
        LanguageTiles.Controls.Add(Español, 2, 0)
        LanguageTiles.Controls.Add(Français, 0, 1)
        LanguageTiles.Controls.Add(Italiano, 1, 1)
        LanguageTiles.Controls.Add(Türkçe, 2, 1)
        LanguageTiles.RowCount = 2
        LanguageTiles.RowStyles.Add(New RowStyle())
        LanguageTiles.RowStyles.Add(New RowStyle())
        LanguageTiles.Margin = New Padding(0)
        LanguageTiles.Name = "LanguageTiles"
        LanguageTiles.TabIndex = 13
        ' 
        ' LanguageCard
        ' 
        LanguageCard.AutoSize = True
        LanguageCard.AutoSizeMode = AutoSizeMode.GrowAndShrink
        LanguageCard.ColumnCount = 2
        LanguageCard.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        LanguageCard.ColumnStyles.Add(New ColumnStyle())
        LanguageCard.Controls.Add(Language, 0, 0)
        LanguageCard.Controls.Add(LanguageTiles, 1, 0)
        LanguageCard.RowCount = 1
        LanguageCard.RowStyles.Add(New RowStyle())
        LanguageCard.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        LanguageCard.Name = "LanguageCard"
        LanguageCard.TabIndex = 14
        ' 
        ' DefaultSearchEngine
        ' 
        DefaultSearchEngine.Text = "Default Search Engine"
        DefaultSearchEngine.Anchor = AnchorStyles.Left
        DefaultSearchEngine.Margin = New Padding(0, 0, 24, 0)
        DefaultSearchEngine.Name = "DefaultSearchEngine"
        DefaultSearchEngine.TabIndex = 15
        ' 
        ' GoogleDefault
        ' 
        GoogleDefault.Text = "Google"
        GoogleDefault.Name = "GoogleDefault"
        GoogleDefault.TabIndex = 16
        ' 
        ' BingDefault
        ' 
        BingDefault.Text = "Bing"
        BingDefault.Name = "BingDefault"
        BingDefault.TabIndex = 17
        ' 
        ' SearchEngines
        ' 
        SearchEngines.AutoSize = True
        SearchEngines.AutoSizeMode = AutoSizeMode.GrowAndShrink
        SearchEngines.Controls.Add(GoogleDefault)
        SearchEngines.Controls.Add(BingDefault)
        SearchEngines.Name = "SearchEngines"
        SearchEngines.TabIndex = 18
        ' 
        ' SearchCard
        ' 
        SearchCard.AutoSize = True
        SearchCard.AutoSizeMode = AutoSizeMode.GrowAndShrink
        SearchCard.ColumnCount = 2
        SearchCard.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        SearchCard.ColumnStyles.Add(New ColumnStyle())
        SearchCard.Controls.Add(DefaultSearchEngine, 0, 0)
        SearchCard.Controls.Add(SearchEngines, 1, 0)
        SearchCard.RowCount = 1
        SearchCard.RowStyles.Add(New RowStyle())
        SearchCard.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        SearchCard.Name = "SearchCard"
        SearchCard.TabIndex = 19
        ' 
        ' DisplayLayout
        ' 
        DisplayLayout.AutoSize = True
        DisplayLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink
        DisplayLayout.ColumnCount = 1
        DisplayLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        DisplayLayout.Controls.Add(ThemeCard, 0, 0)
        DisplayLayout.Controls.Add(LanguageCard, 0, 1)
        DisplayLayout.Controls.Add(SearchCard, 0, 2)
        DisplayLayout.RowCount = 3
        DisplayLayout.RowStyles.Add(New RowStyle())
        DisplayLayout.RowStyles.Add(New RowStyle())
        DisplayLayout.RowStyles.Add(New RowStyle())
        DisplayLayout.Dock = DockStyle.Top
        DisplayLayout.Padding = New Padding(28, 0, 28, 0)
        DisplayLayout.Name = "DisplayLayout"
        DisplayLayout.TabIndex = 20
        ' 
        ' DisplaySettings
        ' 
        DisplaySettings.Controls.Add(DisplayLayout)
        DisplaySettings.Tag = ChrW(&HE790).ToString()
        DisplaySettings.Text = "Display Settings"
        DisplaySettings.Name = "DisplaySettings"
        DisplaySettings.TabIndex = 21
        ' 
        ' DefaultChatBot
        ' 
        DefaultChatBot.Text = "Default AI chatbot"
        DefaultChatBot.Anchor = AnchorStyles.Left
        DefaultChatBot.Margin = New Padding(0, 0, 24, 0)
        DefaultChatBot.Name = "DefaultChatBot"
        DefaultChatBot.TabIndex = 22
        ' 
        ' MicrosoftCopilotRadioButton
        ' 
        MicrosoftCopilotRadioButton.Text = "Microsoft Copilot"
        MicrosoftCopilotRadioButton.Name = "MicrosoftCopilotRadioButton"
        MicrosoftCopilotRadioButton.TabIndex = 23
        ' 
        ' GoogleGeminiRadioButton
        ' 
        GoogleGeminiRadioButton.Text = "Google Gemini"
        GoogleGeminiRadioButton.Name = "GoogleGeminiRadioButton"
        GoogleGeminiRadioButton.TabIndex = 24
        ' 
        ' ChatGPTRadioButton
        ' 
        ChatGPTRadioButton.Text = "ChatGPT"
        ChatGPTRadioButton.Name = "ChatGPTRadioButton"
        ChatGPTRadioButton.TabIndex = 25
        ' 
        ' ChatBots
        ' 
        ChatBots.AutoSize = True
        ChatBots.AutoSizeMode = AutoSizeMode.GrowAndShrink
        ChatBots.Controls.Add(MicrosoftCopilotRadioButton)
        ChatBots.Controls.Add(GoogleGeminiRadioButton)
        ChatBots.Controls.Add(ChatGPTRadioButton)
        ChatBots.Name = "ChatBots"
        ChatBots.TabIndex = 26
        ' 
        ' ChatBotCard
        ' 
        ChatBotCard.AutoSize = True
        ChatBotCard.AutoSizeMode = AutoSizeMode.GrowAndShrink
        ChatBotCard.ColumnCount = 2
        ChatBotCard.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        ChatBotCard.ColumnStyles.Add(New ColumnStyle())
        ChatBotCard.Controls.Add(DefaultChatBot, 0, 0)
        ChatBotCard.Controls.Add(ChatBots, 1, 0)
        ChatBotCard.RowCount = 1
        ChatBotCard.RowStyles.Add(New RowStyle())
        ChatBotCard.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        ChatBotCard.Name = "ChatBotCard"
        ChatBotCard.TabIndex = 27
        ' 
        ' MagicAILayout
        ' 
        MagicAILayout.AutoSize = True
        MagicAILayout.AutoSizeMode = AutoSizeMode.GrowAndShrink
        MagicAILayout.ColumnCount = 1
        MagicAILayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        MagicAILayout.Controls.Add(ChatBotCard, 0, 0)
        MagicAILayout.RowCount = 1
        MagicAILayout.RowStyles.Add(New RowStyle())
        MagicAILayout.Dock = DockStyle.Top
        MagicAILayout.Padding = New Padding(28, 0, 28, 0)
        MagicAILayout.Name = "MagicAILayout"
        MagicAILayout.TabIndex = 28
        ' 
        ' MagicAILinkButton
        ' 
        MagicAILinkButton.Controls.Add(MagicAILayout)
        MagicAILinkButton.Tag = "*"
        MagicAILinkButton.Text = "Magic AI Link"
        MagicAILinkButton.Name = "MagicAILinkButton"
        MagicAILinkButton.TabIndex = 29
        ' 
        ' VersionInfo
        ' 
        VersionInfo.Text = "VersionInfo"
        VersionInfo.ForeColor = Theme.Muted
        VersionInfo.Margin = New Padding(0, 0, 0, 1)
        VersionInfo.Name = "VersionInfo"
        VersionInfo.TabIndex = 30
        ' 
        ' Version
        ' 
        Version.Text = "xxxx.xx.xx"
        Version.Font = Theme.HeadingFont(16)
        Version.Margin = New Padding(0)
        Version.Name = "Version"
        Version.TabIndex = 31
        ' 
        ' VersionLayout
        ' 
        VersionLayout.AutoSize = True
        VersionLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink
        VersionLayout.ColumnCount = 1
        VersionLayout.ColumnStyles.Add(New ColumnStyle())
        VersionLayout.Controls.Add(VersionInfo, 0, 0)
        VersionLayout.Controls.Add(Version, 0, 1)
        VersionLayout.RowCount = 2
        VersionLayout.RowStyles.Add(New RowStyle())
        VersionLayout.RowStyles.Add(New RowStyle())
        VersionLayout.Anchor = AnchorStyles.Left
        VersionLayout.Margin = New Padding(0)
        VersionLayout.Name = "VersionLayout"
        VersionLayout.TabIndex = 32
        ' 
        ' SearchForSoftwareUpdate
        ' 
        SearchForSoftwareUpdate.Anchor = AnchorStyles.Right
        SearchForSoftwareUpdate.Primary = True
        SearchForSoftwareUpdate.Text = "SearchForSoftwareUpdate"
        SearchForSoftwareUpdate.Name = "SearchForSoftwareUpdate"
        SearchForSoftwareUpdate.TabIndex = 33
        ' 
        ' VersionCard
        ' 
        VersionCard.AutoSize = True
        VersionCard.AutoSizeMode = AutoSizeMode.GrowAndShrink
        VersionCard.ColumnCount = 2
        VersionCard.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        VersionCard.ColumnStyles.Add(New ColumnStyle())
        VersionCard.Controls.Add(VersionLayout, 0, 0)
        VersionCard.Controls.Add(SearchForSoftwareUpdate, 1, 0)
        VersionCard.RowCount = 1
        VersionCard.RowStyles.Add(New RowStyle())
        VersionCard.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        VersionCard.Name = "VersionCard"
        VersionCard.TabIndex = 34
        ' 
        ' SearchForUpdatesOnApplicationBoot
        ' 
        SearchForUpdatesOnApplicationBoot.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        SearchForUpdatesOnApplicationBoot.Text = "SearchForUpdatesOnApplicationBoot"
        SearchForUpdatesOnApplicationBoot.Name = "SearchForUpdatesOnApplicationBoot"
        SearchForUpdatesOnApplicationBoot.TabIndex = 35
        ' 
        ' AutoUpdateEdgeEngineInfo
        ' 
        AutoUpdateEdgeEngineInfo.Margin = New Padding(0, 6, 60, 0)
        AutoUpdateEdgeEngineInfo.MaximumSize = New Size(540, 0)
        AutoUpdateEdgeEngineInfo.Name = "AutoUpdateEdgeEngineInfo"
        AutoUpdateEdgeEngineInfo.TabIndex = 36
        ' 
        ' AutoUpdateCard
        ' 
        AutoUpdateCard.AutoSize = True
        AutoUpdateCard.AutoSizeMode = AutoSizeMode.GrowAndShrink
        AutoUpdateCard.ColumnCount = 1
        AutoUpdateCard.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        AutoUpdateCard.Controls.Add(SearchForUpdatesOnApplicationBoot, 0, 0)
        AutoUpdateCard.Controls.Add(AutoUpdateEdgeEngineInfo, 0, 1)
        AutoUpdateCard.RowCount = 2
        AutoUpdateCard.RowStyles.Add(New RowStyle())
        AutoUpdateCard.RowStyles.Add(New RowStyle())
        AutoUpdateCard.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        AutoUpdateCard.Name = "AutoUpdateCard"
        AutoUpdateCard.TabIndex = 37
        ' 
        ' Changelog
        ' 
        Changelog.Dock = DockStyle.Fill
        Changelog.Text = "Changelog"
        Changelog.Name = "Changelog"
        Changelog.TabIndex = 38
        ' 
        ' ChangelogCard
        ' 
        ChangelogCard.AutoSize = True
        ChangelogCard.AutoSizeMode = AutoSizeMode.GrowAndShrink
        ChangelogCard.ColumnCount = 1
        ChangelogCard.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        ChangelogCard.Controls.Add(Changelog, 0, 0)
        ChangelogCard.RowCount = 1
        ChangelogCard.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        ChangelogCard.Dock = DockStyle.Fill
        ChangelogCard.Margin = New Padding(0)
        ChangelogCard.Padding = New Padding(20, 14, 6, 14)
        ChangelogCard.Name = "ChangelogCard"
        ChangelogCard.TabIndex = 39
        ' 
        ' Label3
        ' 
        Label3.Text = "Enable Developer options"
        Label3.Margin = New Padding(0, 10, 0, 0)
        Label3.Visible = False
        Label3.Name = "Label3"
        Label3.TabIndex = 40
        ' 
        ' UpdateLayout
        ' 
        UpdateLayout.AutoSize = True
        UpdateLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink
        UpdateLayout.ColumnCount = 1
        UpdateLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        UpdateLayout.Controls.Add(VersionCard, 0, 0)
        UpdateLayout.Controls.Add(AutoUpdateCard, 0, 1)
        UpdateLayout.Controls.Add(ChangelogCard, 0, 2)
        UpdateLayout.Controls.Add(Label3, 0, 3)
        UpdateLayout.RowCount = 4
        UpdateLayout.RowStyles.Add(New RowStyle())
        UpdateLayout.RowStyles.Add(New RowStyle())
        UpdateLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        UpdateLayout.RowStyles.Add(New RowStyle())
        UpdateLayout.Dock = DockStyle.Fill
        UpdateLayout.Padding = New Padding(28, 0, 28, 28)
        UpdateLayout.Name = "UpdateLayout"
        UpdateLayout.TabIndex = 41
        ' 
        ' SoftwareUpdate
        ' 
        SoftwareUpdate.Controls.Add(UpdateLayout)
        SoftwareUpdate.Tag = ChrW(&HE895).ToString()
        SoftwareUpdate.Text = "Software update"
        SoftwareUpdate.Name = "SoftwareUpdate"
        SoftwareUpdate.TabIndex = 42
        ' 
        ' CheckBox1
        ' 
        CheckBox1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        CheckBox1.Text = "Enable Live Reload"
        CheckBox1.Name = "CheckBox1"
        CheckBox1.TabIndex = 43
        ' 
        ' CheckBox2
        ' 
        CheckBox2.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        CheckBox2.Margin = New Padding(0, 14, 0, 0)
        CheckBox2.Text = "Start Edge developing tools on every new tab"
        CheckBox2.Name = "CheckBox2"
        CheckBox2.TabIndex = 44
        ' 
        ' DeveloperCard
        ' 
        DeveloperCard.AutoSize = True
        DeveloperCard.AutoSizeMode = AutoSizeMode.GrowAndShrink
        DeveloperCard.ColumnCount = 1
        DeveloperCard.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        DeveloperCard.Controls.Add(CheckBox1, 0, 0)
        DeveloperCard.Controls.Add(CheckBox2, 0, 1)
        DeveloperCard.RowCount = 2
        DeveloperCard.RowStyles.Add(New RowStyle())
        DeveloperCard.RowStyles.Add(New RowStyle())
        DeveloperCard.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        DeveloperCard.Name = "DeveloperCard"
        DeveloperCard.TabIndex = 45
        ' 
        ' DeveloperLayout
        ' 
        DeveloperLayout.AutoSize = True
        DeveloperLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink
        DeveloperLayout.ColumnCount = 1
        DeveloperLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        DeveloperLayout.Controls.Add(DeveloperCard, 0, 0)
        DeveloperLayout.RowCount = 1
        DeveloperLayout.RowStyles.Add(New RowStyle())
        DeveloperLayout.Dock = DockStyle.Top
        DeveloperLayout.Padding = New Padding(28, 0, 28, 0)
        DeveloperLayout.Name = "DeveloperLayout"
        DeveloperLayout.TabIndex = 46
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(DeveloperLayout)
        TabPage1.Tag = ChrW(&HE943).ToString()
        TabPage1.Text = "Developer Options"
        TabPage1.Name = "TabPage1"
        TabPage1.TabIndex = 47
        ' 
        ' SettingsTabPage
        ' 
        SettingsTabPage.Controls.Add(DisplaySettings)
        SettingsTabPage.Controls.Add(MagicAILinkButton)
        SettingsTabPage.Controls.Add(SoftwareUpdate)
        SettingsTabPage.Controls.Add(TabPage1)
        SettingsTabPage.Dock = DockStyle.Fill
        SettingsTabPage.SelectedIndex = 0
        SettingsTabPage.Name = "SettingsTabPage"
        SettingsTabPage.TabIndex = 48
        ' 
        ' Terminate
        ' 
        Terminate.Text = "Close"
        Terminate.Name = "Terminate"
        Terminate.TabIndex = 49
        ' 
        ' Settings
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        CancelButton = Terminate
        ClientSize = New Size(960, 560)
        Controls.Add(Terminate)
        Controls.Add(SettingsTabPage)
        Name = "Settings"
        Text = "WebConnect.Settings"
        SettingsTabPage.ResumeLayout(False)
        SettingsTabPage.PerformLayout()
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        DeveloperLayout.ResumeLayout(False)
        DeveloperLayout.PerformLayout()
        DeveloperCard.ResumeLayout(False)
        DeveloperCard.PerformLayout()
        SoftwareUpdate.ResumeLayout(False)
        SoftwareUpdate.PerformLayout()
        UpdateLayout.ResumeLayout(False)
        UpdateLayout.PerformLayout()
        ChangelogCard.ResumeLayout(False)
        ChangelogCard.PerformLayout()
        AutoUpdateCard.ResumeLayout(False)
        AutoUpdateCard.PerformLayout()
        VersionCard.ResumeLayout(False)
        VersionCard.PerformLayout()
        VersionLayout.ResumeLayout(False)
        VersionLayout.PerformLayout()
        MagicAILinkButton.ResumeLayout(False)
        MagicAILinkButton.PerformLayout()
        MagicAILayout.ResumeLayout(False)
        MagicAILayout.PerformLayout()
        ChatBotCard.ResumeLayout(False)
        ChatBotCard.PerformLayout()
        ChatBots.ResumeLayout(False)
        ChatBots.PerformLayout()
        DisplaySettings.ResumeLayout(False)
        DisplaySettings.PerformLayout()
        DisplayLayout.ResumeLayout(False)
        DisplayLayout.PerformLayout()
        SearchCard.ResumeLayout(False)
        SearchCard.PerformLayout()
        SearchEngines.ResumeLayout(False)
        SearchEngines.PerformLayout()
        LanguageCard.ResumeLayout(False)
        LanguageCard.PerformLayout()
        LanguageTiles.ResumeLayout(False)
        LanguageTiles.PerformLayout()
        ThemeCard.ResumeLayout(False)
        ThemeCard.PerformLayout()
        ThemeTiles.ResumeLayout(False)
        ThemeTiles.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents ThemeChoice As BodyLabel
    Friend WithEvents ThemeAuto As ThemeTile
    Friend WithEvents ThemeLight As ThemeTile
    Friend WithEvents ThemeDark As ThemeTile
    Friend WithEvents ThemeTiles As FlowLayoutPanel
    Friend WithEvents ThemeCard As Card
    Friend WithEvents Language As BodyLabel
    Friend WithEvents German As TileButton
    Friend WithEvents English As TileButton
    Friend WithEvents Español As TileButton
    Friend WithEvents Français As TileButton
    Friend WithEvents Italiano As TileButton
    Friend WithEvents Türkçe As TileButton
    Friend WithEvents LanguageTiles As TableLayoutPanel
    Friend WithEvents LanguageCard As Card
    Friend WithEvents DefaultSearchEngine As BodyLabel
    Friend WithEvents GoogleDefault As ChoiceRadio
    Friend WithEvents BingDefault As ChoiceRadio
    Friend WithEvents SearchEngines As SegmentBar
    Friend WithEvents SearchCard As Card
    Friend WithEvents DisplayLayout As TableLayoutPanel
    Friend WithEvents DisplaySettings As TabPage
    Friend WithEvents DefaultChatBot As BodyLabel
    Friend WithEvents MicrosoftCopilotRadioButton As ChoiceRadio
    Friend WithEvents GoogleGeminiRadioButton As ChoiceRadio
    Friend WithEvents ChatGPTRadioButton As ChoiceRadio
    Friend WithEvents ChatBots As SegmentBar
    Friend WithEvents ChatBotCard As Card
    Friend WithEvents MagicAILayout As TableLayoutPanel
    Friend WithEvents MagicAILinkButton As TabPage
    Friend WithEvents VersionInfo As BodyLabel
    Friend WithEvents Version As BodyLabel
    Friend WithEvents VersionLayout As TableLayoutPanel
    Friend WithEvents SearchForSoftwareUpdate As ActionButton
    Friend WithEvents VersionCard As Card
    Friend WithEvents SearchForUpdatesOnApplicationBoot As ToggleSwitch
    Friend WithEvents AutoUpdateEdgeEngineInfo As NoteLabel
    Friend WithEvents AutoUpdateCard As Card
    Friend WithEvents Changelog As InfoText
    Friend WithEvents ChangelogCard As Card
    Friend WithEvents Label3 As BodyLabel
    Friend WithEvents UpdateLayout As TableLayoutPanel
    Friend WithEvents SoftwareUpdate As TabPage
    Friend WithEvents CheckBox1 As ToggleSwitch
    Friend WithEvents CheckBox2 As ToggleSwitch
    Friend WithEvents DeveloperCard As Card
    Friend WithEvents DeveloperLayout As TableLayoutPanel
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents SettingsTabPage As SideTabs
    Friend WithEvents Terminate As CloseButton
End Class
