# Android TV build and device checklist

This is a release checklist, not a claim that the current prototype is already
configured or certified for Android TV. Mark each item complete only after
checking it in the Unity editor or on a target device.

## Defaults supplied by this repository

After running **Neon Run → Setup Android TV Project**, the editor setup script
sets landscape orientation, application ID `com.lilttd4lbaby23.neonrun`,
version `0.1.0`, minimum Android API 26, ARM64, and IL2CPP. The Android plugin
manifest adds Android TV launcher discovery, a landscape activity, an optional
touchscreen feature, and a vector placeholder banner. These are starter
defaults; review the application ID, SDK policy, artwork, and merged manifest
before publishing.

The editor menu can build an APK for sideloading or an AAB for Play Console.
Those builds require a locally installed Unity Android module and its SDK/NDK/
JDK. This repository session did not have Unity installed, so neither the
editor setup nor a device build has been executed or verified here.

## Unity project and build

- [ ] Install the Android Build Support modules for the selected Unity LTS.
- [ ] Add URP and tune quality tiers for representative low-, mid-, and
  high-performance TV hardware.
- [ ] Set landscape orientation, Android application ID, versioning, and a
  supported minimum API level after choosing the device baseline.
- [ ] Build an ARM64 player and verify the final package installs and launches.
- [ ] Provide the Android TV banner, app icon, and store metadata.
- [ ] Configure the Android manifest for TV discovery (`LEANBACK_LAUNCHER`)
  and declare touchscreen hardware as optional; verify the merged manifest.

## Input and display

- [ ] Use a gamepad as the primary gameplay device; allow navigation and
  confirmation with a D-pad and supported TV remotes.
- [ ] Keep focus visible in every menu and support Android Back/Escape.
- [ ] Test analog sticks, D-pad, face buttons, triggers, controller reconnect,
  and multiple common controller layouts.
- [ ] Check engine, boost, skid, and music levels on speakers and headphones;
  verify loops, mixing, and volume controls during pause and resume.
- [ ] Keep gameplay independent of touch and avoid UI clipped by overscan or
  unusual TV aspect ratios.
- [ ] Verify HUD legibility from normal viewing distance and test safe areas.

## Device validation

- [ ] Select and record representative Android TV devices and target frame rate.
- [ ] Profile GPU, CPU, memory, load times, and thermal behavior on hardware.
- [ ] Test cold launch, suspend/resume, controller disconnect/reconnect, and
  repeated races.
- [ ] Verify behavior without network access unless an online feature requires it.
- [ ] Complete compatibility, accessibility, and store-policy review before
  release.

The current repository has not yet completed these steps. The prototype is
intended to establish gameplay iteration before device-specific optimization.
Original procedural WAVs and texture sources can be regenerated with the
Python standard-library scripts in `Tools/`; Unity imports the generated files
from `Assets/Resources` without additional packages.
