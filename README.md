# AxisCameras

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/other/axis-cameras
- Original author(s): Mattias Kindborg
- Licence: No licence file was found in the original repository; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Axis network cameras plugin for MediaPortal 1.39 (x86 and x64).

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly is
AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/AxisCameras-1.4.1.0.mpe1` - install it from MediaPortal Configuration via
*Extensions -> File -> Install package*.

## Building

Requirements: Visual Studio Build Tools (MSBuild) and a MediaPortal 1.39
installation (`C:\Program Files\Team MediaPortal\MediaPortal` for the 64-bit
client, the x86 installation path for the 32-bit client).

```
msbuild axis-camera-mpplugin/branches/releases/1.0.0.0/Source/AxisCameras/AxisCameras.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU ^
  /p:MediaPortalInstallPath="C:\Program Files\Team MediaPortal\MediaPortal\"
```

## Status

* builds against MediaPortal 1.39 (Release) with 0 errors
* window 9548 opens and renders the Axis Cameras layout and empty camera list in the MediaPortal 1.39 Titan test client
* guarded the missing-cameras OK dialog when GUIWindowManager returns no window 2002, removing the OnPageLoad null reference
* package passes release preflight and portable client smoke test

Origin and licence: see `NOTICE.md`.

## Skins

The package ships only the plugin payload and no `%Skin%` files. The maintained
MediaPortal 1.39 skins carry this plugin's layouts and media.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (AxisCameras, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![AxisCameras - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![AxisCameras - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![AxisCameras - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![AxisCameras - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
