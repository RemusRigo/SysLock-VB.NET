'--------------------------------------------------------------------------------------------------
' OSVersion class
'    © 2026 Remus Rigo
'       v1.3 2026-12-06
'--------------------------------------------------------------------------------------------------
' The real Windows version (RtlGetVersion is not affected by compatibility mode / manifests).
' For every Windows (XP, Vista, 7, 8, 8.1, 10, 11):
'    IsWindows##(...)         exactly this version (= IsAtLeastWindows## AndAlso IsAtMostWindows##)
'    IsAtLeastWindows##(...)  this version or newer
'    IsAtMostWindows##(...)   this version or older
' Optional argument (all three): a service pack (XP, Vista, 7) or a release (10, 11):
'    IsWindows10("22H2")           exactly Windows 10 22H2
'    IsAtLeastWindows7(1)          Windows 7 SP1 or newer
'    IsAtMostWindows7(0)           Windows 7 without service pack, or older
'    IsAtLeastWindows10("1809")    Windows 10 1809 or newer (Windows 11 included)
'    IsAtMostWindows10("1809")     Windows 10 up to 1809, or older
' Server versions share the numbers of their client version (e.g. Server 2008 R2 = Windows 7).
' For tables of requirements: IsAtLeast(WindowsVersion.Windows10_1809)
'--------------------------------------------------------------------------------------------------

Imports System.Runtime.InteropServices
Imports SysLock.API

Public NotInheritable Class OSVersion

   Private Sub New()          ' only Shared members: OSVersion.IsAtLeastWindows10(), ...
   End Sub

#Region "Version"

   Private Shared Function QueryVersion() As RTL_OSVERSIONINFOEX
      Dim v As New RTL_OSVERSIONINFOEX()
      v.dwOSVersionInfoSize = CUInt(Marshal.SizeOf(v))
      RtlGetVersion(v)
      Return v
   End Function

   Private Shared ReadOnly ver As RTL_OSVERSIONINFOEX = QueryVersion()

   Public Shared ReadOnly Property Major As Integer
      Get
         Return CInt(ver.dwMajorVersion)
      End Get
   End Property

   Public Shared ReadOnly Property Minor As Integer
      Get
         Return CInt(ver.dwMinorVersion)
      End Get
   End Property

   Public Shared ReadOnly Property Build As Integer
      Get
         Return CInt(ver.dwBuildNumber)
      End Get
   End Property

   Public Shared ReadOnly Property ServicePack As String
      Get
         Return ver.szCSDVersion
      End Get
   End Property

   Public Shared ReadOnly Property ServicePackMajor As Integer
      Get
         Return ver.wServicePackMajor
      End Get
   End Property

   ' Version: the running Windows as major.minor.build (e.g. 10.0.26100)
   Public Shared ReadOnly Property Version As Version
      Get
         Return New Version(Major, Minor, Build)
      End Get
   End Property

#End Region

