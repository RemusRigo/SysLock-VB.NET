Imports Microsoft.Win32

Public Class frmRestrictions

#Region "Data"

   Private Enum hive
      HKCU
      HKLM
   End Enum

   '-----------------------------------------------------------------------------------------------
   ' restrictions: one check box per line: (hive, key path, value name, value when enabled (checked),
   ' value when disabled (unchecked), minimum Windows version, caption). HKCU -> left panel
   ' (current user), HKLM -> right panel (all users). All values are DWORDs.
   ' On an older Windows than MinOS the check box is shown disabled and Apply skips it.
   Private ReadOnly restrictions As New List(Of (h As hive, Path As String, Value As String, valEnable As Integer, valDisable As Integer, MinOS As WindowsVersion, Text As String)) From {
      (hive.HKCU, "Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoClose", 1, 0, WindowsVersion.Any, "Disable Shut down option"),
      (hive.HKCU, "Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoControlPanel", 1, 0, WindowsVersion.Any, "Disable Control Panel and Settings"),
      (hive.HKLM, "Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoControlPanel", 1, 0, WindowsVersion.Any, "Disable Control Panel and Settings"),
      (hive.HKCU, "Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoRun", 1, 0, WindowsVersion.Any, "Disable Run dialog (Win+R)"),
      (hive.HKCU, "Software\Microsoft\Windows\CurrentVersion\Policies\System", "DisableTaskMgr", 1, 0, WindowsVersion.Any, "Disable Task Manager"),
      (hive.HKCU, "Software\Microsoft\Windows\CurrentVersion\Policies\System", "DisableRegistryTools", 1, 0, WindowsVersion.Any, "Disable Registry Editor")
   }

   '      ("Disable Command Prompt", "DisableCMD", "Software\Policies\Microsoft\Windows\System")

   Private ReadOnly restrictionBoxes As New List(Of CheckBox)    ' Tag = index in restrictions (Integer)
   Private ReadOnly tips As New ToolTip()

#End Region

#Region "Registry"

   Private Shared Function RootKey(h As hive) As RegistryKey
      Return If(h = hive.HKCU, Registry.CurrentUser, Registry.LocalMachine)
   End Function

   '-----------------------------------------------------------------------------------------------
   ' ReadCheckBoxes: check boxes <- registry: checked when the value = valEnable
   ' (valDisable, missing or anything else: unchecked)
   Private Sub ReadCheckBoxes()
      For Each cb As CheckBox In restrictionBoxes
         Dim r = restrictions(CInt(cb.Tag))
         Using rk As RegistryKey = RootKey(r.h).OpenSubKey(r.Path, writable:=False)
            Dim value As Object = rk?.GetValue(r.Value)
            cb.Checked = TypeOf value Is Integer AndAlso CInt(value) = r.valEnable
         End Using
      Next
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' WriteCheckBoxes: registry <- check boxes: checked writes valEnable, unchecked valDisable
   ' (creates the key if needed). Errors are collected and shown once.
   Private Sub WriteCheckBoxes()
      Dim errors As New List(Of String)
      For Each cb As CheckBox In restrictionBoxes
         If Not cb.Enabled Then Continue For                  ' needs a newer Windows: not written
         Dim r = restrictions(CInt(cb.Tag))
         Try
            Using rk As RegistryKey = RootKey(r.h).CreateSubKey(r.Path)
               rk.SetValue(r.Value, If(cb.Checked, r.valEnable, r.valDisable), RegistryValueKind.DWord)
            End Using
         Catch ex As Exception
            errors.Add(r.Text & If(r.h = hive.HKLM, " (all users)", " (current user)") & ": " & ex.Message)
         End Try
      Next
      ReadCheckBoxes()          ' show what is really in the registry now
      If errors.Count > 0 Then
         MessageBox.Show(Me, "Failed to update the registry:" & vbCrLf & vbCrLf & String.Join(vbCrLf, errors),
                         Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
      End If
   End Sub

#End Region

#Region "Build UI"

   '-----------------------------------------------------------------------------------------------
   ' NewCheckList: a scrolling top-down list that fills a panel of the SplitContainer
   Private Function NewCheckList(host As Control) As FlowLayoutPanel
      Dim list As New FlowLayoutPanel With {
         .Dock = DockStyle.Fill,
         .FlowDirection = FlowDirection.TopDown,
         .WrapContents = False,
         .AutoScroll = True,
         .Padding = New Padding(Skin.Dp(Me, 12))}
      host.Controls.Add(list)
      Return list
   End Function

   '-----------------------------------------------------------------------------------------------
   ' BuildCheckBoxes: one check box per entry of restrictions: HKCU in Panel1, HKLM in Panel2
   Private Sub BuildCheckBoxes()
      Dim listCurrentUser As FlowLayoutPanel = NewCheckList(SplitContainer.Panel1)
      Dim listAllUsers As FlowLayoutPanel = NewCheckList(SplitContainer.Panel2)

      listCurrentUser.SuspendLayout()
      listAllUsers.SuspendLayout()
      For i As Integer = 0 To restrictions.Count - 1
         Dim r = restrictions(i)
         Dim cb As New CheckBox With {
            .Text = r.Text,
            .Tag = i,
            .AutoSize = True,
            .Font = Skin.UiFont(9.75F),
            .Margin = New Padding(0, 0, 0, Skin.Dp(Me, 8))}
         If Not OSVersion.IsAtLeast(r.MinOS) Then
            cb.Enabled = False
            tips.SetToolTip(cb, "Requires " & OSVersion.DisplayName(r.MinOS) & " or later")
         End If
         If r.h = hive.HKCU Then listCurrentUser.Controls.Add(cb) Else listAllUsers.Controls.Add(cb)
         restrictionBoxes.Add(cb)
      Next
      listCurrentUser.ResumeLayout()
      listAllUsers.ResumeLayout()
   End Sub

#End Region

#Region "Events"

   Private Sub frmRestrictions_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Dim elevated As Boolean = IsAppElevated()
      lblInfo.Text = If(elevated, "Running as administrator (can make changes)", "Running as standard user (cannot make changes)") & vbCrLf & "Changes will take effect after a logoff/logon or restart."

      BuildCheckBoxes()
      ReadCheckBoxes()

      Skin.StyleCard(lblInfo, If(elevated, CardKind.Info, CardKind.Warning))
      Skin.StyleButton(btnApply, primary:=True)
      Skin.RoundCorners(btnApply, radius:=8)
      btnApply.Enabled = elevated        ' Policies keys are read-only without admin rights
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' SplitContainer: Resize: keep the splitter in the middle (both columns the same width)
   Private Sub SplitContainer_Resize(sender As Object, e As EventArgs) Handles SplitContainer.Resize
      Dim sc As SplitContainer = SplitContainer
      Dim middle As Integer = (sc.Width - sc.SplitterWidth) \ 2
      ' SplitterDistance must leave both panels their minimum size, or it throws
      If middle >= sc.Panel1MinSize AndAlso sc.Width - sc.SplitterWidth - middle >= sc.Panel2MinSize Then
         sc.SplitterDistance = middle
      End If
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmRestrictions: Disposed: release the tooltips (runs on Close() and on Dispose())
   Private Sub frmRestrictions_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
      tips.Dispose()
   End Sub

   Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
      WriteCheckBoxes()
   End Sub

#End Region

End Class
