'--------------------------------------------------------------------------------------------------
' SysLock: frmLock
'    © 2026 Remus Rigo
'       v1.0.20261205
'--------------------------------------------------------------------------------------------------

Public Class frmLock

   Private Const GlyphLock As String = ChrW(&HE72E)        ' padlock
   Private Const GlyphDrive As String = ChrW(&HEDA2)       ' hard drive
   Private ReadOnly lblTitle As New Label()                ' app name at the top of the sidebar

   '-----------------------------------------------------------------------------------------------
   ' New: sidebar (title + navigation buttons) and layout. Done here, before the window exists:
   ' a layout change of SplitContainer in Load (SplitterWidth, Padding...) makes it repaint its
   ' splitter while the window is being shown -> "A generic error occurred in GDI+".
   Public Sub New()
      InitializeComponent()
      Text = "SysLock"

      lblTitle.Text = "SysLock"
      lblTitle.Font = Skin.SemiboldFont(14)
      lblTitle.AutoSize = False
      lblTitle.TextAlign = ContentAlignment.MiddleLeft
      SplitContainer.Panel1.Controls.Add(lblTitle)

      Skin.StyleNavButton(btnRestrictions, GlyphLock)
      Skin.StyleNavButton(btnHideDrives, GlyphDrive)

      SplitContainer.SplitterWidth = 1                               ' a thin line between sidebar and page
      SplitContainer.Panel2.Padding = New Padding(Skin.Dp(Me, 8))
      AddHandler SplitContainer.Panel1.Resize, Sub() LayoutSidebar()
      LayoutSidebar()
   End Sub

   ' Load: colours (the dark title bar needs the window handle)
   Private Sub frmLock_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Me.Text = appTitle
      ApplySkin()
   End Sub

   ' ApplySkin: colours from Skin.Current (also re-colours the open page)
   Private Sub ApplySkin()
      Dim p As Palette = Skin.Current
      Skin.ApplyTo(Me)
      SplitContainer.BackColor = p.Border          ' the splitter line
      SplitContainer.Panel1.BackColor = p.Sidebar
      SplitContainer.Panel2.BackColor = p.Window
      Skin.UseDarkTitleBar(Me, p.IsDark)
   End Sub

   ' LayoutSidebar: title on top, navigation buttons below it, full width
   Private Sub LayoutSidebar()
      Dim pnl As SplitterPanel = SplitContainer.Panel1
      Dim m As Integer = Skin.Dp(Me, 10)
      Dim w As Integer = Math.Max(0, pnl.ClientSize.Width - 2 * m)
      lblTitle.SetBounds(m + Skin.Dp(Me, 6), m, Math.Max(0, w - Skin.Dp(Me, 6)), Skin.Dp(Me, 44))

      Dim y As Integer = lblTitle.Bottom + Skin.Dp(Me, 8)
      Dim h As Integer = Skin.Dp(Me, 38)
      For Each b As Button In {btnRestrictions, btnHideDrives}
         b.SetBounds(m, y, w, h)
         y += h + Skin.Dp(Me, 4)
      Next
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' ShowPage: embeds a form in the right panel (closing the previous one) and selects its button
   Private Sub ShowPage(page As Form, navButton As Button)
      Dim host As Control = SplitContainer.Panel2
      For Each old As Control In host.Controls.Cast(Of Control)().ToList()
         host.Controls.Remove(old)
         old.Dispose()
      Next

      page.TopLevel = False
      page.FormBorderStyle = FormBorderStyle.None
      page.Dock = DockStyle.Fill
      host.Controls.Add(page)
      page.Show()
      Skin.ApplyTo(page)

      For Each b As Button In {btnRestrictions, btnHideDrives}
         Skin.SetNavSelected(b, b Is navButton)
      Next
   End Sub

   Private Sub btnLock_Click(sender As Object, e As EventArgs) Handles btnRestrictions.Click
      ShowPage(New frmRestrictions, DirectCast(sender, Button))
   End Sub

   Private Sub btnHideDrives_Click(sender As Object, e As EventArgs) Handles btnHideDrives.Click
      ShowPage(New frmHideDrives(), DirectCast(sender, Button))
   End Sub

End Class
