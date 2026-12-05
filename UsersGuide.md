# SysLock: User's Guide

> SysLock is **in progress**: Hide Drives works, Lock / Unlock is planned.



## Hide Drives

Hides drive letters from File Explorer (the drives still exist and programs can still use them).

1. Click **Show/Hide Drives** in the left sidebar.
2. Choose who the setting is for: **Current User** or **All Users**.
3. Check the tiles of the drives to hide (a checked tile is hidden), uncheck the ones to show.
   Letters without a drive are dimmed; hover over a tile to see the drive's details.
   Right-click for **Refresh**, **Select all**, **Select none** and **Invert selection**.
4. Click **Show/Hide** to save.
5. **Restart the PC** (or sign out and in again) for File Explorer to apply the change.

> **Run SysLock as administrator** to make changes. Windows lets normal programs only *read* this setting,
> for the current user too. The card at the bottom of the page says whether SysLock can make changes.

> **All Users** changes the setting for every account on the PC.
> If a standard user approves the administrator prompt with another account's password,
> **Current User** means that administrator account.



## Downloads & Runtimes

|Folder|Target Framework|Architecture|Required Runtime|
|-|-|-|-|
|`net4.8 x64`|.NET Framework 4.8|64-bit|[.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48) (included in Windows 10 1903+ and Windows 11)|
|`net4.8 x86`|.NET Framework 4.8|32-bit|[.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48) (included in Windows 10 1903+ and Windows 11)|
|`net8.0 x64`|.NET 8.0|64-bit|[.NET 8.0 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/8.0)|
|`net8.0 x86`|.NET 8.0|32-bit|[.NET 8.0 Desktop Runtime (x86)](https://dotnet.microsoft.com/download/dotnet/8.0)|
|`net10.0 x64`|.NET 10.0|64-bit|[.NET 10.0 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0)|
|`net10.0 x86`|.NET 10.0|32-bit|[.NET 10.0 Desktop Runtime (x86)](https://dotnet.microsoft.com/download/dotnet/10.0)|

> For .NET 8.0 / 10.0 the plain ".NET Runtime" is not enough; SysLock needs the **Desktop** Runtime.
