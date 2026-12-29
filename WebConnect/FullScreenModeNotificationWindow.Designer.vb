<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FullScreenModeNotificationWindow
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
        components = New ComponentModel.Container()
        Header = New BodyLabel()
        FullScreenSource = New HeadingLabel()
        Description = New BodyLabel()
        CloseMessage = New ActionButton()
        AutoCloseTimerIndicator = New CountdownBar()
        Actions = New TableLayoutPanel()
        Root = New TableLayoutPanel()
        AutoCloseFullscreenNotification = New Timer(components)
        CloseDelayOnIndicatorEnding = New Timer(components)
        BlendoutAnimation = New Timer(components)
        Actions.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Header
        ' 
        Header.Text = "Header"
        Header.Margin = New Padding(0, 0, 0, 2)
        Header.ForeColor = Theme.OnToastMuted
        Header.Name = "Header"
        Header.TabIndex = 0
        ' 
        ' FullScreenSource
        ' 
        FullScreenSource.ForeColor = Theme.OnToast
        FullScreenSource.Font = Theme.StrongFont(12)
        FullScreenSource.Margin = New Padding(0, 0, 0, 8)
        FullScreenSource.MaximumSize = New Size(520, 30)
        FullScreenSource.AutoEllipsis = True
        FullScreenSource.Text = "Source"
        FullScreenSource.Name = "FullScreenSource"
        FullScreenSource.TabIndex = 1
        ' 
        ' Description
        ' 
        Description.Text = "Description"
        Description.ForeColor = Theme.OnToast
        Description.Margin = New Padding(0)
        Description.Name = "Description"
        Description.TabIndex = 2
        ' 
        ' CloseMessage
        ' 
        CloseMessage.Text = "OK"
        CloseMessage.Name = "CloseMessage"
        CloseMessage.TabIndex = 3
        ' 
        ' AutoCloseTimerIndicator
        ' 
        AutoCloseTimerIndicator.Margin = New Padding(8, 8, 0, 0)
        AutoCloseTimerIndicator.Size = New Size(96, 4)
        AutoCloseTimerIndicator.Name = "AutoCloseTimerIndicator"
        AutoCloseTimerIndicator.TabIndex = 4
        ' 
        ' Actions
        ' 
        Actions.AutoSize = True
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Actions.ColumnCount = 1
        Actions.ColumnStyles.Add(New ColumnStyle())
        Actions.Controls.Add(CloseMessage, 0, 0)
        Actions.Controls.Add(AutoCloseTimerIndicator, 0, 1)
        Actions.RowCount = 2
        Actions.RowStyles.Add(New RowStyle())
        Actions.RowStyles.Add(New RowStyle())
        Actions.Anchor = AnchorStyles.Right
        Actions.Margin = New Padding(0, 10, 0, 0)
        Actions.Name = "Actions"
        Actions.TabIndex = 5
        ' 
        ' Root
        ' 
        Root.AutoSize = True
        Root.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Root.ColumnCount = 1
        Root.ColumnStyles.Add(New ColumnStyle())
        Root.Controls.Add(Header, 0, 0)
        Root.Controls.Add(FullScreenSource, 0, 1)
        Root.Controls.Add(Description, 0, 2)
        Root.Controls.Add(Actions, 0, 3)
        Root.RowCount = 4
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.Location = New Point(0, 0)
        Root.Padding = New Padding(24, 18, 24, 16)
        Root.Name = "Root"
        Root.TabIndex = 6
        ' 
        ' AutoCloseFullscreenNotification
        ' 
        AutoCloseFullscreenNotification.Interval = 250
        ' 
        ' CloseDelayOnIndicatorEnding
        ' 
        CloseDelayOnIndicatorEnding.Interval = 1000
        ' 
        ' BlendoutAnimation
        ' 
        BlendoutAnimation.Interval = 10
        ' 
        ' FullScreenModeNotificationWindow
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Theme.Toast
        ControlBox = False
        StartPosition = FormStartPosition.Manual
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        Name = "FullScreenModeNotificationWindow"
        Text = "FullScreenModeNotificationWindow"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        Actions.ResumeLayout(False)
        Actions.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Header As BodyLabel
    Friend WithEvents FullScreenSource As HeadingLabel
    Friend WithEvents Description As BodyLabel
    Friend WithEvents CloseMessage As ActionButton
    Friend WithEvents AutoCloseTimerIndicator As CountdownBar
    Friend WithEvents Actions As TableLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
    Friend WithEvents AutoCloseFullscreenNotification As Timer
    Friend WithEvents CloseDelayOnIndicatorEnding As Timer
    Friend WithEvents BlendoutAnimation As Timer
End Class
