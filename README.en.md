# Fence Alternative VB

> **VB.NET version** of Fence Alternative, converted from the C# version (`fence-alternative` folder) on 16 Nov 2026.
> Development continues here only. Features and behaviour are the same; the names differ so the two versions don't get
> mixed up: `FenceAlternativeVB.exe`, data in `%AppData%\FenceAlternativeVB`, `FenceAlternativeVB` entry for starting with
> Windows and for the desktop menu. **Do not use them together**: if the C# version is running, this one does not start.
> Before switching, close the C# version and turn off its start with Windows. Fences and snapshots of the C# version can be
> brought over by copying the files from `%AppData%\FenceAlternative` to `%AppData%\FenceAlternativeVB` (with both closed).

*Italiano: vedi [README.md](README.md).*

Fences on the Windows desktop to group icons, in the style of Fences.
Each fence **draws** the files it contains, with vertical scrolling; the original files stay on the desktop
but are hidden (Windows "hidden" attribute).

## Requirements

- Windows 10 (1803 or later) or Windows 11, 64-bit.
- .NET 8 Desktop Runtime (already present if the .NET 8 SDK is installed), or the "self-contained" build (see below).
- File Explorer's **View → Hidden items** must be off, otherwise icons in fences stay visible on the desktop too.
  If it is on at startup, the program asks whether to turn it off and, in the same window, whether to turn it back on at exit.

## Start

Run `release\FenceAlternativeVB.exe`. An icon appears next to the clock. On first start the program turns off
"Auto arrange icons" and "Align icons to grid" on the desktop, which is needed to place icons.

## Usage

| Action | How |
|---|---|
| New fence | Tray icon menu → **New fence**, or right-click a fence title |
| Put files in a fence | Drag them onto it, from the desktop or a folder (same drive: moved to the desktop; other drive: copied; Ctrl = copy, Shift = move) |
| Move between fences or reorder | Drag them to the desired spot |
| Take them out | Drag them onto the desktop, or right-click → **Remove from fence** |
| Open | Double-click or Enter |
| Windows menu (Open with, Send to, Properties…) | Right-click an icon |
| Change the displayed name | F2, or right-click → **Rename** (the real file keeps its name; **Restore original name** to undo) |
| Delete (to the Recycle Bin) | Del |
| Copy / Cut | Ctrl+C / Ctrl+X |
| Multiple selection | Ctrl+click, Shift+click, selection rectangle, Ctrl+A |
| Scroll | Mouse wheel or the bar on the right |
| Move / resize a fence | Drag the title / the edges |
| Rename a fence | Double-click the title |
| Colors, opacity, sort by name, delete | Right-click the title |
| Hide everything | Double-click an empty spot of the desktop, or double-click the tray icon |
| Keep a fence visible when hiding | Right-click the title → **Stay visible when hiding** (a pin appears in the title) |
| Freeze a fence's contents | Right-click the title → **Freeze contents** (a padlock appears in the title) |
| Lock a fence's position or size | Right-click the title → **Lock position** / **Lock size** |
| Fence for new files | Right-click the title → **Receive new desktop files** (or in **Settings**) |
| Custom icon | Right-click one or more icons → **Change icon…** / **Use an image as icon…** / **Restore original icon** |

Loose desktop icons that end up under a fence are moved to a free spot.

### Displayed names

**Rename** (also F2 and the Windows menu "Rename") only changes the name shown in the fence: the file keeps its name.
Leave the field empty or use **Restore original name** to go back. The name follows the file across fences and renames,
is part of snapshots and is used by "Sort by name". Use File Explorer to rename the real file.

### Fence for new files

One fence can automatically receive new files and folders that appear on the desktop while the program runs
(saved by a program, copied/moved from File Explorer, finished downloads): **Receive new desktop files** in the title menu
or in **Settings** (a tray with an arrow appears in its title, faded if the fence is frozen). Temporary, hidden and system files, simple renames and files replaced by a save are excluded.
Public desktop shortcuts are included only if public desktop access was granted. If the fence is frozen, new files stay on the desktop.

### Frozen contents

With **Freeze contents** icons can no longer be added, removed, reordered, renamed or deleted in that fence
(drag and drop, Del, F2, Ctrl+X, sort, "Remove from fence"; **Delete**, **Rename** and **Cut** are removed from the
Windows menu), and the fence cannot be deleted. Opening, copying and the rest of the menu still work.
Freezing also turns on **Lock position** and **Lock size** (each can still be turned off); unfreezing restores them
as they were before, unless you changed them meanwhile. **Lock fences** in the program menu locks all fences at once. Changes made from File Explorer or other programs cannot be prevented.