#Region "Helpers"

   ' first version (major.minor.build) of each Windows; the next one is where it ends
   Private Shared ReadOnly vXP As New Version(5, 1, 0)          ' 5.1 (5.2 = XP x64 / Server 2003)
   Private Shared ReadOnly vVista As New Version(6, 0, 0)
   Private Shared ReadOnly v7 As New Version(6, 1, 0)
   Private Shared ReadOnly v8 As New Version(6, 2, 0)
   Private Shared ReadOnly v81 As New Version(6, 3, 0)
   Private Shared ReadOnly v10 As New Version(10, 0, 0)
   Private Shared ReadOnly v11 As New Version(10, 0, 22000)
   Private Shared ReadOnly vNext As New Version(11, 0, 0)       ' after Windows 11 (unknown yet)

   ' releases: name and first build, oldest first
   Private Shared ReadOnly releases10 As (Name As String, Build As Integer)() = {
      ("1507", 10240), ("1511", 10586), ("1607", 14393), ("1703", 15063), ("1709", 16299),
      ("1803", 17134), ("1809", 17763), ("1903", 18362), ("1909", 18363), ("2004", 19041),
      ("20H2", 19042), ("21H1", 19043), ("21H2", 19044), ("22H2", 19045)}

   Private Shared ReadOnly releases11 As (Name As String, Build As Integer)() = {
      ("21H2", 22000), ("22H2", 22621), ("23H2", 22631), ("24H2", 26100), ("25H2", 26200)}

   ' AtLeastServicePack: a newer Windows, or this one (from .. to) with at least the service pack
   Private Shared Function AtLeastServicePack(from As Version, [to] As Version, servicePack As Integer) As Boolean
      Return Version >= [to] OrElse (Version >= from AndAlso ServicePackMajor >= servicePack)
   End Function

   ' AtMostServicePack: an older Windows, or this one with at most the service pack (-1: any)
   Private Shared Function AtMostServicePack(from As Version, [to] As Version, servicePack As Integer) As Boolean
      If servicePack < 0 Then Return Version < [to]
      Return Version < from OrElse (Version < [to] AndAlso ServicePackMajor <= servicePack)
   End Function

   ' ReleaseIndex: position of a release in the list; unknown -> ArgumentException
   Private Shared Function ReleaseIndex(releases As (Name As String, Build As Integer)(), release As String, windowsName As String) As Integer
      For i As Integer = 0 To releases.Length - 1
         If String.Equals(releases(i).Name, release, StringComparison.OrdinalIgnoreCase) Then Return i
      Next
      Throw New ArgumentException($"Unknown {windowsName} release: {release}", NameOf(release))
   End Function

   ' AtLeastRelease: from the release's first build on (no release: from the start of this Windows)
   Private Shared Function AtLeastRelease(from As Version, releases As (Name As String, Build As Integer)(), release As String, windowsName As String) As Boolean
      If String.IsNullOrEmpty(release) Then Return Version >= from
      Dim r = releases(ReleaseIndex(releases, release, windowsName))
      Return Version >= New Version(from.Major, from.Minor, r.Build)
   End Function

   ' AtMostRelease: up to the release (before the next release; the last one: before the next Windows)
   Private Shared Function AtMostRelease(from As Version, [to] As Version, releases As (Name As String, Build As Integer)(), release As String, windowsName As String) As Boolean
      If String.IsNullOrEmpty(release) Then Return Version < [to]
      Dim i As Integer = ReleaseIndex(releases, release, windowsName)
      If i = releases.Length - 1 Then Return Version < [to]
      Return Version < New Version(from.Major, from.Minor, releases(i + 1).Build)
   End Function

#End Region

#Region "Windows XP: 5.1"

   ' servicePack: 0 = any (at least) / -1 = any (at most)
   ' IsWindowsXP: exactly this Windows (servicePack: -1 = any, otherwise exactly that service pack)
   Public Shared Function IsWindowsXP(Optional servicePack As Integer = -1) As Boolean
      Return IsAtLeastWindowsXP(Math.Max(servicePack, 0)) AndAlso IsAtMostWindowsXP(servicePack)
   End Function

   Public Shared Function IsAtLeastWindowsXP(Optional servicePack As Integer = 0) As Boolean
      Return AtLeastServicePack(vXP, vVista, servicePack)
   End Function

   Public Shared Function IsAtMostWindowsXP(Optional servicePack As Integer = -1) As Boolean
      Return AtMostServicePack(vXP, vVista, servicePack)
   End Function

#End Region

#Region "Windows Vista: 6.0"

   ' IsWindowsVista: exactly this Windows (servicePack: -1 = any, otherwise exactly that service pack)
   Public Shared Function IsWindowsVista(Optional servicePack As Integer = -1) As Boolean
      Return IsAtLeastWindowsVista(Math.Max(servicePack, 0)) AndAlso IsAtMostWindowsVista(servicePack)
   End Function

   Public Shared Function IsAtLeastWindowsVista(Optional servicePack As Integer = 0) As Boolean
      Return AtLeastServicePack(vVista, v7, servicePack)
   End Function

   Public Shared Function IsAtMostWindowsVista(Optional servicePack As Integer = -1) As Boolean
      Return AtMostServicePack(vVista, v7, servicePack)
   End Function

#End Region

#Region "Windows 7: 6.1"

   ' IsWindows7: exactly this Windows (servicePack: -1 = any, otherwise exactly that service pack)
   Public Shared Function IsWindows7(Optional servicePack As Integer = -1) As Boolean
      Return IsAtLeastWindows7(Math.Max(servicePack, 0)) AndAlso IsAtMostWindows7(servicePack)
   End Function

   Public Shared Function IsAtLeastWindows7(Optional servicePack As Integer = 0) As Boolean
      Return AtLeastServicePack(v7, v8, servicePack)
   End Function

   Public Shared Function IsAtMostWindows7(Optional servicePack As Integer = -1) As Boolean
      Return AtMostServicePack(v7, v8, servicePack)
   End Function

#End Region

#Region "Windows 8: 6.2 (no service packs or releases)"

   ' IsWindows8: exactly this Windows
   Public Shared Function IsWindows8() As Boolean
      Return IsAtLeastWindows8() AndAlso IsAtMostWindows8()
   End Function

   Public Shared Function IsAtLeastWindows8() As Boolean
      Return Version >= v8
   End Function

   Public Shared Function IsAtMostWindows8() As Boolean
      Return Version < v81
   End Function

#End Region

