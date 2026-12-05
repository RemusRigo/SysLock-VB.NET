Imports Microsoft.Win32

'--------------------------------------------------------------------------------------------------
' Skin: SysLock's look. A dark / light palette (follows the Windows app mode) with a green accent,
' and helpers that restyle standard WinForms controls: sidebar navigation buttons, flat buttons,
' toggle tiles (check boxes drawn as buttons), context menus and the dark title bar.
'
' Use: Skin.ApplyTo(form) after the controls exist; style special controls once with
' StyleNavButton / StyleButton(primary) / StyleTile, ApplyTo keeps them in their style.
'--------------------------------------------------------------------------------------------------

Public NotInheritable Class Palette
   Public Property IsDark As Boolean
   Public Property Window As Color        ' form / page background
   Public Property Sidebar As Color       ' left navigation panel
   Public Property Surface As Color       ' tiles, buttons, menus
   Public Property Hover As Color         ' hovered tile / button
   Public Property Border As Color        ' outlines, splitter line
   Public Property Text As Color
   Public Property TextDim As Color       ' secondary text, unused drives
   Public Property Accent As Color        ' selection, checked tiles, primary button
   Public Property AccentHover As Color
   Public Property AccentSoft As Color    ' selected navigation item
   Public Property OnAccent As Color      ' text on Accent
   Public Property Warning As Color       ' warning cards (amber)
End Class

' CardKind: the colour and icon of an info card (Skin.StyleCard)
Public Enum CardKind
   Info
   Warning
End Enum

Public Module Skin

   Public ReadOnly Dark As New Palette With {
      .IsDark = True,
      .Window = Color.FromArgb(24, 26, 31), .Sidebar = Color.FromArgb(18, 20, 24),
      .Surface = Color.FromArgb(33, 36, 43), .Hover = Color.FromArgb(44, 48, 57),
      .Border = Color.FromArgb(52, 57, 67),
      .Text = Color.FromArgb(232, 234, 237), .TextDim = Color.FromArgb(140, 148, 160),
      .Accent = Color.FromArgb(46, 204, 138), .AccentHover = Color.FromArgb(78, 222, 162),
      .AccentSoft = Color.FromArgb(30, 58, 48), .OnAccent = Color.FromArgb(10, 24, 18),
      .Warning = Color.FromArgb(240, 180, 60)}

   Public ReadOnly Light As New Palette With {
      .IsDark = False,
      .Window = Color.FromArgb(246, 247, 249), .Sidebar = Color.FromArgb(236, 238, 242),
      .Surface = Color.FromArgb(255, 255, 255), .Hover = Color.FromArgb(226, 230, 235),
      .Border = Color.FromArgb(212, 217, 224),
      .Text = Color.FromArgb(27, 31, 36), .TextDim = Color.FromArgb(110, 118, 130),
      .Accent = Color.FromArgb(16, 150, 95), .AccentHover = Color.FromArgb(13, 128, 81),
      .AccentSoft = Color.FromArgb(212, 240, 226), .OnAccent = Color.FromArgb(255, 255, 255),
      .Warning = Color.FromArgb(185, 115, 0)}

   Private _current As Palette

   ' Current: the palette in use (first use: the Windows app mode)
   Public Property Current As Palette
      Get
         If _current Is Nothing Then _current = If(WindowsUsesLightTheme(), Light, Dark)
         Return _current
      End Get
      Set(value As Palette)
         _current = value
      End Set
   End Property

   '-----------------------------------------------------------------------------------------------
   ' WindowsUsesLightTheme: Settings > Personalization > Colors > "Choose your app mode"
   Public Function WindowsUsesLightTheme() As Boolean
      Try
         Using k As RegistryKey = Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")
            Dim v As Object = k?.GetValue("AppsUseLightTheme")
            If TypeOf v Is Integer Then Return CInt(v) <> 0
         End Using
      Catch
      End Try
      Return True
   End Function