### Custom icons

Icons in a fence can show a different image: **Change icon…** opens the Windows icon picker (`.ico`, `.exe`, `.dll`),
**Use an image as icon…** accepts `.png`, `.jpg`, `.bmp`, `.gif`, `.ico`. With several icons selected the same image
applies to all. The image is copied to the `Icone` folder in the data folder. The real file is **not modified**: the image
is shown only inside fences. It follows the file across fences and renames, and is part of snapshots.

### Public desktop icons

Public desktop icons (`C:\Users\Public\Desktop`) belong to every user of the PC. To put them in fences a permission
is granted **once**: menu → **Allow fences for the public desktop…** (Windows asks for administrator confirmation).
Click the same (checked) item again to turn it off: public icons go back to the desktop and the permission is removed.

### On exit

When you exit from the program menu, the originals become visible again and are laid out in each fence's area,
so the desktop stays tidy while the program is closed. They are hidden again at the next start.

### Snapshots

The layout is saved automatically on every change. **Save snapshot…**, **Restore snapshot** and **Manage snapshots…**
let you save and restore named layouts, export and import them.
**Automatic saves:** when the layout stops changing for a while (30 seconds, adjustable in **Settings**), the program
saves an "Automatic save" snapshot with date and time. It keeps a fixed number of them (20, adjustable from 1 to 200)
and deletes the oldest. An identical layout is not saved again. Restore them from **Restore snapshot → Automatic saves**
or **Manage snapshots…** ("Type" column). They are stored in `Istantanee\Automatiche`; the limit never affects named snapshots.
**Desktop image:** every snapshot (automatic ones too) also saves a `.jpg` image of the desktop (all monitors) with the
same name. The program tries to capture only the desktop (wallpaper, icons, fences, without open windows) and falls back
to a full screenshot. **Manage snapshots…** shows a preview of the selected snapshot; **Open image** (or double-click)
opens it full size. The image is deleted, exported and imported together with the snapshot.

### Language

The interface is available in **Italian** and **English**: menu → **Language**, or in **Settings**.
**Automatic** uses the Windows language (English if not available). Italian is built in; English is the file
`Lingue\en.json` next to the program. To add a language, put a `code.json` file in the `Lingue` folder; see `Lingue\LEGGIMI.txt`.

### Desktop right-click menu

Right-click an empty spot of the desktop → **Fence Alternative VB**: **New fence** (created where you right-clicked),
**Settings…**, **About…**, **Manage snapshots…**, **Save snapshot…**. On Windows 11 it is in the classic menu
(**Show more options** or Shift+right-click). If the program is not running it starts and runs the command.
It can be turned off in **Settings**.

### About

Menu → **About…** shows version, build date, .NET runtime and data folder. The program icon is
`src\FenceAlternativeVB\app.ico`, regenerated with `python tools\genera-icona.py` (requires Pillow).

### Always show the tray icon

Menu → **Always show icon next to the clock** (or the checkbox in **Settings**). On Windows 11 the program sets it
itself and re-applies it at every start while the option is on; on Windows 10, or if Windows does not allow it,
the taskbar settings open so you can turn it on manually.

### Start with Windows

Menu → **Start with Windows** (or the checkbox in **Settings**). It uses the "FenceAlternativeVB" value in
`HKCU\Software\Microsoft\Windows\CurrentVersion\Run`; the path is updated if the program is moved.

### Data

Normally `%AppData%\FenceAlternativeVB\` (menu → **Open the data folder**): `stato.json`, `Istantanee\*.json`, `Icone\*.png`, `Lingue\`, `registro.log`.
With **Data folder inside the program folder** (in **Settings**) the data is in `Dati\` next to `FenceAlternativeVB.exe`
(portable mode); changing the option moves the files, and if the destination already has data you choose which to keep
(the other is kept in a `Backup yyyymmdd-hhmmss` subfolder). Not possible in protected folders such as Program Files
(folder and file names are kept in Italian for compatibility; the diagnostic log is in Italian).

## Build

```
build.cmd             small exe that requires the .NET 8 Desktop Runtime
build.cmd autonomo    single exe that also works without .NET installed
```

## Troubleshooting

- **The program closed unexpectedly and some desktop icons are missing**: restart it, you'll find them in the fences.
- **All icons disappeared**: right-click the desktop → View → **Show desktop icons**.
- See `registro.log` for details.
