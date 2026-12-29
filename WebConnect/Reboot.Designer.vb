<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Reboot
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
        Description = New BodyLabel()
        RebootWebConnect = New ActionButton()
        Cancel = New ActionButton()
        Actions = New FlowLayoutPanel()
        Root = New TableLayoutPanel()
        Actions.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Header
        ' 
        Header.Text = "Reboot WebConnect"
        Header.Name = "Header"
        Header.TabIndex = 0
        ' 
        ' Description
        ' 
        Description.Text = "Reboot.Description"
        Description.Name = "Description"
        Description.TabIndex = 1
        ' 
        ' RebootWebConnect
        ' 
        RebootWebConnect.Primary = True
        RebootWebConnect.Text = "Reboot"
        RebootWebConnect.Name = "RebootWebConnect"
        RebootWebConnect.TabIndex = 2
        ' 
        ' Cancel
        ' 
        Cancel.Text = "Cancel"
        Cancel.Name = "Cancel"
        Cancel.TabIndex = 3
        ' 
        ' Actions
        ' 
        Actions.AutoSize = True
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Actions.Controls.Add(RebootWebConnect)
        Actions.Controls.Add(Cancel)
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
        Root.Controls.Add(Description, 0, 1)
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
        ' Reboot
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AcceptButton = RebootWebConnect
        CancelButton = Cancel
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        Name = "Reboot"
        Text = "WebConnect.Reboot"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        Actions.ResumeLayout(False)
        Actions.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Header As HeadingLabel
    Friend WithEvents Description As BodyLabel
    Friend WithEvents RebootWebConnect As ActionButton
    Friend WithEvents Cancel As ActionButton
    Friend WithEvents Actions As FlowLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
End Class
