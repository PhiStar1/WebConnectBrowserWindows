<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EnterIPAdress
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
        IPAdressLabel = New BodyLabel()
        IPAdress = New TextBox()
        IPAdressBox = New FieldBox()
        ConnectWithHttps = New ToggleSwitch()
        Connect = New ActionButton()
        Cancel = New ActionButton()
        Actions = New FlowLayoutPanel()
        Root = New TableLayoutPanel()
        IPAdressBox.SuspendLayout()
        Actions.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Header
        ' 
        Header.Text = "EnterIPAdress.Header"
        Header.Name = "Header"
        Header.TabIndex = 0
        ' 
        ' IPAdressLabel
        ' 
        IPAdressLabel.Text = "IP"
        IPAdressLabel.Margin = New Padding(0, 0, 0, 6)
        IPAdressLabel.Name = "IPAdressLabel"
        IPAdressLabel.TabIndex = 1
        ' 
        ' IPAdress
        ' 
        IPAdress.Font = Theme.UiFont(10.5F)
        IPAdress.Name = "IPAdress"
        IPAdress.TabIndex = 2
        ' 
        ' IPAdressBox
        ' 
        IPAdressBox.Controls.Add(IPAdress)
        IPAdressBox.Size = New Size(420, 40)
        IPAdressBox.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        IPAdressBox.Margin = New Padding(0)
        IPAdressBox.Name = "IPAdressBox"
        IPAdressBox.TabIndex = 3
        ' 
        ' ConnectWithHttps
        ' 
        ConnectWithHttps.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        ConnectWithHttps.Margin = New Padding(0, 14, 0, 0)
        ConnectWithHttps.Text = "https://"
        ConnectWithHttps.Name = "ConnectWithHttps"
        ConnectWithHttps.TabIndex = 4
        ' 
        ' Connect
        ' 
        Connect.Primary = True
        Connect.Text = "Connect"
        Connect.Name = "Connect"
        Connect.TabIndex = 5
        ' 
        ' Cancel
        ' 
        Cancel.Text = "Cancel"
        Cancel.Name = "Cancel"
        Cancel.TabIndex = 6
        ' 
        ' Actions
        ' 
        Actions.AutoSize = True
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Actions.Controls.Add(Connect)
        Actions.Controls.Add(Cancel)
        Actions.Anchor = AnchorStyles.Right
        Actions.FlowDirection = FlowDirection.RightToLeft
        Actions.Margin = New Padding(0, 18, 0, 0)
        Actions.WrapContents = False
        Actions.Name = "Actions"
        Actions.TabIndex = 7
        ' 
        ' Root
        ' 
        Root.AutoSize = True
        Root.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Root.ColumnCount = 1
        Root.ColumnStyles.Add(New ColumnStyle())
        Root.Controls.Add(Header, 0, 0)
        Root.Controls.Add(IPAdressLabel, 0, 1)
        Root.Controls.Add(IPAdressBox, 0, 2)
        Root.Controls.Add(ConnectWithHttps, 0, 3)
        Root.Controls.Add(Actions, 0, 4)
        Root.RowCount = 5
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.Location = New Point(0, 0)
        Root.Padding = New Padding(28, 18, 28, 26)
        Root.Name = "Root"
        Root.TabIndex = 8
        ' 
        ' EnterIPAdress
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        Name = "EnterIPAdress"
        Text = "WebConnect.EnterIPAdress"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        Actions.ResumeLayout(False)
        Actions.PerformLayout()
        IPAdressBox.ResumeLayout(False)
        IPAdressBox.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Header As HeadingLabel
    Friend WithEvents IPAdressLabel As BodyLabel
    Friend WithEvents IPAdress As TextBox
    Friend WithEvents IPAdressBox As FieldBox
    Friend WithEvents ConnectWithHttps As ToggleSwitch
    Friend WithEvents Connect As ActionButton
    Friend WithEvents Cancel As ActionButton
    Friend WithEvents Actions As FlowLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
End Class
