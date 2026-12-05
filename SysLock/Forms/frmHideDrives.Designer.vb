<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHideDrives
   Inherits System.Windows.Forms.Form

   'Form overrides dispose to clean up the component list.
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

   'Required by the Windows Form Designer
   Private components As System.ComponentModel.IContainer

   'NOTE: The following procedure is required by the Windows Form Designer
   'It can be modified using the Windows Form Designer.  
   'Do not modify it using the code editor.
   <System.Diagnostics.DebuggerStepThrough()> _
   Private Sub InitializeComponent()
      pnlDrives = New Panel()
      btnShowHide = New Button()
      rbtnCurrentUser = New RadioButton()
      rbtnAllUsers = New RadioButton()
      lblInfo = New Label()
      SuspendLayout()
      ' 
      ' pnlDrives
      ' 
      pnlDrives.Location = New Point(12, 12)
      pnlDrives.Name = "pnlDrives"
      pnlDrives.Size = New Size(603, 376)
      pnlDrives.TabIndex = 0
      ' 
      ' btnShowHide
      ' 
      btnShowHide.Location = New Point(537, 412)
      btnShowHide.Name = "btnShowHide"
      btnShowHide.Size = New Size(75, 23)
      btnShowHide.TabIndex = 1
      btnShowHide.Text = "Show/Hide"
      btnShowHide.UseVisualStyleBackColor = True
      ' 
      ' rbtnCurrentUser
      ' 
      rbtnCurrentUser.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
      rbtnCurrentUser.AutoSize = True
      rbtnCurrentUser.Checked = True
      rbtnCurrentUser.Location = New Point(13, 394)
      rbtnCurrentUser.Name = "rbtnCurrentUser"
      rbtnCurrentUser.Size = New Size(91, 19)
      rbtnCurrentUser.TabIndex = 2
      rbtnCurrentUser.TabStop = True
      rbtnCurrentUser.Text = "Current User"
      rbtnCurrentUser.UseVisualStyleBackColor = True
      ' 
      ' rbtnAllUsers
      ' 
      rbtnAllUsers.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
      rbtnAllUsers.AutoSize = True
      rbtnAllUsers.Location = New Point(13, 416)
      rbtnAllUsers.Name = "rbtnAllUsers"
      rbtnAllUsers.Size = New Size(70, 19)
      rbtnAllUsers.TabIndex = 3
      rbtnAllUsers.Text = "All Users"
      rbtnAllUsers.UseVisualStyleBackColor = True
      ' 
      ' lblInfo
      ' 
      lblInfo.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
      lblInfo.AutoSize = True
      lblInfo.ForeColor = Color.Silver
      lblInfo.Location = New Point(220, 394)
      lblInfo.Name = "lblInfo"
      lblInfo.Size = New Size(154, 15)
      lblInfo.TabIndex = 4
      lblInfo.Text = "Restart PC to apply changes"
      ' 
      ' frmHideDrives
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(624, 441)
      Controls.Add(lblInfo)
      Controls.Add(rbtnAllUsers)
      Controls.Add(rbtnCurrentUser)
      Controls.Add(btnShowHide)
      Controls.Add(pnlDrives)
      Name = "frmHideDrives"
      Text = "Hide Drives"
      ResumeLayout(False)
      PerformLayout()
   End Sub

   Friend WithEvents pnlDrives As Panel
   Friend WithEvents btnShowHide As Button
   Friend WithEvents rbtnCurrentUser As RadioButton
   Friend WithEvents rbtnAllUsers As RadioButton
   Friend WithEvents lblInfo As Label
End Class
