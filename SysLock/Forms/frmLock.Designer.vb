<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLock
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
      SplitContainer = New SplitContainer()
      btnRestrictions = New Button()
      btnHideDrives = New Button()
      CType(SplitContainer, ComponentModel.ISupportInitialize).BeginInit()
      SplitContainer.Panel1.SuspendLayout()
      SplitContainer.SuspendLayout()
      SuspendLayout()
      ' 
      ' SplitContainer
      ' 
      SplitContainer.Dock = DockStyle.Fill
      SplitContainer.FixedPanel = FixedPanel.Panel1
      SplitContainer.Location = New Point(0, 0)
      SplitContainer.Name = "SplitContainer"
      ' 
      ' SplitContainer.Panel1
      ' 
      SplitContainer.Panel1.Controls.Add(btnRestrictions)
      SplitContainer.Panel1.Controls.Add(btnHideDrives)
      SplitContainer.Size = New Size(884, 461)
      SplitContainer.SplitterDistance = 175
      SplitContainer.TabIndex = 0
      ' 
      ' btnRestrictions
      ' 
      btnRestrictions.Location = New Point(12, 14)
      btnRestrictions.Name = "btnRestrictions"
      btnRestrictions.Size = New Size(143, 23)
      btnRestrictions.TabIndex = 1
      btnRestrictions.Text = "Restrictions"
      btnRestrictions.UseVisualStyleBackColor = True
      ' 
      ' btnHideDrives
      ' 
      btnHideDrives.Location = New Point(12, 43)
      btnHideDrives.Name = "btnHideDrives"
      btnHideDrives.Size = New Size(143, 23)
      btnHideDrives.TabIndex = 0
      btnHideDrives.Text = "Show/Hide Drives"
      btnHideDrives.UseVisualStyleBackColor = True
      ' 
      ' frmLock
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(884, 461)
      Controls.Add(SplitContainer)
      Name = "frmLock"
      StartPosition = FormStartPosition.CenterScreen
      Text = "frmLock"
      SplitContainer.Panel1.ResumeLayout(False)
      CType(SplitContainer, ComponentModel.ISupportInitialize).EndInit()
      SplitContainer.ResumeLayout(False)
      ResumeLayout(False)
   End Sub

   Friend WithEvents SplitContainer As SplitContainer
   Friend WithEvents btnHideDrives As Button
   Friend WithEvents btnRestrictions As Button
End Class
