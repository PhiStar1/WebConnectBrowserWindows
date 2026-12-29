<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ErrorWhileConnectingWithSynologyQuickConnect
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
        Label2 = New HeadingLabel()
        Label1 = New BodyLabel()
        Button1 = New ActionButton()
        Button2 = New ActionButton()
        Actions = New FlowLayoutPanel()
        Root = New TableLayoutPanel()
        Actions.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.Text = "QuickConnect kann nicht verbunden werden"
        Label2.Name = "Label2"
        Label2.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.Text = "Bei dem Versuch, eine Verbindung zu Synology QuickConnect herzustellen, ist ein Problem aufgetreten." & vbCrLf & "Erneut versuchen?"
        Label1.Name = "Label1"
        Label1.TabIndex = 1
        ' 
        ' Button1
        ' 
        Button1.Primary = True
        Button1.Text = "Erneut versuchen"
        Button1.Name = "Button1"
        Button1.TabIndex = 2
        ' 
        ' Button2
        ' 
        Button2.Text = "Abbrechen"
        Button2.Name = "Button2"
        Button2.TabIndex = 3
        ' 
        ' Actions
        ' 
        Actions.AutoSize = True
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Actions.Controls.Add(Button1)
        Actions.Controls.Add(Button2)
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
        Root.Controls.Add(Label2, 0, 0)
        Root.Controls.Add(Label1, 0, 1)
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
        ' ErrorWhileConnectingWithSynologyQuickConnect
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AcceptButton = Button1
        CancelButton = Button2
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        Name = "ErrorWhileConnectingWithSynologyQuickConnect"
        Text = "QuickConnect ist auf ein Problem gestoßen"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        Actions.ResumeLayout(False)
        Actions.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label2 As HeadingLabel
    Friend WithEvents Label1 As BodyLabel
    Friend WithEvents Button1 As ActionButton
    Friend WithEvents Button2 As ActionButton
    Friend WithEvents Actions As FlowLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
End Class
