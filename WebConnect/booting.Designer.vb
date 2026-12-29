<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class booting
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(booting))
        Label2 = New Label()
        Label1 = New Label()
        bootprogress = New GlobeView()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.BackColor = Theme.Chrome
        Label2.Font = Theme.HeadingFont(26)
        Label2.ForeColor = Theme.Ink
        Label2.Location = New Point(0, 34)
        Label2.Size = New Size(440, 52)
        Label2.Text = "WebConnect"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        Label2.UseWaitCursor = True
        Label2.Name = "Label2"
        Label2.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.BackColor = Theme.Chrome
        Label1.Font = Theme.UiFont(10)
        Label1.ForeColor = Theme.Muted
        Label1.Location = New Point(0, 86)
        Label1.Size = New Size(440, 24)
        Label1.Text = ""
        Label1.TextAlign = ContentAlignment.MiddleCenter
        Label1.UseWaitCursor = True
        Label1.Name = "Label1"
        Label1.TabIndex = 1
        ' 
        ' bootprogress
        ' 
        bootprogress.Horizon = 0.86F
        bootprogress.Location = New Point(0, 136)
        bootprogress.Size = New Size(440, 164)
        bootprogress.UseWaitCursor = True
        bootprogress.Name = "bootprogress"
        bootprogress.TabIndex = 2
        ' 
        ' booting
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Theme.Chrome
        ClientSize = New Size(440, 300)
        Controls.Add(bootprogress)
        Controls.Add(Label2)
        Controls.Add(Label1)
        ControlBox = False
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        ShowInTaskbar = True
        StartPosition = FormStartPosition.CenterScreen
        TopMost = True
        UseWaitCursor = True
        Name = "booting"
        Text = "Booting WebConnect... Please wait"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents bootprogress As GlobeView
End Class
