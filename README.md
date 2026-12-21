![banner](docs/banner-send-to-slicer.png)

# KOCH Send to Slicer – for Alibre Design

[![Latest release](https://img.shields.io/github/v/release/KOCH-Engineering/alibre-send-to-slicer?label=latest&color=f7931e)](https://github.com/KOCH-Engineering/alibre-send-to-slicer/releases/latest) [![Downloads](https://img.shields.io/github/downloads/KOCH-Engineering/alibre-send-to-slicer/total?label=downloads&color=185fa5)](https://github.com/KOCH-Engineering/alibre-send-to-slicer/releases) ![License: MIT](https://img.shields.io/badge/license-MIT-555)

**Developed by [KOCH Engineering](https://www.linkedin.com/in/henrikjkoch/) (Henrik J. Koch, Denmark). Built with Claude (Anthropic).**

💬 **Questions, ideas or bugs?** Join the discussion in the [Alibre forum](https://www.alibre.com/forum/index.php?threads/three-free-add-ons-for-alibre-design-%E2%80%93-export-parts-send-to-prusaslicer-3dconnexion-keys.27260/) or open a GitHub issue.

One click in Alibre Design sends the open **part**, or **every part of the open assembly as separate objects**, straight to **PrusaSlicer**, **Bambu Studio** or **OrcaSlicer**. You no longer need to export STL files one by one and drag them in.

## Features

- **Three slicers:** PrusaSlicer, Bambu Studio and OrcaSlicer. Bambu Studio is built on PrusaSlicer and OrcaSlicer on Bambu Studio, so they work the same way.
- **STL or STEP**, your choice. All three slicers open both; STEP gives the slicer the exact geometry.
- **Part:** exports the part and opens it in your slicer.
- **Assembly:** every part becomes its own object in the slicer, ready to place on the bed or to give each part its own extruder or filament (e.g. on a Prusa XL/INDX or a Bambu AMS).
- **One object per instance:** 4 identical bolts in the assembly give 4 objects (can be turned off).
- **Same rules as Export Parts:** sub-assemblies are included, suppressed parts are skipped, and hidden parts can be skipped too.
- **Mesh quality** follows your own STL export settings in Alibre.
- **Always the right size:** an STL that Alibre writes in inches or feet is scaled to millimetres automatically, so the parts don't arrive 25.4 times too small.
- **Report a problem** from the About window: a zip with the log and settings (your names hidden) that you mail yourself – nothing is sent automatically.
- **Arranged on the bed:** when more than one object is sent, the add-on presses **A** (Arrange) in the slicer's 3D view once loading has finished, so the parts don't lie on top of each other (can be turned off).
- **Uses the open slicer:** the parts are added to the slicer window you already have open (with its *only one instance* preference), or the slicer is started.
- **Finds your slicers automatically**, including unzipped/portable copies (from running programs, Windows' list of programs that have run, "Open with" associations and typical folders). Alpha, beta, RC and nightly builds are marked *pre-release*. Without a choice, the newest stable PrusaSlicer is used, then Bambu Studio, then OrcaSlicer; your choice is remembered.

📖 **[User guide](docs/USER-GUIDE.md)**: choosing your slicer, alpha/beta versions, all settings and troubleshooting.

## Install

1. Download `KOCH-Send-to-Slicer-Setup-x.y.z.zip` from **[Releases](../../releases)** and unzip it.
2. Close Alibre Design and run the `.exe`. The installer is not code-signed; if Windows SmartScreen warns you, click **More info → Run anyway**.
3. Start Alibre Design. You'll find **Add-on → Send to Slicer → Send to slicer**.

**Tip:** turn on the slicer's *only one instance* preference (PrusaSlicer: **Preferences → "Allow just a single PrusaSlicer instance"**). New parts then go into the window you already have open. PrusaSlicer is also started with `--single-instance`.

Uninstall from **Windows Settings → Apps → KOCH Send to Slicer (Alibre add-on)**.

## Use

| Menu | What it does |
|---|---|
| **Send to slicer** | Exports the active part or assembly to STL or STEP and opens it in your slicer |
| **Settings…** | Slicer, arrange, copies, sub-assemblies, suppressed/hidden parts, mesh quality and export folder |

### Settings

| Setting | Default | Meaning |
|---|---|---|
| Slicer | Automatic | All slicers found are listed by name and version, e.g. *PrusaSlicer 2.9.7* and *PrusaSlicer 3.0.0-alpha14 (pre-release)*. **Automatic** uses the newest stable version (PrusaSlicer, then Bambu Studio, then OrcaSlicer). Unzipped copies are found automatically; **Find** searches again, **Browse…** points to one yourself. See the [user guide](docs/USER-GUIDE.md#31-choosing-your-slicer) |
| Arrange the parts on the bed | on | With more than one object, **A** (Arrange) is pressed in the slicer when loading is done. If the slicer asks a question first (e.g. multi-part object), it waits until you've answered |
| One object per instance | on | 4 identical bolts give 4 objects. Off means one object per unique part |
| Include parts in sub-assemblies | on | Parts inside sub-assemblies are sent too |
| Skip suppressed parts | on | Suppressed parts and sub-assemblies are left out |
| Skip hidden parts | off | Hidden parts are left out |
| File format | STL | **STL** or **STEP** (AP214, AP242 or AP203). With STEP, the slicer builds the mesh itself, which gives smooth curves |
| Use my STL export settings | on | STL only: Alibre's STL quality settings are used; off means Alibre's default |
| Save the files in | Temporary folder | Or a `Print\<model>` folder next to the model, so the files are kept |

Each send clears the STL/STEP files from the previous send of the same model, so you never get old parts.

## Good to know

- Parts are exported in **their own coordinates**, not where they sit in the assembly. The slicer places them on the bed, so you can arrange them for printing.
- Drawings cannot be sent; open the part or assembly instead.
- The log is in `%LOCALAPPDATA%\Alibre AddOns\KochSendToSlicer\addon.log`, and the settings are in `%APPDATA%\KOCH Engineering\KochSendToSlicer\settings.ini`.

## Updates and privacy

Once a day the add-on asks GitHub for the latest release of this repository (`api.github.com/repos/KOCH-Engineering/…/releases/latest`). If there is a newer version, a window shows what's new and offers **Update**, **Later** or **Skip this version**. **About → Check for updates** checks at once.

- **Nothing about you is sent.** The check is an ordinary anonymous HTTPS request to GitHub – no data about you, your PC, your files or Alibre. KOCH Engineering runs no server and receives nothing.
- **Nothing is installed without you.** You click **Update**, and Windows asks for permission when the installer runs. Usually it is installed **right away, while Alibre runs**, and the add-on reloads itself – no restart. Only when the part Alibre has open (the loader) changed, it is installed when you close Alibre Design.
- **The download is checked** against the SHA-256 checksum GitHub publishes for the release, and checked again just before it runs.
- **You can switch it off** at any time: **About → Check automatically once a day** (also in the update window).

## Something not working? Report a problem

**About → Report a problem…** – describe what happened in a few words, add your e-mail if you would like an answer (optional) and click **Send report**. The report – a zip file with the add-on's log and settings – goes over a secure connection to KOCH Engineering's own web server, which e-mails it on. You get a report number. A copy is kept in Documents\KOCH Engineering reports, so you can open it and see exactly what was sent.

- **Nothing is sent before you click Send report.** If sending fails (no internet), the add-on offers the e-mail way instead: your e-mail program opens and you attach the zip yourself.
- **Your names stay with you:** *Hide file names and my Windows user name* is ticked by default, so names of your parts, assemblies and exports become `<file 1>`, `<file 2>` …, your Windows user name `<user>` and the PC name `<pc>`. Your own files are not changed.
- The report is only used to find the problem, is not shared with anyone and is deleted from the server after 90 days. Please don't post logs in the forum or on GitHub – they are public.

**Why a log?** It lets us follow, step by step and with exact times, what happened on your PC, so we can see exactly where it went wrong – even on a setup we have never seen. That is all it is used for. It stays on your PC until you send a report.

There are many Alibre versions, printers, slicers and Windows setups out there – far more than can be tested here. A report is the quickest way to get a problem on your PC fixed.

## Build from source

```
Source/Loader   KochSendToSlicer.dll      – the small DLL Alibre loads (references AlibreX / AlibreAddOn)
Source/Core     KochSendToSlicer.Core.dll – all logic and UI (.NET Framework 4.8, VB.NET, Alibre used late-bound)
installer/      NSIS script
```

With the .NET SDK installed, close Alibre and double-click `install.cmd`. Later updates can be installed while Alibre is open; the add-on reloads itself.

## Related

- [Export Parts](https://github.com/KOCH-Engineering/alibre-export-parts) exports STL/STEP for every part of an assembly to a folder.
- [3Dconnexion Keys](https://github.com/KOCH-Engineering/alibre-3dconnexion-keys) puts Alibre commands on your SpaceMouse Enterprise and Keyboard Pro keys.

## License and trademarks

MIT, © 2026 KOCH Engineering. See [LICENSE](LICENSE).

Alibre and Alibre Design are trademarks of Alibre, LLC. PrusaSlicer is a trademark of Prusa Research a.s., Bambu Studio of Bambu Lab. LinkedIn is a trademark of LinkedIn Corporation. This project is not affiliated with or endorsed by these companies.

## Support

This project is free and open source. If it saves you time and you'd like to say thanks, you can [♥ sponsor KOCH Engineering](https://github.com/sponsors/KOCH-Engineering?frequency=one-time) on GitHub – thank you!