#Region "Windows 8.1: 6.3 (no service packs or releases)"

   ' IsWindows81: exactly this Windows
   Public Shared Function IsWindows81() As Boolean
      Return IsAtLeastWindows81() AndAlso IsAtMostWindows81()
   End Function

   Public Shared Function IsAtLeastWindows81() As Boolean
      Return Version >= v81
   End Function

   Public Shared Function IsAtMostWindows81() As Boolean
      Return Version < v10
   End Function

#End Region

#Region "Windows 10: 10.0.10240 - 10.0.21999"

   ' release: "1507" ... "22H2"
   ' IsWindows10: exactly this Windows (release: Nothing = any, otherwise exactly that release)
   Public Shared Function IsWindows10(Optional release As String = Nothing) As Boolean
      Return IsAtLeastWindows10(release) AndAlso IsAtMostWindows10(release)
   End Function

   Public Shared Function IsAtLeastWindows10(Optional release As String = Nothing) As Boolean
      Return AtLeastRelease(v10, releases10, release, "Windows 10")
   End Function

   Public Shared Function IsAtMostWindows10(Optional release As String = Nothing) As Boolean
      Return AtMostRelease(v10, v11, releases10, release, "Windows 10")
   End Function

#End Region

#Region "Windows 11: 10.0.22000 and later"

   ' release: "21H2" ... "25H2"
   ' IsWindows11: exactly this Windows (release: Nothing = any, otherwise exactly that release)
   Public Shared Function IsWindows11(Optional release As String = Nothing) As Boolean
      Return IsAtLeastWindows11(release) AndAlso IsAtMostWindows11(release)
   End Function

   Public Shared Function IsAtLeastWindows11(Optional release As String = Nothing) As Boolean
      Return AtLeastRelease(v11, releases11, release, "Windows 11")
   End Function

   Public Shared Function IsAtMostWindows11(Optional release As String = Nothing) As Boolean
      Return AtMostRelease(v11, vNext, releases11, release, "Windows 11")
   End Function

#End Region

#Region "Requirements (tables)"

   '-----------------------------------------------------------------------------------------------
   ' IsAtLeast: for a minimum requirement stored as a value, e.g. in frmRestrictions' list
   Public Shared Function IsAtLeast(min As WindowsVersion) As Boolean
      Select Case min
         Case WindowsVersion.WindowsXP : Return IsAtLeastWindowsXP()
         Case WindowsVersion.WindowsVista : Return IsAtLeastWindowsVista()
         Case WindowsVersion.Windows7 : Return IsAtLeastWindows7()
         Case WindowsVersion.Windows8 : Return IsAtLeastWindows8()
         Case WindowsVersion.Windows81 : Return IsAtLeastWindows81()
         Case WindowsVersion.Windows10 : Return IsAtLeastWindows10()
         Case WindowsVersion.Windows10_1607 : Return IsAtLeastWindows10("1607")
         Case WindowsVersion.Windows10_1809 : Return IsAtLeastWindows10("1809")
         Case WindowsVersion.Windows10_2004 : Return IsAtLeastWindows10("2004")
         Case WindowsVersion.Windows11 : Return IsAtLeastWindows11()
         Case WindowsVersion.Windows11_22H2 : Return IsAtLeastWindows11("22H2")
         Case WindowsVersion.Windows11_23H2 : Return IsAtLeastWindows11("23H2")
         Case WindowsVersion.Windows11_24H2 : Return IsAtLeastWindows11("24H2")
         Case WindowsVersion.Windows11_25H2 : Return IsAtLeastWindows11("25H2")
         Case Else : Return True                                ' Any
      End Select
   End Function

   ' DisplayName: "Windows 10 1607", "Windows 11 24H2"... for messages and tooltips
   Public Shared Function DisplayName(v As WindowsVersion) As String
      Select Case v
         Case WindowsVersion.Any : Return "any Windows"
         Case WindowsVersion.WindowsXP : Return "Windows XP"
         Case WindowsVersion.WindowsVista : Return "Windows Vista"
         Case WindowsVersion.Windows81 : Return "Windows 8.1"
         Case Else : Return v.ToString().Replace("Windows", "Windows ").Replace("_", " ")
      End Select
   End Function

#End Region

End Class

'--------------------------------------------------------------------------------------------------
' WindowsVersion: minimum requirements stored as values (see OSVersion.IsAtLeast)
Public Enum WindowsVersion
   Any
   WindowsXP
   WindowsVista
   Windows7
   Windows8
   Windows81
   Windows10
   Windows10_1607
   Windows10_1809
   Windows10_2004
   Windows11
   Windows11_22H2
   Windows11_23H2
   Windows11_24H2
   Windows11_25H2
End Enum
