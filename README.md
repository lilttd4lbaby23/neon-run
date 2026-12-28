# Neon Run

Neon Run is an original arcade street-racing game concept for Unity, designed
for Android TV and controller-first play. It takes inspiration from the broad
street-racing genre, while using its own setting, cars, characters, and events.

## Current status

The repository contains a playable vertical-slice prototype: a generated
course, arcade driving, a moving rival, three multi-lap events, controller-first
menus, a garage with persistent upgrades and paint, local career progress, and
Android TV setup/build commands. It now includes original generated loop/effect
audio and tiled scene textures, with low-poly vehicles and city props assembled
at runtime. These are prototype assets, not final production art or a finished
commercial game.

## Open and play the prototype

1. Install Unity **2022.3 LTS** with Android Build Support (SDK, NDK, and
   OpenJDK modules).
2. Open this repository as a Unity project.
3. Choose **Neon Run → Setup Android TV Project**. This creates the prototype
   scene, adds it to Build Settings, and applies the Android TV player defaults.
4. Press Play. Navigate the title, event board, garage, and settings with a
   D-pad or arrow keys; confirm with A/Enter and use Back/Escape to pause.
   Complete events to unlock longer routes and earn credits for handling,
   engine, boost, and paint upgrades. In races, use WASD or arrow keys to steer
   and accelerate, Space or a gamepad shoulder button to slide, and Left Shift
   or a gamepad face button to boost.
5. To build, choose **Neon Run → Build Android TV APK** for sideloading or
   **Build Android TV App Bundle** for a Play Console candidate. Unity Android
   Build Support and a configured SDK/NDK/JDK are required. Configure a
   release keystore privately in Unity before publishing an app bundle.

Procedural audio and texture assets can be regenerated with
`python Tools/generate_audio_assets.py` and
`python Tools/generate_visual_assets.py`. The prototype uses Unity's built-in
input manager and no third-party packages. Android TV controller mappings vary
by device; verify navigation and button mappings on target hardware.

## Android TV direction

The target is landscape Android TV with a gamepad as the primary input and a
remote control as a usable fallback for menus. The project will favor URP,
scalable quality settings, readable high-contrast UI, and bounded physics and
draw-call budgets over desktop-only effects. Device certification and
performance targets must be verified on actual TV hardware before release.

See [the game brief](Docs/GAME_DESIGN.md) for the initial concept, scope, and
development milestones and the [Android TV release checklist](Docs/ANDROID_TV.md).
