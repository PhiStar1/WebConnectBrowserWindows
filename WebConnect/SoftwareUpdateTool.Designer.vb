<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SoftwareUpdateTool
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
        Label1 = New HeadingLabel()
        Label4 = New BodyLabel()
        RichTextBox1 = New InfoText()
        DownloadButton = New ActionButton()
        Label2 = New ActionButton()
        Actions = New FlowLayoutPanel()
        Root = New TableLayoutPanel()
        Actions.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.Text = "Es wird nach Software-Updates für dein WebConnect gesucht"
        Label1.Name = "Label1"
        Label1.TabIndex = 0
        ' 
        ' Label4
        ' 
        Label4.Text = ""
        Label4.Name = "Label4"
        Label4.TabIndex = 1
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = Theme.Surface
        RichTextBox1.Size = New Size(600, 260)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.TabIndex = 2
        ' 
        ' DownloadButton
        ' 
        DownloadButton.Primary = True
        DownloadButton.Text = "Herunterladen"
        DownloadButton.Name = "DownloadButton"
        DownloadButton.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.Text = "Schließen"
        Label2.Name = "Label2"
        Label2.TabIndex = 4
        ' 
        ' Actions
        ' 
        Actions.AutoSize = True
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Actions.Controls.Add(DownloadButton)
        Actions.Controls.Add(Label2)
        Actions.Anchor = AnchorStyles.Right
        Actions.FlowDirection = FlowDirection.RightToLeft
        Actions.Margin = New Padding(0, 18, 0, 0)
        Actions.WrapContents = False
        Actions.Name = "Actions"
        Actions.TabIndex = 5
        ' 
        ' Root
        ' 
        Root.AutoSize = True
        Root.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Root.ColumnCount = 1
        Root.ColumnStyles.Add(New ColumnStyle())
        Root.Controls.Add(Label1, 0, 0)
        Root.Controls.Add(Label4, 0, 1)
        Root.Controls.Add(RichTextBox1, 0, 2)
        Root.Controls.Add(Actions, 0, 3)
        Root.RowCount = 4
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.Location = New Point(0, 0)
        Root.Padding = New Padding(28, 18, 28, 26)
        Root.Name = "Root"
        Root.TabIndex = 6
        ' 
        ' SoftwareUpdateTool
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        Name = "SoftwareUpdateTool"
        Text = "Software-Update"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        Actions.ResumeLayout(False)
        Actions.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As HeadingLabel
    Friend WithEvents Label4 As BodyLabel
    Friend WithEvents RichTextBox1 As InfoText
    Friend WithEvents DownloadButton As ActionButton
    Friend WithEvents Label2 As ActionButton
    Friend WithEvents Actions As FlowLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
End Class
