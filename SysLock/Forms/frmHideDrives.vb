'--------------------------------------------------------------------------------------------------
' SysLock: frmHideDrives
'    © 2026 Remus Rigo
'       v1.0.20261205
'--------------------------------------------------------------------------------------------------

Imports System.IO
Imports Microsoft.Win32

Public Class frmHideDrives

#Region "Data"

   Private ReadOnly driveBoxes As New List(Of CheckBox)    ' A: to Z:, in order; Tag = drive letter (Char)
   Private ReadOnly tips As New ToolTip()
   Private ReadOnly regPath As String = "Software\Microsoft\Windows\CurrentVersion\Policies\Explorer"

   Enum Hive
      CurrentUser
      AllUsers
   End Enum

#End Region

#Region "Registry"

   Private Function GetHiddenDrives(user As Hive) As HashSet(Of Char)
      Dim hidden As New HashSet(Of Char)
      Using key As RegistryKey = If(user = Hive.CurrentUser, Registry.CurrentUser, Registry.LocalMachine).OpenSubKey(regPath, writable:=False)
         If key IsNot Nothing Then
            Dim value As Object = key.GetValue("NoDrives")
            If TypeOf value Is Integer Then
               Dim mask As Integer = CInt(value)
               For i As Integer = 0 To 25
                  If (mask And (1 << i)) <> 0 Then hidden.Add(ChrW(AscW("A"c) + i))
               Next
            End If
         End If
      End Using
      Return hidden
   End Function

   Private Function SetHiddenDrives(user As Hive, hidden As HashSet(Of Char)) As Boolean
      Dim mask As Integer = 0
      For Each letter As Char In hidden
         If letter >= "A"c AndAlso letter <= "Z"c Then mask = mask Or (1 << (AscW(letter) - AscW("A"c)))
      Next
      Try
         Using key As RegistryKey = If(user = Hive.CurrentUser, Registry.CurrentUser, Registry.LocalMachine).CreateSubKey(regPath)
            If mask = 0 Then
               key.DeleteValue("NoDrives", throwOnMissingValue:=False)
            Else
               key.SetValue("NoDrives", mask, RegistryValueKind.DWord)
            End If
         End Using
         Return True
      Catch ex As Exception
         MessageBox.Show(Me, "Failed to update the registry: " & ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
         Return False
      End Try
   End Function

#End Region

#Region "Build UI"

   '-----------------------------------------------------------------------------------------------
   ' Updates the state of the drive checkboxes based on the currently hidden drives.
   Private Sub UpdateCheckBoxes()
      Dim hidden As HashSet(Of Char) = GetHiddenDrives(If(rbtnCurrentUser.Checked, Hive.CurrentUser, Hive.AllUsers))
      For Each cb As CheckBox In driveBoxes
         cb.Checked = hidden.Contains(cb.Tag)
      Next
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Updates the registry based on the state of the drive checkboxes.
   Private Sub UpdateRegHiddenDrives()
      Dim hidden As New HashSet(Of Char)
      For Each cb As CheckBox In driveBoxes
         If cb.Checked Then hidden.Add(cb.Tag)
      Next
      SetHiddenDrives(If(rbtnCurrentUser.Checked, Hive.CurrentUser, Hive.AllUsers), hidden)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' DriveCaption: second line of a tile: "System", the volume label, or the drive type
   Private Shared Function DriveCaption(d As DriveInfo, isSystem As Boolean) As String
      If isSystem Then Return "System"
      Dim label As String = ""
      Try
         If d.IsReady Then label = d.VolumeLabel
      Catch
      End Try
      If label.Length > 12 Then label = label.Substring(0, 11) & "…"
      If label.Length > 0 Then Return label
      Select Case d.DriveType
         Case DriveType.Fixed : Return "Local disk"
         Case DriveType.Removable : Return "Removable"
         Case DriveType.Network : Return "Network"
         Case DriveType.CDRom : Return "CD / DVD"
         Case DriveType.Ram : Return "RAM disk"
         Case Else : Return "Drive"
      End Select
   End Function


   '-----------------------------------------------------------------------------------------------
   ' BuildCheckBoxTooltip: returns a tooltip string for a drive checkbox, showing the drive type, volume label, and free space if available
   Private Shared Function BuildCheckBoxTooltip(d As DriveInfo) As String
      Dim s As String = d.Name & "   " & d.DriveType.ToString()
      Try
         If d.IsReady Then
            If d.VolumeLabel.Length > 0 Then s &= "   " & d.VolumeLabel
            s &= vbCrLf & d.DriveFormat & "   " & FormatSize(d.AvailableFreeSpace) & " free of " & FormatSize(d.TotalSize)
         End If
      Catch
      End Try
      Return s
   End Function

   '-----------------------------------------------------------------------------------------------
   ' BuildDrives: creates a checkbox for each drive letter A-Z, showing the volume label or type if it exists, dimmed if not
   Private Sub BuildDrives()
      Dim present As Dictionary(Of Char, DriveInfo) = DriveInfo.GetDrives().ToDictionary(Function(d) Char.ToUpperInvariant(d.Name(0)))
      Dim systemLetter As Char = Char.ToUpperInvariant(Path.GetPathRoot(Environment.SystemDirectory)(0))

      pnlDrives.AutoScroll = True
      pnlDrives.SuspendLayout()
      For i As Integer = 0 To 25
         Dim letter As Char = ChrW(AscW("A"c) + i)
         Dim drive As DriveInfo = Nothing
         Dim exists As Boolean = present.TryGetValue(letter, drive)

         Dim cb As New CheckBox With {
            .Name = "chkDrive" & letter,
            .Tag = letter,
            .Text = letter & ":" & vbCrLf & If(exists, DriveCaption(drive, letter = systemLetter), "—")}
         pnlDrives.Controls.Add(cb)
         Skin.StyleTile(cb, dimmed:=Not exists)
         tips.SetToolTip(cb, If(exists, BuildCheckBoxTooltip(drive), letter & ":\   no drive"))
         driveBoxes.Add(cb)
      Next
      pnlDrives.ResumeLayout()

      ' layout: tiles fill the page, the main button sits bottom-right
      Dim m As Integer = Skin.Dp(Me, 12)
      Skin.StyleButton(btnApply, primary:=True)
      Skin.RoundCorners(btnApply, radius:=8)
      btnApply.Size = New Size(Skin.Dp(Me, 120), Skin.Dp(Me, 34))
      btnApply.Location = New Point(ClientSize.Width - m - btnApply.Width, ClientSize.Height - m - btnApply.Height)
      btnApply.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      pnlDrives.SetBounds(m, m, Math.Max(0, ClientSize.Width - 2 * m), Math.Max(0, btnApply.Top - 2 * m))
      pnlDrives.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      AddHandler pnlDrives.Resize, Sub() LayoutDriveBoxes()
   End Sub

   Private Sub BuildContextMenu()
      Dim m As New ContextMenuStrip()
      m.Items.Add("Refresh", Nothing, Sub() UpdateCheckBoxes())
      m.Items.Add(New ToolStripSeparator())
      m.Items.Add("Select all", Nothing, Sub()
                                            For Each cb As CheckBox In driveBoxes
                                               If cb.Enabled Then cb.Checked = True
                                            Next
                                         End Sub)
      m.Items.Add("Select none", Nothing, Sub()
                                             For Each cb As CheckBox In driveBoxes
                                                If cb.Enabled Then cb.Checked = False
                                             Next
                                          End Sub)
      m.Items.Add("Invert selection", Nothing, Sub()
                                                  For Each cb As CheckBox In driveBoxes
                                                     If cb.Enabled Then cb.Checked = Not cb.Checked
                                                  Next
                                               End Sub)
      pnlDrives.ContextMenuStrip = m
      Me.ContextMenuStrip = m

      For Each cb As CheckBox In driveBoxes
         cb.ContextMenuStrip = m
      Next

   End Sub

#End Region


   Private Shared Function FormatSize(bytes As Long) As String
      Dim gb As Double = bytes / 1024.0 ^ 3
      Return If(gb >= 1024, (gb / 1024).ToString("0.0") & " TB", gb.ToString("0.0") & " GB")
   End Function

#Region "Events"

   '-----------------------------------------------------------------------------------------------
   ' pnlDrives: Resize: LayoutDriveBoxes: tiles in a grid, as many columns as fit the panel's width
   Private Sub LayoutDriveBoxes()
      Dim w As Integer = Skin.Dp(Me, 96)
      Dim h As Integer = Skin.Dp(Me, 64)
      Dim gap As Integer = Skin.Dp(Me, 10)
      Dim cols As Integer = Math.Max(1, (pnlDrives.ClientSize.Width + gap) \ (w + gap))
      Dim scroll As Point = pnlDrives.AutoScrollPosition

      pnlDrives.SuspendLayout()
      For i As Integer = 0 To driveBoxes.Count - 1
         driveBoxes(i).SetBounds(scroll.X + (i Mod cols) * (w + gap), scroll.Y + (i \ cols) * (h + gap), w, h)
      Next
      pnlDrives.ResumeLayout()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmHideDrives: Load
   Private Sub frmHideDrives_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Dim elevated As Boolean = IsAppElevated()
      lblInfo.Text = If(elevated, "Running as administrator (can make changes)", "Running as standard user (cannot make changes)") & vbCrLf & "Changes will take effect after a logoff/logon or restart."
      btnApply.Enabled = elevated

      Skin.StyleCard(lblInfo, If(elevated, CardKind.Info, CardKind.Warning))

      BuildDrives()
      LayoutDriveBoxes()
      BuildContextMenu()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmHideDrives: Shown: update the checkboxes to match the current registry state
   Private Sub frmHideDrives_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
      UpdateCheckBoxes()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmHideDrives: Disposed: release the tooltips (runs on Close() and on Dispose())
   Private Sub frmHideDrives_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
      tips.Dispose()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmHideDrives: Resize: re-layout the drive boxes
   Private Sub frmHideDrives_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
      LayoutDriveBoxes()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' btnShowHide: click: update the registry based on the checkboxes
   Private Sub btnShowHide_Click(sender As Object, e As EventArgs) Handles btnApply.Click
      UpdateRegHiddenDrives()
   End Sub

   Private Sub rbtnCurrentUser_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnCurrentUser.CheckedChanged
      If rbtnCurrentUser.Checked Then UpdateCheckBoxes()
   End Sub

   Private Sub rbtnAllUsers_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnAllUsers.CheckedChanged
      If rbtnAllUsers.Checked Then UpdateCheckBoxes()
   End Sub

#End Region

End Class
