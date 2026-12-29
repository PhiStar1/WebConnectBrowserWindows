<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EnterQuickConnectID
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
        QuickConnectID = New TextBox()
        QuickConnectIDBox = New FieldBox()
        ConnectWithDSMButton = New ActionButton()
        Actions = New FlowLayoutPanel()
        Root = New TableLayoutPanel()
        QuickConnectIDBox.SuspendLayout()
        Actions.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Header
        ' 
        Header.Text = "EnterQuickConnectID.Header"
        Header.Name = "Header"
        Header.TabIndex = 0
        ' 
        ' QuickConnectID
        ' 
        QuickConnectID.Font = Theme.UiFont(10.5F)
        QuickConnectID.Name = "QuickConnectID"
        QuickConnectID.TabIndex = 1
        ' 
        ' QuickConnectIDBox
        ' 
        QuickConnectIDBox.Controls.Add(QuickConnectID)
        QuickConnectIDBox.Size = New Size(420, 40)
        QuickConnectIDBox.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        QuickConnectIDBox.Margin = New Padding(0)
        QuickConnectIDBox.Name = "QuickConnectIDBox"
        QuickConnectIDBox.TabIndex = 2
        ' 
        ' ConnectWithDSMButton
        ' 
        ConnectWithDSMButton.Primary = True
        ConnectWithDSMButton.Text = "Go"
        ConnectWithDSMButton.Name = "ConnectWithDSMButton"
        ConnectWithDSMButton.TabIndex = 3
        ' 
        ' Actions
        ' 
        Actions.AutoSize = True
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Actions.Controls.Add(ConnectWithDSMButton)
        Actions.Anchor = AnchorStyles.Right
        Actions.FlowDirection = FlowDirection.RightToLeft
        Actions.Margin = New Padding(0, 18, 0, 0)
        Actions.WrapContents = False
        Actions.Name = "Actions"
        Actions.TabIndex = 4
        ' 
        ' Root
        ' 
        Root.AutoSize = True
        Root.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Root.ColumnCount = 1
        Root.ColumnStyles.Add(New ColumnStyle())
        Root.Controls.Add(Header, 0, 0)
        Root.Controls.Add(QuickConnectIDBox, 0, 1)
        Root.Controls.Add(Actions, 0, 2)
        Root.RowCount = 3
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.Location = New Point(0, 0)
        Root.Padding = New Padding(28, 18, 28, 26)
        Root.Name = "Root"
        Root.TabIndex = 5
        ' 
        ' EnterQuickConnectID
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        Name = "EnterQuickConnectID"
        Text = "WebConnect.EnterQuickConnectID"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        Actions.ResumeLayout(False)
        Actions.PerformLayout()
        QuickConnectIDBox.ResumeLayout(False)
        QuickConnectIDBox.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Header As HeadingLabel
    Friend WithEvents QuickConnectID As TextBox
    Friend WithEvents QuickConnectIDBox As FieldBox
    Friend WithEvents ConnectWithDSMButton As ActionButton
    Friend WithEvents Actions As FlowLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
End Class
