# Fence Alternative VB

*Italiano: vedi [README.md](README.md).*

![Screenshot](Documentazione/schermate/desktop.png)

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
| New fence | Tray icon menu → **New fence** → **Desktop icons**, **Links** or **Folder…** (see below), or right-click a fence title, or draw a rectangle on the desktop holding the right mouse button (choose the kind on release; Esc cancels; can be turned off in **Settings**) |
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

### Fonts

In **Configure fence** (and, for new fences, in **Settings → Fences**) the **Title font** and **Icon name font** buttons open
the Windows "Font" dialog: family, size (title 7–20 pt, names 7–16), bold, italic, underline, strikeout. The title bar grows
with the font.

**Fitted size:** in **Configure fence** (and, for new fences, in **Settings → Fences**) **Width fitted to the icons** makes the
width a whole number of columns, **Height fitted to the icons** makes the height exactly the rows of icons, with no empty
space below the last row. With a fitted height the fence grows or shrinks by itself when items are added or removed, up to the
screen height (then it scrolls).

### Links fences

Since version 0.5 there are two kinds of fence, chosen when creating it (**New fence** → **Desktop icons** or **Links**;
the kind cannot be changed later):

- **Desktop icons**: the fence described so far; its files stay on the desktop, hidden while they are in the fence.
- **Links**: holds only **references** to files and folders anywhere (other drives, network folders, Start menu…),
  with nothing on the desktop. A small shortcut arrow is shown in the title.

In a links fence:

- dragging files or folders in only adds a reference: nothing is moved, copied or hidden. `.lnk`/`.url` shortcuts
  instead become program entries (in `collegamenti.json`: target, arguments, working folder, window and icon), editable with
  **Edit link…**, so they keep working if the original (e.g. the one on the desktop) is deleted. Shortcuts that do not point
  to a file (Store apps, Control Panel, some installers) are saved whole: only their name and icon can be changed. Like
  programs, these entries cannot be dragged out of the fence. Copies in the `Collegamenti` folder made by versions up to
  0.7 are converted automatically;
- an icon dragged from the desktop stays on the desktop; the same item can be in several links fences;
- **Del** and **Remove from fence** only remove the reference: the real file is not touched. **Delete**, **Rename** and **Cut**
  are removed from the Windows menu;
- dragging an item out (to the desktop or a folder) makes Windows create a copy or a shortcut, never a move, and the item stays in the fence;
- unreachable items (moved or deleted files, network unavailable) stay in the fence with a faded icon and are checked again
  every 30 seconds; network paths are checked in the background without blocking the program;
- reordering, sorting, custom names and icons, locks, freezing and snapshots work as in the other fences.
  **Receive new desktop files** is not available.

**New link…** (right-click the title of a links fence) adds an item without dragging it:

