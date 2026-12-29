<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EnterMyFRITZ_Adress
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
        MyFRITZAdress = New TextBox()
        AdressBox = New FieldBox()
        Port = New TextBox()
        PortBox = New FieldBox()
        Fields = New TableLayoutPanel()
        MyFRITZAdressButton = New ActionButton()
        Actions = New FlowLayoutPanel()
        Root = New TableLayoutPanel()
        AdressBox.SuspendLayout()
        PortBox.SuspendLayout()
        Fields.SuspendLayout()
        Actions.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Header
        ' 
        Header.Text = "EnterMyFRITZ_Adress.Header"
        Header.Name = "Header"
        Header.TabIndex = 0
        ' 
        ' MyFRITZAdress
        ' 
        MyFRITZAdress.Font = Theme.UiFont(10.5F)
        MyFRITZAdress.Name = "MyFRITZAdress"
        MyFRITZAdress.TabIndex = 1
        ' 
        ' AdressBox
        ' 
        AdressBox.Controls.Add(MyFRITZAdress)
        AdressBox.Size = New Size(320, 40)
        AdressBox.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        AdressBox.Margin = New Padding(0)
        AdressBox.Name = "AdressBox"
        AdressBox.TabIndex = 2
        ' 
        ' Port
        ' 
        Port.Font = Theme.UiFont(10.5F)
        Port.Name = "Port"
        Port.TabIndex = 3
        ' 
        ' PortBox
        ' 
        PortBox.Controls.Add(Port)
        PortBox.Size = New Size(110, 40)
        PortBox.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        PortBox.Margin = New Padding(8, 0, 0, 0)
        PortBox.Name = "PortBox"
        PortBox.TabIndex = 4
        ' 
        ' Fields
        ' 
        Fields.AutoSize = True
        Fields.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Fields.ColumnCount = 2
        Fields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        Fields.ColumnStyles.Add(New ColumnStyle())
        Fields.Controls.Add(AdressBox, 0, 0)
        Fields.Controls.Add(PortBox, 1, 0)
        Fields.RowCount = 1
        Fields.RowStyles.Add(New RowStyle())
        Fields.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Fields.Margin = New Padding(0)
        Fields.Name = "Fields"
        Fields.TabIndex = 5
        ' 
        ' MyFRITZAdressButton
        ' 
        MyFRITZAdressButton.Primary = True
        MyFRITZAdressButton.Text = "Go"
        MyFRITZAdressButton.Name = "MyFRITZAdressButton"
        MyFRITZAdressButton.TabIndex = 6
        ' 
        ' Actions
        ' 
        Actions.AutoSize = True
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Actions.Controls.Add(MyFRITZAdressButton)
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
        Root.Controls.Add(Fields, 0, 1)
        Root.Controls.Add(Actions, 0, 2)
        Root.RowCount = 3
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.Location = New Point(0, 0)
        Root.Padding = New Padding(28, 18, 28, 26)
        Root.Name = "Root"
        Root.TabIndex = 8
        ' 
        ' EnterMyFRITZ_Adress
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        Name = "EnterMyFRITZ_Adress"
        Text = "WebConnect.EnterMyFRITZ_Adress"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        Actions.ResumeLayout(False)
        Actions.PerformLayout()
        Fields.ResumeLayout(False)
        Fields.PerformLayout()
        PortBox.ResumeLayout(False)
        PortBox.PerformLayout()
        AdressBox.ResumeLayout(False)
        AdressBox.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Header As HeadingLabel
    Friend WithEvents MyFRITZAdress As TextBox
    Friend WithEvents AdressBox As FieldBox
    Friend WithEvents Port As TextBox
    Friend WithEvents PortBox As FieldBox
    Friend WithEvents Fields As TableLayoutPanel
    Friend WithEvents MyFRITZAdressButton As ActionButton
    Friend WithEvents Actions As FlowLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
End Class