#Region "Fonts & DPI"

   Private ReadOnly fontCache As New Dictionary(Of String, Font)
   Private _iconFamily As String

   ' Dp: logical pixels (96 dpi) -> pixels on the control's monitor
   Public Function Dp(c As Control, value As Integer) As Integer
      Return CInt(Math.Round(value * c.DeviceDpi / 96.0F))
   End Function

   Public Function UiFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
      Return CachedFont("Segoe UI", size, style)
   End Function

   Public Function SemiboldFont(size As Single) As Font
      Return CachedFont(If(IsInstalled("Segoe UI Semibold"), "Segoe UI Semibold", "Segoe UI"), size, FontStyle.Regular)
   End Function

   ' IconFont: Segoe Fluent Icons (Windows 11), else Segoe MDL2 Assets (Windows 10)
   Public Function IconFont(size As Single) As Font
      If _iconFamily Is Nothing Then _iconFamily = If(IsInstalled("Segoe Fluent Icons"), "Segoe Fluent Icons", "Segoe MDL2 Assets")
      Return CachedFont(_iconFamily, size, FontStyle.Regular)
   End Function

   Private Function CachedFont(family As String, size As Single, style As FontStyle) As Font
      Dim key As String = $"{family}|{size}|{CInt(style)}"
      Dim f As Font = Nothing
      If Not fontCache.TryGetValue(key, f) Then
         f = New Font(family, size, style)
         fontCache(key) = f
      End If
      Return f
   End Function

   Private Function IsInstalled(family As String) As Boolean
      Using f As New Font(family, 10)
         Return String.Equals(f.Name, family, StringComparison.OrdinalIgnoreCase)
      End Using
   End Function

#End Region

#Region "Apply"

   '-----------------------------------------------------------------------------------------------
   ' ApplyTo: colours a control and everything inside it (and their context menus) with Current
   Public Sub ApplyTo(root As Control)
      Dim p As Palette = Current

      If TypeOf root Is Form Then
         root.BackColor = p.Window
         root.ForeColor = p.Text
      ElseIf TypeOf root Is Button Then
         Dim b As Button = DirectCast(root, Button)
         If navGlyphs.ContainsKey(b) Then
            ColorNavButton(b)
         Else
            StyleButton(b, primaryButtons.Contains(b))
         End If
      ElseIf TypeOf root Is CheckBox Then
         Dim cb As CheckBox = DirectCast(root, CheckBox)
         If cb.Appearance = Appearance.Button Then ColorTile(cb) Else cb.ForeColor = p.Text
      ElseIf TypeOf root Is Label Then
         root.ForeColor = p.Text
         root.Invalidate()                    ' cards repaint with the new palette
      End If

      If TypeOf root Is ScrollableControl AndAlso DirectCast(root, ScrollableControl).AutoScroll Then ThemeScrollbars(root)
      If root.ContextMenuStrip IsNot Nothing Then StyleMenu(root.ContextMenuStrip)
      For Each c As Control In root.Controls
         ApplyTo(c)
      Next
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' UseDarkTitleBar: dark / light caption bar (Windows 10 2004+ / 11); ignored on older Windows
   Private Declare Function DwmSetWindowAttribute Lib "dwmapi.dll" (hwnd As IntPtr, attribute As Integer, ByRef value As Integer, size As Integer) As Integer
   Private Const DWMWA_USE_IMMERSIVE_DARK_MODE As Integer = 20
   Private Const DWMWA_USE_IMMERSIVE_DARK_MODE_OLD As Integer = 19   ' Windows 10 before 20H1

   Public Sub UseDarkTitleBar(f As Form, dark As Boolean)
      Dim value As Integer = If(dark, 1, 0)
      Try
         If DwmSetWindowAttribute(f.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, value, 4) <> 0 Then
            DwmSetWindowAttribute(f.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE_OLD, value, 4)
         End If
      Catch
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' ThemeScrollbars: dark / light scroll bars on a scrolling control (Windows 10 1809+)
   Private Declare Unicode Function SetWindowTheme Lib "uxtheme.dll" (hwnd As IntPtr, appName As String, idList As String) As Integer

   Public Sub ThemeScrollbars(c As Control)
      Try
         SetWindowTheme(c.Handle, If(Current.IsDark, "DarkMode_Explorer", "Explorer"), Nothing)
      Catch
      End Try
   End Sub

#End Region

