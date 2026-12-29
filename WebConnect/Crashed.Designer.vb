<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Crashed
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
        Stopcode = New BodyLabel()
        Root = New TableLayoutPanel()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Header
        ' 
        Header.Text = "Crashed.Header"
        Header.Name = "Header"
        Header.TabIndex = 0
        ' 
        ' Description
        ' 
        Description.Text = "Crashed.Description"
        Description.MaximumSize = New Size(680, 0)
        Description.Name = "Description"
        Description.TabIndex = 1
        ' 
        ' Stopcode
        ' 
        Stopcode.Text = "Crashed.Stopcode"
        Stopcode.Font = Theme.StrongFont(10)
        Stopcode.Margin = New Padding(0, 4, 0, 0)
        Stopcode.Name = "Stopcode"
        Stopcode.TabIndex = 2
        ' 
        ' Root
        ' 
        Root.AutoSize = True
        Root.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Root.ColumnCount = 1
        Root.ColumnStyles.Add(New ColumnStyle())
        Root.Controls.Add(Header, 0, 0)
        Root.Controls.Add(Description, 0, 1)
        Root.Controls.Add(Stopcode, 0, 2)
        Root.RowCount = 3
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.Location = New Point(0, 0)
        Root.Padding = New Padding(28, 18, 28, 26)
        Root.Name = "Root"
        Root.TabIndex = 3
        ' 
        ' Crashed
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        Name = "Crashed"
        Text = "WebConnect.Crashed"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Header As HeadingLabel
    Friend WithEvents Description As BodyLabel
    Friend WithEvents Stopcode As BodyLabel
    Friend WithEvents Root As TableLayoutPanel
End Class
