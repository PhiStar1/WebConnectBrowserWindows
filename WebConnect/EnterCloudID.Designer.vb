<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EnterCloudID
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
        CloudID = New TextBox()
        CloudIDBox = New FieldBox()
        ConnectWithCloudIDButton = New ActionButton()
        Actions = New FlowLayoutPanel()
        Root = New TableLayoutPanel()
        CloudIDBox.SuspendLayout()
        Actions.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Header
        ' 
        Header.Text = "EnterCloudID.Header"
        Header.Name = "Header"
        Header.TabIndex = 0
        ' 
        ' CloudID
        ' 
        CloudID.Font = Theme.UiFont(10.5F)
        CloudID.Name = "CloudID"
        CloudID.TabIndex = 1
        ' 
        ' CloudIDBox
        ' 
        CloudIDBox.Controls.Add(CloudID)
        CloudIDBox.Size = New Size(420, 40)
        CloudIDBox.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        CloudIDBox.Margin = New Padding(0)
        CloudIDBox.Name = "CloudIDBox"
        CloudIDBox.TabIndex = 2
        ' 
        ' ConnectWithCloudIDButton
        ' 
        ConnectWithCloudIDButton.Primary = True
        ConnectWithCloudIDButton.Text = "Go"
        ConnectWithCloudIDButton.Name = "ConnectWithCloudIDButton"
        ConnectWithCloudIDButton.TabIndex = 3
        ' 
        ' Actions
        ' 
        Actions.AutoSize = True
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Actions.Controls.Add(ConnectWithCloudIDButton)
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
        Root.Controls.Add(CloudIDBox, 0, 1)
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
        ' EnterCloudID
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        Name = "EnterCloudID"
        Text = "WebConnect.EnterCloudID"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        Actions.ResumeLayout(False)
        Actions.PerformLayout()
        CloudIDBox.ResumeLayout(False)
        CloudIDBox.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Header As HeadingLabel
    Friend WithEvents CloudID As TextBox
    Friend WithEvents CloudIDBox As FieldBox
    Friend WithEvents ConnectWithCloudIDButton As ActionButton
    Friend WithEvents Actions As FlowLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
End Class