#Region "Buttons"

   Private ReadOnly primaryButtons As New HashSet(Of Button)

   '-----------------------------------------------------------------------------------------------
   ' StyleButton: flat button; primary = filled with the accent colour (the page's main action)
   Public Sub StyleButton(b As Button, Optional primary As Boolean = False)
      Dim p As Palette = Current
      If primary AndAlso primaryButtons.Add(b) Then AddHandler b.Disposed, Sub() primaryButtons.Remove(b)

      b.FlatStyle = FlatStyle.Flat
      b.UseVisualStyleBackColor = False
      b.Cursor = Cursors.Hand
      b.Font = SemiboldFont(9.5F)
      If primary Then
         b.BackColor = p.Accent
         b.ForeColor = p.OnAccent
         b.FlatAppearance.BorderSize = 0
         b.FlatAppearance.MouseOverBackColor = p.AccentHover
         b.FlatAppearance.MouseDownBackColor = p.Accent
      Else
         b.BackColor = p.Surface
         b.ForeColor = p.Text
         b.FlatAppearance.BorderSize = 1
         b.FlatAppearance.BorderColor = p.Border
         b.FlatAppearance.MouseOverBackColor = p.Hover
         b.FlatAppearance.MouseDownBackColor = p.Border
      End If
      b.Invalidate()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' RoundCorners: draws a (styled) button as an anti-aliased rounded rectangle, radius in logical
   ' pixels. Colours come from the button itself (BackColor, FlatAppearance), so StyleButton and
   ' ApplyTo keep working; the corners show the parent's background.
   Private ReadOnly roundRadius As New Dictionary(Of Button, Integer)

   Public Sub RoundCorners(b As Button, Optional radius As Integer = 8)
      If Not roundRadius.ContainsKey(b) Then
         AddHandler b.Paint, AddressOf RoundButton_Paint
         AddHandler b.Disposed, Sub() roundRadius.Remove(b)
      End If
      roundRadius(b) = radius
      b.Invalidate()
   End Sub

   Private Sub RoundButton_Paint(sender As Object, e As PaintEventArgs)
      Dim b As Button = DirectCast(sender, Button)
      Dim g As Graphics = e.Graphics
      Dim r As Integer = Math.Min(Dp(b, roundRadius(b)), Math.Min(b.Width, b.Height) \ 2)

      ' state colour: the same ones the flat button would use
      Dim mouseIn As Boolean = b.ClientRectangle.Contains(b.PointToClient(Control.MousePosition))
      Dim fill As Color = b.BackColor
      If Not b.Enabled Then
         fill = Current.Border
      ElseIf mouseIn AndAlso (Control.MouseButtons And MouseButtons.Left) <> 0 AndAlso b.Capture Then
         fill = b.FlatAppearance.MouseDownBackColor
      ElseIf mouseIn Then
         fill = b.FlatAppearance.MouseOverBackColor
      End If
      If fill.IsEmpty Then fill = b.BackColor

      g.Clear(If(b.Parent IsNot Nothing, b.Parent.BackColor, Current.Window))
      g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
      Using path As Drawing2D.GraphicsPath = RoundedRect(New RectangleF(0, 0, b.Width - 1, b.Height - 1), r)
         Using br As New SolidBrush(fill)
            g.FillPath(br, path)
         End Using
         If b.FlatAppearance.BorderSize > 0 Then
            Using pen As New Pen(If(b.FlatAppearance.BorderColor.IsEmpty, Current.Border, b.FlatAppearance.BorderColor), b.FlatAppearance.BorderSize)
               g.DrawPath(pen, path)
            End Using
         End If
         If b.Focused AndAlso b.Enabled Then
            Using pen As New Pen(Color.FromArgb(110, b.ForeColor), 1)
               Using inner As Drawing2D.GraphicsPath = RoundedRect(New RectangleF(2.5F, 2.5F, b.Width - 6, b.Height - 6), Math.Max(1, r - 2))
                  g.DrawPath(pen, inner)
               End Using
            End Using
         End If
      End Using
      g.SmoothingMode = Drawing2D.SmoothingMode.Default

      ' caption exactly as set (no ellipsis): wraps like a standard button, honours TextAlign / Padding
      Dim textRect As Rectangle = Rectangle.FromLTRB(b.Padding.Left + Dp(b, 4), b.Padding.Top + 1,
                                                     b.Width - b.Padding.Right - Dp(b, 4), b.Height - b.Padding.Bottom - 1)
      TextRenderer.DrawText(g, b.Text, b.Font, textRect, If(b.Enabled, b.ForeColor, Current.TextDim), TextFlags(b))
   End Sub

   Private Function TextFlags(b As Button) As TextFormatFlags
      Dim f As TextFormatFlags = TextFormatFlags.WordBreak
      If Not b.UseMnemonic Then f = f Or TextFormatFlags.NoPrefix
      Select Case b.TextAlign
         Case ContentAlignment.TopLeft, ContentAlignment.MiddleLeft, ContentAlignment.BottomLeft : f = f Or TextFormatFlags.Left
         Case ContentAlignment.TopRight, ContentAlignment.MiddleRight, ContentAlignment.BottomRight : f = f Or TextFormatFlags.Right
         Case Else : f = f Or TextFormatFlags.HorizontalCenter
      End Select
      Select Case b.TextAlign
         Case ContentAlignment.TopLeft, ContentAlignment.TopCenter, ContentAlignment.TopRight : f = f Or TextFormatFlags.Top
         Case ContentAlignment.BottomLeft, ContentAlignment.BottomCenter, ContentAlignment.BottomRight : f = f Or TextFormatFlags.Bottom
         Case Else : f = f Or TextFormatFlags.VerticalCenter
      End Select
      Return f
   End Function

   Private Function RoundedRect(rc As RectangleF, radius As Integer) As Drawing2D.GraphicsPath
      Dim path As New Drawing2D.GraphicsPath()
      Dim d As Single = radius * 2.0F
      If d <= 0 Then
         path.AddRectangle(rc)
         Return path
      End If
      path.AddArc(rc.X, rc.Y, d, d, 180, 90)
      path.AddArc(rc.Right - d, rc.Y, d, d, 270, 90)
      path.AddArc(rc.Right - d, rc.Bottom - d, d, d, 0, 90)
      path.AddArc(rc.X, rc.Bottom - d, d, d, 90, 90)
      path.CloseFigure()
      Return path
   End Function

