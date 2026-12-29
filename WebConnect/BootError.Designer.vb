<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BootError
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(BootError))
        Label3 = New BodyLabel()
        Button2 = New ActionButton()
        Button1 = New ActionButton()
        Actions = New FlowLayoutPanel()
        Root = New TableLayoutPanel()
        Actions.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label3
        ' 
        Label3.Text = resources.GetString("Label3.Text")
        Label3.Name = "Label3"
        Label3.TabIndex = 0
        ' 
        ' Button2
        ' 
        Button2.Primary = True
        Button2.Text = "Try again"
        Button2.Name = "Button2"
        Button2.TabIndex = 1
        ' 
        ' Button1
        ' 
        Button1.Text = "Terminate"
        Button1.Name = "Button1"
        Button1.TabIndex = 2
        ' 
        ' Actions
        ' 
        Actions.AutoSize = True
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Actions.Controls.Add(Button2)
        Actions.Controls.Add(Button1)
        Actions.Anchor = AnchorStyles.Right
        Actions.FlowDirection = FlowDirection.RightToLeft
        Actions.Margin = New Padding(0, 18, 0, 0)
        Actions.WrapContents = False
        Actions.Name = "Actions"
        Actions.TabIndex = 3
        ' 
        ' Root
        ' 
        Root.AutoSize = True
        Root.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Root.ColumnCount = 1
        Root.ColumnStyles.Add(New ColumnStyle())
        Root.Controls.Add(Label3, 0, 0)
        Root.Controls.Add(Actions, 0, 1)
        Root.RowCount = 2
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.Location = New Point(0, 64)
        Root.Padding = New Padding(28, 0, 28, 26)
        Root.Name = "Root"
        Root.TabIndex = 4
        ' 
        ' BootError
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ControlBox = False
        StartPosition = FormStartPosition.CenterScreen
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        ShowTitle = True
        Name = "BootError"
        Text = "Can't boot WebConnect Application for Windows"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        Actions.ResumeLayout(False)
        Actions.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label3 As BodyLabel
    Friend WithEvents Button2 As ActionButton
    Friend WithEvents Button1 As ActionButton
    Friend WithEvents Actions As FlowLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
End Class
