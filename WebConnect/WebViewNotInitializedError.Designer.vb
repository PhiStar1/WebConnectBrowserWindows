<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class WebViewNotInitializedError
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
        Label2 = New BodyLabel()
        Label3 = New ActionButton()
        Actions = New FlowLayoutPanel()
        Root = New TableLayoutPanel()
        Actions.SuspendLayout()
        Root.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.Text = "WebView-Komponente nicht initialisiert"
        Label1.Name = "Label1"
        Label1.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.Text = "Die WebView-Komponente muss initialisiert sein, dass du diesen Befehl ausführen kannst." & vbCrLf & "Versuche, kurz zu warten, die App neuzustarten oder einen neuen Tab zu öffnen."
        Label2.Name = "Label2"
        Label2.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.Primary = True
        Label3.Text = "OK"
        Label3.Name = "Label3"
        Label3.TabIndex = 2
        ' 
        ' Actions
        ' 
        Actions.AutoSize = True
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Actions.Controls.Add(Label3)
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
        Root.Controls.Add(Label1, 0, 0)
        Root.Controls.Add(Label2, 0, 1)
        Root.Controls.Add(Actions, 0, 2)
        Root.RowCount = 3
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.RowStyles.Add(New RowStyle())
        Root.Location = New Point(0, 0)
        Root.Padding = New Padding(28, 18, 28, 26)
        Root.Name = "Root"
        Root.TabIndex = 4
        ' 
        ' WebViewNotInitializedError
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AcceptButton = Label3
        CancelButton = Label3
        AutoSize = True
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        Controls.Add(Root)
        Name = "WebViewNotInitializedError"
        Text = "WebView nicht initialisiert"
        Root.ResumeLayout(False)
        Root.PerformLayout()
        Actions.ResumeLayout(False)
        Actions.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As HeadingLabel
    Friend WithEvents Label2 As BodyLabel
    Friend WithEvents Label3 As ActionButton
    Friend WithEvents Actions As FlowLayoutPanel
    Friend WithEvents Root As TableLayoutPanel
End Class