#End Region

#Region "Navigation buttons (sidebar)"

   Private ReadOnly navGlyphs As New Dictionary(Of Button, String)
   Private ReadOnly selectedNav As New HashSet(Of Button)
   Private Const GlyphFlags As TextFormatFlags = TextFormatFlags.NoPrefix Or TextFormatFlags.HorizontalCenter Or
                                                 TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPadding

   '-----------------------------------------------------------------------------------------------
   ' StyleNavButton: a sidebar item: icon (Segoe Fluent Icons code point) + left-aligned text;
   ' the selected item (SetNavSelected) gets a soft accent background and an accent bar on the left.
   Public Sub StyleNavButton(b As Button, glyph As String)
      navGlyphs(b) = glyph
      b.FlatStyle = FlatStyle.Flat
      b.FlatAppearance.BorderSize = 0
      b.UseVisualStyleBackColor = False
      b.TextAlign = ContentAlignment.MiddleLeft
      b.Padding = New Padding(Dp(b, 34), 0, 0, 0)
      b.Font = UiFont(9.75F)
      b.Cursor = Cursors.Hand
      RemoveHandler b.Paint, AddressOf NavButton_Paint
      AddHandler b.Paint, AddressOf NavButton_Paint
      ColorNavButton(b)
   End Sub

   Public Sub SetNavSelected(b As Button, selected As Boolean)
      If selected Then selectedNav.Add(b) Else selectedNav.Remove(b)
      ColorNavButton(b)
   End Sub

   Private Sub ColorNavButton(b As Button)
      Dim p As Palette = Current
      Dim sel As Boolean = selectedNav.Contains(b)
      b.BackColor = If(sel, p.AccentSoft, p.Sidebar)
      b.ForeColor = If(sel, p.Text, p.TextDim)
      b.FlatAppearance.MouseOverBackColor = If(sel, p.AccentSoft, p.Hover)
      b.FlatAppearance.MouseDownBackColor = p.AccentSoft
      b.Invalidate()
   End Sub

   ' icon + accent bar, painted over the flat button
   Private Sub NavButton_Paint(sender As Object, e As PaintEventArgs)
      Dim b As Button = DirectCast(sender, Button)
      Dim p As Palette = Current
      Dim sel As Boolean = selectedNav.Contains(b)
      If sel Then
         Using br As New SolidBrush(p.Accent)
            e.Graphics.FillRectangle(br, 0, Dp(b, 9), Dp(b, 3), Math.Max(0, b.Height - Dp(b, 18)))
         End Using
      End If
      Dim glyph As String = Nothing
      If navGlyphs.TryGetValue(b, glyph) Then
         TextRenderer.DrawText(e.Graphics, glyph, IconFont(11), New Rectangle(Dp(b, 10), 0, Dp(b, 20), b.Height),
                               If(sel, p.Accent, p.TextDim), GlyphFlags)
      End If
   End Sub

