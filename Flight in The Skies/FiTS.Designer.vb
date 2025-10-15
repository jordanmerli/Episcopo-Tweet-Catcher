<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FiTS
    Inherits System.Windows.Forms.Form

    'Form esegue l'override del metodo Dispose per pulire l'elenco dei componenti.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Richiesto da Progettazione Windows Form
    Private components As System.ComponentModel.IContainer

    'NOTA: la procedura che segue è richiesta da Progettazione Windows Form
    'Può essere modificata in Progettazione Windows Form.  
    'Non modificarla nell'editor del codice.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FiTS))
        Me.gamebox = New System.Windows.Forms.PictureBox()
        CType(Me.gamebox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gamebox
        '
        Me.gamebox.BackgroundImage = Global.Episcopo_Tweet_Catcher.My.Resources.Resources.clouds
        Me.gamebox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gamebox.ErrorImage = Nothing
        Me.gamebox.InitialImage = Nothing
        Me.gamebox.Location = New System.Drawing.Point(0, 0)
        Me.gamebox.Name = "gamebox"
        Me.gamebox.Size = New System.Drawing.Size(960, 668)
        Me.gamebox.TabIndex = 0
        Me.gamebox.TabStop = False
        '
        'FiTS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(174, Byte), Integer), CType(CType(207, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(960, 668)
        Me.Controls.Add(Me.gamebox)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(970, 700)
        Me.MinimumSize = New System.Drawing.Size(970, 700)
        Me.Name = "FiTS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Episcopo Tweet Catcher"
        CType(Me.gamebox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gamebox As System.Windows.Forms.PictureBox

End Class
