<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits BrowserWindow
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
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        MainMenu = New ContextMenuStrip(components)
        ContextMenuStrip1 = New ContextMenuStrip(components)
        NewTabToolStripMenuItem = New ToolStripMenuItem()
        CloseTabToolStripMenuItem = New ToolStripMenuItem()
        MoveTabToToolStripMenuItem = New ToolStripMenuItem()
        LeftToolStripMenuItem = New ToolStripMenuItem()
        RightToolStripMenuItem = New ToolStripMenuItem()
        BackToolStripMenuItem = New ToolStripMenuItem()
        ForwardToolStripMenuItem = New ToolStripMenuItem()
        ReloadToolStripMenuItem = New ToolStripMenuItem()
        HomepageToolStripMenuItem = New ToolStripMenuItem()
        SettingsToolStripMenuItem = New ToolStripMenuItem()
        AppInfoToolStripMenuItem = New ToolStripMenuItem()
        RebootToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        CloseTabContextMenuToolStripMenuItem = New ToolStripMenuItem()
        NewTabContextMenuToolStripMenuItem = New ToolStripMenuItem()
        MoveTabToContextMenuToolStripMenuItem = New ToolStripMenuItem()
        LeftContextMenuToolStripMenuItem = New ToolStripMenuItem()
        RightContextMenuToolStripMenuItem1 = New ToolStripMenuItem()
        ToolStripSeparator1 = New ToolStripSeparator()
        ToolStripSeparator2 = New ToolStripSeparator()
        ToolStripSeparator3 = New ToolStripSeparator()
        TabControl1 = New BrowserTabs()
        ToolBarPanel = New ChromeBar()
        AddressBar1 = New AddressBar()
        TextBox1 = New AddressBox()
        BackButton = New IconButton()
        ForwardButton = New IconButton()
        Refresh = New IconButton()
        Cancel = New IconButton()
        HomeButton = New IconButton()
        ShortcutsButton = New IconButton()
        MagicAILinkButton = New IconButton()
        SearchButton = New IconButton()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        Timeraltd = New Timer(components)
        Cantgoback = New Timer(components)
        QuickInfo = New ToolTip(components)
        TimerFullscreenToggle = New Timer(components)
        CheckForScreenChanges = New Timer(components)
        MainMenu.SuspendLayout()
        ContextMenuStrip1.SuspendLayout()
        ToolBarPanel.SuspendLayout()
        AddressBar1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MainMenu
        ' 
        MainMenu.Items.AddRange(New ToolStripItem() {NewTabToolStripMenuItem, CloseTabToolStripMenuItem, MoveTabToToolStripMenuItem, ToolStripSeparator1, BackToolStripMenuItem, ForwardToolStripMenuItem, ReloadToolStripMenuItem, HomepageToolStripMenuItem, ToolStripSeparator2, SettingsToolStripMenuItem, AppInfoToolStripMenuItem, ToolStripSeparator3, RebootToolStripMenuItem, ExitToolStripMenuItem})
        MainMenu.Name = "MainMenu"
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Items.AddRange(New ToolStripItem() {CloseTabContextMenuToolStripMenuItem, NewTabContextMenuToolStripMenuItem, MoveTabToContextMenuToolStripMenuItem})
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ' 
        ' NewTabToolStripMenuItem
        ' 
        NewTabToolStripMenuItem.Name = "NewTabToolStripMenuItem"
        NewTabToolStripMenuItem.Tag = ChrW(&HE710).ToString()
        NewTabToolStripMenuItem.Text = "New Tab"
        ' 
        ' CloseTabToolStripMenuItem
        ' 
        CloseTabToolStripMenuItem.Name = "CloseTabToolStripMenuItem"
        CloseTabToolStripMenuItem.Tag = ChrW(&HE711).ToString()
        CloseTabToolStripMenuItem.Text = "Close Tab"
        ' 
        ' MoveTabToToolStripMenuItem
        ' 
        MoveTabToToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {LeftToolStripMenuItem, RightToolStripMenuItem})
        MoveTabToToolStripMenuItem.Name = "MoveTabToToolStripMenuItem"
        MoveTabToToolStripMenuItem.Tag = ChrW(&HE8AB).ToString()
        MoveTabToToolStripMenuItem.Text = "Move Tab To..."
        ' 
        ' LeftToolStripMenuItem
        ' 
        LeftToolStripMenuItem.Name = "LeftToolStripMenuItem"
        LeftToolStripMenuItem.Tag = ChrW(&HE72B).ToString()
        LeftToolStripMenuItem.Text = "left"
        ' 
        ' RightToolStripMenuItem
        ' 
        RightToolStripMenuItem.Name = "RightToolStripMenuItem"
        RightToolStripMenuItem.Tag = ChrW(&HE72A).ToString()
        RightToolStripMenuItem.Text = "right"
        ' 
        ' BackToolStripMenuItem
        ' 
        BackToolStripMenuItem.Name = "BackToolStripMenuItem"
        BackToolStripMenuItem.Tag = ChrW(&HE72B).ToString()
        BackToolStripMenuItem.Text = "Backward"
        ' 
        ' ForwardToolStripMenuItem
        ' 
        ForwardToolStripMenuItem.Name = "ForwardToolStripMenuItem"
        ForwardToolStripMenuItem.Tag = ChrW(&HE72A).ToString()
        ForwardToolStripMenuItem.Text = "Forward"
        ' 
        ' ReloadToolStripMenuItem
        ' 
        ReloadToolStripMenuItem.Name = "ReloadToolStripMenuItem"
        ReloadToolStripMenuItem.Tag = ChrW(&HE72C).ToString()
        ReloadToolStripMenuItem.Text = "Reload"
        ' 
        ' HomepageToolStripMenuItem
        ' 
        HomepageToolStripMenuItem.Name = "HomepageToolStripMenuItem"
        HomepageToolStripMenuItem.Tag = ChrW(&HE80F).ToString()
        HomepageToolStripMenuItem.Text = "Start Page"
        ' 
        ' SettingsToolStripMenuItem
        ' 
        SettingsToolStripMenuItem.Name = "SettingsToolStripMenuItem"
        SettingsToolStripMenuItem.Tag = ChrW(&HE713).ToString()
        SettingsToolStripMenuItem.Text = "Settings"
        ' 
        ' AppInfoToolStripMenuItem
        ' 
        AppInfoToolStripMenuItem.Name = "AppInfoToolStripMenuItem"
        AppInfoToolStripMenuItem.Tag = ChrW(&HE946).ToString()
        AppInfoToolStripMenuItem.Text = "About WebConnect"
        ' 
        ' RebootToolStripMenuItem
        ' 
        RebootToolStripMenuItem.Name = "RebootToolStripMenuItem"
        RebootToolStripMenuItem.Tag = ChrW(&HE777).ToString()
        RebootToolStripMenuItem.Text = "Reboot"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Tag = ChrW(&HE7E8).ToString()
        ExitToolStripMenuItem.Text = "Shut down"
        ' 
        ' CloseTabContextMenuToolStripMenuItem
        ' 
        CloseTabContextMenuToolStripMenuItem.Name = "CloseTabContextMenuToolStripMenuItem"
        CloseTabContextMenuToolStripMenuItem.Tag = ChrW(&HE711).ToString()
        CloseTabContextMenuToolStripMenuItem.Text = "Close Tab"
        ' 
        ' NewTabContextMenuToolStripMenuItem
        ' 
        NewTabContextMenuToolStripMenuItem.Name = "NewTabContextMenuToolStripMenuItem"
        NewTabContextMenuToolStripMenuItem.Tag = ChrW(&HE710).ToString()
        NewTabContextMenuToolStripMenuItem.Text = "New Tab"
        ' 
        ' MoveTabToContextMenuToolStripMenuItem
        ' 
        MoveTabToContextMenuToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {LeftContextMenuToolStripMenuItem, RightContextMenuToolStripMenuItem1})
        MoveTabToContextMenuToolStripMenuItem.Name = "MoveTabToContextMenuToolStripMenuItem"
        MoveTabToContextMenuToolStripMenuItem.Tag = ChrW(&HE8AB).ToString()
        MoveTabToContextMenuToolStripMenuItem.Text = "Move Tab To..."
        ' 
        ' LeftContextMenuToolStripMenuItem
        ' 
        LeftContextMenuToolStripMenuItem.Name = "LeftContextMenuToolStripMenuItem"
        LeftContextMenuToolStripMenuItem.Tag = ChrW(&HE72B).ToString()
        LeftContextMenuToolStripMenuItem.Text = "left"
        ' 
        ' RightContextMenuToolStripMenuItem1
        ' 
        RightContextMenuToolStripMenuItem1.Name = "RightContextMenuToolStripMenuItem1"
        RightContextMenuToolStripMenuItem1.Tag = ChrW(&HE72A).ToString()
        RightContextMenuToolStripMenuItem1.Text = "right"
        ' 
        ' ToolStripSeparator1
        ' 
        ToolStripSeparator1.Name = "ToolStripSeparator1"
        ' 
        ' ToolStripSeparator2
        ' 
        ToolStripSeparator2.Name = "ToolStripSeparator2"
        ' 
        ' ToolStripSeparator3
        ' 
        ToolStripSeparator3.Name = "ToolStripSeparator3"
        ' 
        ' TabControl1
        ' 
        TabControl1.AllowDrop = True
        TabControl1.Location = New Point(0, 0)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(1087, 559)
        TabControl1.TabIndex = 9
        ' 
        ' ToolBarPanel
        ' 
        ToolBarPanel.Controls.Add(BackButton)
        ToolBarPanel.Controls.Add(ForwardButton)
        ToolBarPanel.Controls.Add(Refresh)
        ToolBarPanel.Controls.Add(Cancel)
        ToolBarPanel.Controls.Add(HomeButton)
        ToolBarPanel.Controls.Add(AddressBar1)
        ToolBarPanel.Controls.Add(ShortcutsButton)
        ToolBarPanel.Controls.Add(MagicAILinkButton)
        ToolBarPanel.Location = New Point(0, 44)
        ToolBarPanel.Name = "ToolBarPanel"
        ToolBarPanel.Size = New Size(1087, 44)
        ToolBarPanel.TabIndex = 0
        ' 
        ' AddressBar1
        ' 
        AddressBar1.Controls.Add(TextBox1)
        AddressBar1.Controls.Add(SearchButton)
        AddressBar1.Location = New Point(168, 5)
        AddressBar1.Name = "AddressBar1"
        AddressBar1.Size = New Size(780, 34)
        AddressBar1.TabIndex = 5
        ' 
        ' TextBox1
        ' 
        TextBox1.AllowDrop = True
        TextBox1.Name = "TextBox1"
        TextBox1.PlaceholderText = "Enter URL here"
        TextBox1.TabIndex = 0
        ' 
        ' BackButton
        ' 
        BackButton.Glyph = ChrW(&HE72B)
        BackButton.Location = New Point(8, 5)
        BackButton.Name = "BackButton"
        BackButton.TabIndex = 1
        ' 
        ' ForwardButton
        ' 
        ForwardButton.Glyph = ChrW(&HE72A)
        ForwardButton.Location = New Point(46, 5)
        ForwardButton.Name = "ForwardButton"
        ForwardButton.TabIndex = 2
        ' 
        ' Refresh
        ' 
        Refresh.Glyph = ChrW(&HE72C)
        Refresh.Location = New Point(84, 5)
        Refresh.Name = "Refresh"
        Refresh.TabIndex = 3
        ' 
        ' Cancel
        ' 
        Cancel.Glyph = ChrW(&HE711)
        Cancel.Location = New Point(84, 5)
        Cancel.Name = "Cancel"
        Cancel.TabIndex = 4
        Cancel.Visible = False
        ' 
        ' HomeButton
        ' 
        HomeButton.Glyph = ChrW(&HE80F)
        HomeButton.Location = New Point(122, 5)
        HomeButton.Name = "HomeButton"
        HomeButton.TabIndex = 5
        ' 
        ' ShortcutsButton
        ' 
        ShortcutsButton.Glyph = ChrW(&HE8A9)
        ShortcutsButton.Location = New Point(1002, 5)
        ShortcutsButton.Name = "ShortcutsButton"
        ShortcutsButton.TabIndex = 6
        ' 
        ' MagicAILinkButton
        ' 
        MagicAILinkButton.Spark = True
        MagicAILinkButton.Location = New Point(1042, 5)
        MagicAILinkButton.Name = "MagicAILinkButton"
        MagicAILinkButton.TabIndex = 7
        ' 
        ' SearchButton
        ' 
        SearchButton.Glyph = ChrW(&HE721)
        SearchButton.Name = "SearchButton"
        SearchButton.TabIndex = 1
        ' 
        ' Timer
        ' 
        Timeraltd.Interval = 1000
        Cantgoback.Interval = 5000
        TimerFullscreenToggle.Interval = 1000
        ' 
        ' Form1
        ' 
        AllowDrop = True
        resources.ApplyResources(Me, "$this")
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        Controls.Add(ToolBarPanel)
        Controls.Add(TabControl1)
        KeyPreview = True
        MinimumSize = New Size(560, 360)
        Name = "Form1"
        SizeGripStyle = SizeGripStyle.Hide
        WindowState = FormWindowState.Minimized
        MainMenu.ResumeLayout(False)
        ContextMenuStrip1.ResumeLayout(False)
        AddressBar1.ResumeLayout(False)
        ToolBarPanel.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Private components As System.ComponentModel.IContainer
    Friend WithEvents MainMenu As ContextMenuStrip
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents NewTabToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseTabToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MoveTabToToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LeftToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RightToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ForwardToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReloadToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HomepageToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SettingsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AppInfoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RebootToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseTabContextMenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NewTabContextMenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MoveTabToContextMenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LeftContextMenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RightContextMenuToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents TabControl1 As BrowserTabs
    Friend WithEvents ToolBarPanel As ChromeBar
    Friend WithEvents AddressBar1 As AddressBar
    Friend WithEvents TextBox1 As AddressBox
    Friend WithEvents BackButton As IconButton
    Friend WithEvents ForwardButton As IconButton
    Friend WithEvents Refresh As IconButton
    Friend WithEvents Cancel As IconButton
    Friend WithEvents HomeButton As IconButton
    Friend WithEvents ShortcutsButton As IconButton
    Friend WithEvents MagicAILinkButton As IconButton
    Friend WithEvents SearchButton As IconButton
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Timeraltd As Timer
    Friend WithEvents Cantgoback As Timer
    Friend WithEvents QuickInfo As ToolTip
    Friend WithEvents TimerFullscreenToggle As Timer
    Friend WithEvents CheckForScreenChanges As Timer
End Class