#End Region

#Region "Tiles (check boxes as toggle buttons)"

   Private ReadOnly dimTiles As New HashSet(Of CheckBox)

   '-----------------------------------------------------------------------------------------------
   ' StyleTile: a check box drawn as a tile: outlined when unchecked, filled with the accent when
   ' checked. dimmed = secondary text (e.g. a drive letter that is not in use).
   Public Sub StyleTile(cb As CheckBox, Optional dimmed As Boolean = False)
      If dimmed Then
         If dimTiles.Add(cb) Then AddHandler cb.Disposed, Sub() dimTiles.Remove(cb)
      Else
         dimTiles.Remove(cb)
      End If
      cb.Appearance = Appearance.Button
      cb.FlatStyle = FlatStyle.Flat
      cb.UseVisualStyleBackColor = False
      cb.TextAlign = ContentAlignment.MiddleCenter
      cb.AutoEllipsis = True
      cb.Cursor = Cursors.Hand
      cb.Font = UiFont(9.5F)
      RemoveHandler cb.CheckedChanged, AddressOf Tile_CheckedChanged
      AddHandler cb.CheckedChanged, AddressOf Tile_CheckedChanged
      ColorTile(cb)
   End Sub

   Private Sub Tile_CheckedChanged(sender As Object, e As EventArgs)
      ColorTile(DirectCast(sender, CheckBox))
   End Sub

   Private Sub ColorTile(cb As CheckBox)
      Dim p As Palette = Current
      Dim isOn As Boolean = cb.Checked
      cb.BackColor = p.Surface
      cb.ForeColor = If(isOn, p.OnAccent, If(dimTiles.Contains(cb), p.TextDim, p.Text))
      cb.FlatAppearance.BorderSize = 1
      cb.FlatAppearance.BorderColor = If(isOn, p.Accent, p.Border)
      cb.FlatAppearance.CheckedBackColor = p.Accent
      cb.FlatAppearance.MouseOverBackColor = If(isOn, p.AccentHover, p.Hover)
      cb.FlatAppearance.MouseDownBackColor = If(isOn, p.Accent, p.Border)
   End Sub

#End Region

#Region "Cards (informational labels)"

   Private ReadOnly cardKinds As New Dictionary(Of Label, CardKind)
   Private Const GlyphInfo As String = ChrW(&HE946)
   Private Const GlyphWarning As String = ChrW(&HE7BA)

   '-----------------------------------------------------------------------------------------------
   ' StyleCard: a label drawn as a small rounded card: coloured edge + icon on the left, the text
   ' (as set, may have several lines) on the right. AutoSize labels grow to fit the card.
   ' Call again with another kind to change it (e.g. Info -> Warning).
   Public Sub StyleCard(lbl As Label, Optional kind As CardKind = CardKind.Info)
      If Not cardKinds.ContainsKey(lbl) Then
         AddHandler lbl.Paint, AddressOf Card_Paint
         AddHandler lbl.Disposed, Sub() cardKinds.Remove(lbl)
      End If
      cardKinds(lbl) = kind
      lbl.Font = UiFont(9)
      lbl.Padding = New Padding(Dp(lbl, 36), Dp(lbl, 8), Dp(lbl, 12), Dp(lbl, 8))
      lbl.TextAlign = ContentAlignment.MiddleLeft
      lbl.Invalidate()
   End Sub

   Private Sub Card_Paint(sender As Object, e As PaintEventArgs)
      Dim lbl As Label = DirectCast(sender, Label)
      Dim p As Palette = Current
      Dim g As Graphics = e.Graphics
      Dim isWarning As Boolean = cardKinds(lbl) = CardKind.Warning
      Dim tone As Color = If(isWarning, p.Warning, p.Accent)
      Dim r As Integer = Dp(lbl, 6)

      g.Clear(If(lbl.Parent IsNot Nothing, lbl.Parent.BackColor, p.Window))
      g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
      Using path As Drawing2D.GraphicsPath = RoundedRect(New RectangleF(0, 0, lbl.Width - 1, lbl.Height - 1), r)
         Using br As New SolidBrush(p.Surface)
            g.FillPath(br, path)
         End Using
         ' coloured edge on the left, clipped to the card's shape
         Dim oldClip As Region = g.Clip
         g.SetClip(path, Drawing2D.CombineMode.Intersect)
         Using br As New SolidBrush(tone)
            g.FillRectangle(br, 0, 0, Dp(lbl, 4), lbl.Height)
         End Using
         g.Clip = oldClip
         Using pen As New Pen(Color.FromArgb(If(p.IsDark, 110, 140), tone), 1)
            g.DrawPath(pen, path)
         End Using
      End Using
      g.SmoothingMode = Drawing2D.SmoothingMode.Default

      TextRenderer.DrawText(g, If(isWarning, GlyphWarning, GlyphInfo), IconFont(12),
                            New Rectangle(Dp(lbl, 10), 0, Dp(lbl, 20), lbl.Height), tone, GlyphFlags)
      Dim textRect As Rectangle = Rectangle.FromLTRB(lbl.Padding.Left, lbl.Padding.Top,
                                                     lbl.Width - lbl.Padding.Right, lbl.Height - lbl.Padding.Bottom)
      TextRenderer.DrawText(g, lbl.Text, lbl.Font, textRect, p.Text,
                            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix)
   End Sub

