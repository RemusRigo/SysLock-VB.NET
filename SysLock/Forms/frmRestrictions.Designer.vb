<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRestrictions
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
      pnlTop = New Panel()
      lblAllUsers = New Label()
      lblCurrentUser = New Label()
      pnlOptions = New Panel()
      SplitContainer = New SplitContainer()
      pnlBottom = New Panel()
      btnApply = New Button()
      lblInfo = New Label()
      pnlTop.SuspendLayout()
      pnlOptions.SuspendLayout()
      CType(SplitContainer, ComponentModel.ISupportInitialize).BeginInit()
      SplitContainer.SuspendLayout()
      pnlBottom.SuspendLayout()
      SuspendLayout()
      ' 
      ' pnlTop
      ' 
      pnlTop.Controls.Add(lblAllUsers)
      pnlTop.Controls.Add(lblCurrentUser)
      pnlTop.Dock = DockStyle.Top
      pnlTop.Location = New Point(0, 0)
      pnlTop.Name = "pnlTop"
      pnlTop.Size = New Size(800, 50)
      pnlTop.TabIndex = 1
      ' 
      ' lblAllUsers
      ' 
      lblAllUsers.Anchor = AnchorStyles.Top Or AnchorStyles.Right
      lblAllUsers.AutoSize = True
      lblAllUsers.Location = New Point(724, 9)
      lblAllUsers.Name = "lblAllUsers"
      lblAllUsers.Size = New Size(52, 15)
      lblAllUsers.TabIndex = 1
      lblAllUsers.Text = "All Users"
      ' 
      ' lblCurrentUser
      ' 
      lblCurrentUser.AutoSize = True
      lblCurrentUser.Location = New Point(3, 9)
      lblCurrentUser.Name = "lblCurrentUser"
      lblCurrentUser.Size = New Size(73, 15)
      lblCurrentUser.TabIndex = 0
      lblCurrentUser.Text = "Current User"
      ' 
      ' pnlOptions
      ' 
      pnlOptions.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      pnlOptions.Controls.Add(SplitContainer)
      pnlOptions.Location = New Point(0, 54)
      pnlOptions.Name = "pnlOptions"
      pnlOptions.Size = New Size(800, 331)
      pnlOptions.TabIndex = 2
      ' 
      ' SplitContainer
      ' 
      SplitContainer.Dock = DockStyle.Fill
      SplitContainer.Location = New Point(0, 0)
      SplitContainer.Name = "SplitContainer"
      SplitContainer.Size = New Size(800, 331)
      SplitContainer.SplitterDistance = 400
      SplitContainer.TabIndex = 1
      ' 
      ' pnlBottom
      ' 
      pnlBottom.Controls.Add(btnApply)
      pnlBottom.Controls.Add(lblInfo)
      pnlBottom.Dock = DockStyle.Bottom
      pnlBottom.Location = New Point(0, 390)
      pnlBottom.Name = "pnlBottom"
      pnlBottom.Size = New Size(800, 60)
      pnlBottom.TabIndex = 3
      ' 
      ' btnApply
      ' 
      btnApply.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnApply.Location = New Point(713, 25)
      btnApply.Name = "btnApply"
      btnApply.Size = New Size(75, 23)
      btnApply.TabIndex = 1
      btnApply.Text = "Apply"
      btnApply.UseVisualStyleBackColor = True
      ' 
      ' lblInfo
      ' 
      lblInfo.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
      lblInfo.AutoSize = True
      lblInfo.Location = New Point(12, 10)
      lblInfo.Name = "lblInfo"
      lblInfo.Size = New Size(73, 15)
      lblInfo.TabIndex = 0
      lblInfo.Text = "Current User"
      ' 
      ' frmRestrictions
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(800, 450)
      Controls.Add(pnlBottom)
      Controls.Add(pnlOptions)
      Controls.Add(pnlTop)
      Name = "frmRestrictions"
      Text = "Restrictions"
      pnlTop.ResumeLayout(False)
      pnlTop.PerformLayout()
      pnlOptions.ResumeLayout(False)
      CType(SplitContainer, ComponentModel.ISupportInitialize).EndInit()
      SplitContainer.ResumeLayout(False)
      pnlBottom.ResumeLayout(False)
      pnlBottom.PerformLayout()
      ResumeLayout(False)
   End Sub
   Friend WithEvents pnlTop As Panel
   Friend WithEvents pnlOptions As Panel
   Friend WithEvents SplitContainer As SplitContainer
   Friend WithEvents lblAllUsers As Label
   Friend WithEvents lblCurrentUser As Label
   Friend WithEvents pnlBottom As Panel
   Friend WithEvents btnApply As Button
   Friend WithEvents lblInfo As Label
End Class
