# Changelog


## 0.7.3 – 2026-12-23
- Report a problem: a report that cannot be sent right away is kept and sent by itself the next time Alibre Design starts – no e-mail program needed. The add-on's log notes each step of sending. The "Thank you – sent" message comes on top of Alibre and names the folder of the copy, and the report tells a little more about the computer (virtual machine or not, screen scaling, whether the 3Dconnexion driver runs).
- When an update can only be finished with Alibre closed, the add-on says so clearly, and the installer no longer waits unseen while Alibre is running.

## 0.7.2 – 2026-12-22
- When PrusaSlicer is not running, the add-on starts it first and sends the parts once it is ready. A PrusaSlicer that starts while a configuration update is waiting did not load parts given at its start – now they always arrive.

## 0.7.1 – 2026-12-21
- Report a problem: more of the report is anonymized when *Hide file names* is ticked.

## 0.7.0 – 2026-12-21
- **Send a problem report with one click.** *About → Report a problem…* now has **Send report**: the zip with the log and settings goes over a secure connection straight to KOCH Engineering's own web server, which passes it on by e-mail – no e-mail program, no attaching. Nothing is sent before you click it. You can add your e-mail address if you would like an answer. Reports are deleted from the server after 90 days. If sending fails (no internet), the e-mail way is offered as before.
- **Simpler menu:** *Reload add-on* is gone – the add-on now notices a newly installed version and reloads itself.
- The report window grows with Windows' text size (125 %, 150 %).
- **PrusaSlicer's configuration update question no longer loses your parts.** When PrusaSlicer starts with *Configuration update* (it often does after new printer profiles, e.g. for the INDX), the files from Alibre were not loaded. The add-on now waits for your answer and then sends the parts again.
- The log notes only slicers among the running programs – no other program names.
- **Updating:** this version changes the part Alibre loads at start, so it is installed **when you close Alibre Design** – click **Update**, finish your work and close Alibre; Windows asks for permission once.

## 0.6.0 – 2026-11-30
- **Updates without closing Alibre Design**: after you click **Update**, the add-on installs the new version at once and reloads itself. Only when the part Alibre keeps open (the loader) has changed – as in this version – the update waits until you close Alibre.
- **One name everywhere** (KOCH Engineering add-ons now follow one rule): the add-on is installed in `C:\ProgramData\Alibre AddOns\KochSendToSlicer` (was `KochPrusaSlicer`), with `KochSendToSlicer.dll`; settings in `%APPDATA%\KOCH Engineering\KochSendToSlicer` (was `…\PrusaSlicer`), log in `%LOCALAPPDATA%\Alibre AddOns\KochSendToSlicer`, exported files in `%TEMP%\KochSendToSlicer`. The old folders are cleaned up: the installer removes the old add-on folder and its entry in Windows' app list, and the add-on moves your settings and log and removes the old temporary folder the first time it starts.
- Downloaded update installers are deleted after a day.
- The button in Alibre's Add-on tab shows the product name on two lines, like the other KOCH add-ons.

## 0.5.0 – 2026-11-30
- **STL in inches is fixed automatically** (CADmatt): STL files carry no units, and slicers read them as millimetres. If Alibre's *System Options → STL → Output Units* is set to inches (or feet), the parts arrived 25.4 times too small. After each STL export the add-on compares the file with the part's size in Alibre and scales a file written in inches or feet to millimetres. Always on, nothing to set; the log says when it happened.
- **About → Report a problem…**: write what happened; the add-on saves a zip with its log and settings in Documents\KOCH Engineering reports – names of your files and your Windows user name hidden – shows where it is together with the e-mail address, and opens an e-mail to KOCH Engineering. You attach the zip and send it; nothing is sent automatically.
- **About → Check automatically once a day** switches the daily update check off and on.
- Update: the installer is checked once more just before it runs. README: *Updates and privacy*, *Something not working?*

## 0.4.0 – 2026-11-29
- **Automatic updates**: once a day the add-on checks GitHub for a newer release. A window shows what's new; **Update** downloads the installer, checks its SHA-256 and installs it silently when you close Alibre Design (Windows asks for permission once). **Later**, **Skip this version**, and *Check for updates automatically* can be switched off. **About → Check for updates** checks at once.
- The installer can run silently (`/S`), used by the update.

## 0.3.5 – 2026-11-28
- **Send to Slicer**: PrusaSlicer, Bambu Studio and OrcaSlicer (renamed from *Send to PrusaSlicer*).
- Finds installed and unzipped/portable slicers automatically (running programs, programs Windows has seen run, "Open with", typical folders); alpha/beta/RC/nightly marked *pre-release*.
- Slicer list with *Automatic (newest stable version)* or a fixed choice; path shown underneath.
- The ribbon icon and About window show the logo of the chosen slicer.
- Arrange: A is sent directly to the slicer's 3D view, after any question the slicer asks.
- About… in the menu; Buy me a coffee link.

## 0.2.0 – 2026-11-27
- About… in the menu; icon from the local PrusaSlicer.

## 0.1.x – 2026-11-26/27
- First version: part or assembly to PrusaSlicer as STL or STEP, one object per part, arranged on the bed.