- **Program**: executable path (environment variables such as `%ProgramFiles%` allowed), arguments, working folder
  (empty = the program's folder) and start window (normal, minimized, maximized). Opening it starts the program with those
  arguments. No file is created: the data is kept in `collegamenti.json` and in snapshots. The path can also be a web address (`https://…`).
  Change it later with right-click → **Edit link…**;
- **File**: the file path; opening it opens the file with its default Windows program (same as dragging it in).

In both cases you choose the displayed name and the icon (from an icon file or an image), which can also be changed later
with **Rename** and **Change icon…**. Programs have no Windows menu and cannot be dragged out of the fence
(only reordered or moved to another links fence).

#### Link list

Ready-made links to add to links fences, saved in `elenco.json`:

- **Link list…** (tray icon menu, or **Settings** → **Fences**) opens the list window: **New…**, **Edit…**, **Duplicate**,
  **Delete**, **Up**/**Down**, **Sort A→Z** (alphabetical order of the personal items in the selected category), search. Each item has the same data as "New link" plus a **category** (items are grouped by
  category) and a **description**; the icon is stored inside the file. Dropping `.lnk`/`.url` shortcuts, programs or files on
  the window creates new items;
- **New link from list…** (right-click the title of a links fence) lets you pick one or more items (search, Ctrl/Shift for
  multiple selection, double-click) and adds them at the end of the fence;
- **Show only available** (checked in "New link from list…", also available in the list window) hides items whose file or
  folder does not exist. Only local and network paths are checked, in the background; a drive or server that does not answer
  within a few seconds counts as unavailable. Web addresses and shortcuts saved whole are always shown;
- added items are **copies**: they can be changed in the fence without touching the list. They remember which item they come
  from: **Update from list** (right-click the item) realigns them, replacing data, name and icon. After editing a list item the
  program asks whether to update its copies in the (non-frozen) fences right away;
- **Add to list** (right-click items of a links fence) copies them to the list, with their displayed name and icon.

**Base list (updated from the network).** In **Settings** → **Fences** → **Base list from:** enter an `http://…`, `https://…`,
`\\server\folder\file.json` or local file (`https://` is recommended: `http://` is not encrypted). The program reads it at
startup (**Update at startup**), then every 1, 4, 8, 24 hours or 7 days, or with **Update now** (in Settings and in the list
window):

- the file's items enter the list with origin **Base list**: new ones are added, changed ones replaced, missing ones removed.
  **Personal** items are never touched;
- base items are **read-only**: **Duplicate** creates an editable personal copy;
- copies already in fences **do not change by themselves**: an automatic update only shows a notice (use **Update from list**);
  with **Update now** the program asks whether to realign them;
- if the file cannot be reached the last downloaded list is kept; the result of the last update is shown in Settings.
  Clearing the path removes the base items from the list (copies in fences are kept);
- to prepare the file: create the items in the list window and use **Export…** (the selected items or, with no selection, the
  personal ones). The file has the same format as `elenco.json`; export again from the same PC to update it, so items keep
  their identifier.

### Folder fences

Since version 0.6 there is a third kind: **New fence** → **Folder…** asks for a folder, local or on the network, and the fence
shows its contents, updated automatically when files change (and every 30 seconds anyway). A small folder is shown in the
title. It is **view-only**:

- double-click opens a file with its default program, or a subfolder in File Explorer; Ctrl+C and dragging out copy
  (or create a shortcut), never move; dragging an item onto a links fence adds a reference there;
- files cannot be dragged in, deleted, renamed, cut or pasted (those entries are removed from the Windows menu).
  **Rename** and **Change icon…** only change the displayed name and icon, as in the other fences;
- hidden and system files are not shown; folders come before files; at most a set number of items is shown
  (500 unless you change it; the title shows "(500 of N)" when there are more).

**View:** **Icons** (like the other fences) or **Details**, one item per row with name, date modified, type and size (the less
important columns disappear when the fence is narrow). Choose it from the fence menu (**View**) or in **Configure fence**.
In the Details view, clicking a column header sorts by that column (a second click on Name or Date modified reverses it).

**Search:** the magnifier on the right of the title (or a key pressed with the fence selected) opens the **Search** window:
while you type, the fence shows only names containing the text, searching the whole folder; the title shows how many were
found and the magnifier stays filled while the search is active. **Close** keeps the search, **Clear search** removes it,
**Cancel** goes back to the previous one. The search is not saved when the program closes.

**Configure fence** lets you change the folder, the sort order (by name, by name descending, by creation date, by modification date, by type,
also from the **Sort** menu), an optional name filter (e.g. `*.pdf; *.docx`) and the number of items shown (10 to 2000; the value for new
folder fences is set in **Settings → Fences**). If the folder cannot be reached the fence says so and retries
on its own. The desktop cannot be used as the folder.

**Creation date:** when it is clearly wrong (before 1980 or in the future), sorting by creation date uses the last
modification date instead (in all fence kinds).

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
let you save and restore named layouts, export and import them. Before every restore the current layout is saved
("Automatic – before restore", among the automatic saves: a single copy, replaced at every restore).
**Open folder** opens the selected snapshot's folder in File Explorer.
**Base snapshot:** in **Manage snapshots…** the **Set as base** button chooses a named snapshot (marked with ★;
**Remove as base** clears it). **Restore base snapshot** (tray menu, fence menu, desktop right-click menu) restores it
at once, without asking: the "before restore" copy is saved first, so you can always go back.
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

Right-click an empty spot of the desktop → **Fence Alternative VB**: **New fence**, **New links fence** and **New folder fence…** (created where you right-clicked),
**Settings…**, **About…**, **Manage snapshots…**, **Save snapshot…**, **Restore base snapshot**. On Windows 11 it is in the classic menu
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

Normally `%AppData%\FenceAlternativeVB\` (menu → **Open the data folder**): `impostazioni.json` (settings), `contenitori.json` (fences, icon positions, custom names and icons), `collegamenti.json` (links-fence entries), `elenco.json` (link list, not part of snapshots), `Istantanee\*.json`, `Icone\*.png`, `Lingue\`, `registro.log`.
Each file is rewritten only when its part changes. Up to version 0.7 there was a single `stato.json`: the first start of 0.8 splits it and keeps it as `stato-0.7.json` (0.7 cannot read 0.8 data).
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