#End Region

#Region "Menus"

   '-----------------------------------------------------------------------------------------------
   ' StyleMenu: context menu / menu strip in the palette's colours
   Public Sub StyleMenu(m As ToolStrip)
      m.Renderer = New SkinMenuRenderer()
      m.BackColor = Current.Surface
      m.ForeColor = Current.Text
      m.Font = UiFont(9)
   End Sub

   Private NotInheritable Class SkinMenuRenderer
      Inherits ToolStripProfessionalRenderer

      Public Sub New()
         MyBase.New(New SkinColorTable())
         RoundedEdges = False
      End Sub

      Protected Overrides Sub OnRenderItemText(e As ToolStripItemTextRenderEventArgs)
         e.TextColor = If(e.Item.Enabled, Current.Text, Current.TextDim)
         MyBase.OnRenderItemText(e)
      End Sub

      Protected Overrides Sub OnRenderArrow(e As ToolStripArrowRenderEventArgs)
         e.ArrowColor = Current.TextDim
         MyBase.OnRenderArrow(e)
      End Sub
   End Class

   Private NotInheritable Class SkinColorTable
      Inherits ProfessionalColorTable

      Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
         Get
            Return Current.Surface
         End Get
      End Property
      Public Overrides ReadOnly Property ImageMarginGradientBegin As Color
         Get
            Return Current.Surface
         End Get
      End Property
      Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color
         Get
            Return Current.Surface
         End Get
      End Property
      Public Overrides ReadOnly Property ImageMarginGradientEnd As Color
         Get
            Return Current.Surface
         End Get
      End Property
      Public Overrides ReadOnly Property MenuBorder As Color
         Get
            Return Current.Border
         End Get
      End Property
      Public Overrides ReadOnly Property MenuItemBorder As Color
         Get
            Return Current.Hover
         End Get
      End Property
      Public Overrides ReadOnly Property MenuItemSelected As Color
         Get
            Return Current.Hover
         End Get
      End Property
      Public Overrides ReadOnly Property MenuItemSelectedGradientBegin As Color
         Get
            Return Current.Hover
         End Get
      End Property
      Public Overrides ReadOnly Property MenuItemSelectedGradientEnd As Color
         Get
            Return Current.Hover
         End Get
      End Property
      Public Overrides ReadOnly Property SeparatorDark As Color
         Get
            Return Current.Border
         End Get
      End Property
      Public Overrides ReadOnly Property SeparatorLight As Color
         Get
            Return Current.Border
         End Get
      End Property
      Public Overrides ReadOnly Property CheckBackground As Color
         Get
            Return Current.AccentSoft
         End Get
      End Property
      Public Overrides ReadOnly Property CheckSelectedBackground As Color
         Get
            Return Current.AccentSoft
         End Get
      End Property
   End Class

#End Region

End Module
