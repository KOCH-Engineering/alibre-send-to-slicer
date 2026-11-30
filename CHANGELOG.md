# Changelog

## Unreleased
- Report a problem: when the report is made, a window on top of everything shows where the zip file is (full path), with **Show in folder** and **Copy path** – the e-mail window could hide the Desktop. Alibre's start window *Home* is no longer renamed in the report.
- **Report a problem…** (About window): write what happened; the add-on saves a zip with its log and settings on your Desktop and opens an e-mail to KOCH Engineering - you attach the zip and send it. Nothing is sent automatically. File names and your Windows user name are hidden in the report by default.
- Update: the installer is checked once more just before it runs. **About → Check automatically once a day** switches the daily check off and on. README: *Updates and privacy*.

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
