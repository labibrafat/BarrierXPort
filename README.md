# BarrierXPort

<p align="center">
  <strong>BARRIER X — 64-bit (arm64-v8a) Unity 6 Android Port</strong>
</p>

<p align="center">
  <a href="https://github.com/labibrafat/BarrierXPort/releases/latest">
    <img src="https://img.shields.io/github/v/release/labibrafat/BarrierXPort?label=Download%20Latest%20APK&logo=android&color=3DDC84" alt="Download Latest APK">
  </a>
  <img src="https://img.shields.io/badge/Android-7.1%2B%20(API%2025%2B)-3DDC84?logo=android&logoColor=white" alt="Android 7.1+">
  <img src="https://img.shields.io/badge/ABI-arm64--v8a%20(64--bit)-0EA5E9" alt="arm64-v8a">
  <img src="https://img.shields.io/badge/Engine-Unity%206000.3.30f1%20(IL2CPP)-222222?logo=unity&logoColor=white" alt="Unity 6000.3.30f1">
</p>

I loved playing *BARRIER X*, but the original release is 32-bit only, so I couldn't run it on my 64-bit Android device anymore. I ported it over to **Unity 6** as a 64-bit (`arm64-v8a`) APK so it's playable again on modern phones.

---

## Download & Install

Grab the latest APK directly:

- **Latest Release Page:** [github.com/labibrafat/BarrierXPort/releases/latest](https://github.com/labibrafat/BarrierXPort/releases/latest)
- **Direct APK Download:** [BarrierX64-v1.3.0.apk](https://github.com/labibrafat/BarrierXPort/releases/latest/download/BarrierX64-v1.3.0.apk)

### Sideload Instructions
1. Download `BarrierX64-v1.3.0.apk` on your Android device (Android 7.1+ / 64-bit `arm64-v8a`).
2. Open the downloaded file.
3. If prompted, allow installation from your browser or file manager (*Install unknown apps*).
4. Tap **Install** and launch **BARRIER X**.

---

## Build Specifications

| Property | Value |
| :--- | :--- |
| **Version** | `1.3.0` (`versionCode 13`) |
| **Package ID** | `com.pinkapp.barrier.x64` |
| **Architecture** | `arm64-v8a` (64-bit) |
| **Scripting Backend** | IL2CPP |
| **Min SDK** | API 25 (Android 7.1 Nougat) |
| **Target SDK** | API 35 (Android 15) |
| **Unity Version** | `6000.3.30f1` |
| **APK Size** | ~39.4 MB |

---

## Building from Source

1. Install **Unity `6000.3.30f1`** with the **Android Build Support** (SDK/NDK & OpenJDK) module.
2. Open the `ExportedProject` folder in Unity Hub.
3. Once the project finishes importing, run the build menu item:
   **`BarrierXPort` → `Build Android 64-bit APK`**
   (implemented in `ExportedProject/Assets/Scripts/Editor/BarrierPortBuilder.cs` via `BarrierPortBuilder.BuildAndroidApk`).
4. The compiled APK is output to `ExportedProject/Builds/BarrierX64.apk`.

---

## Repository Contents

- `ExportedProject/` — Unity project (`Assets`, `Packages`, `ProjectSettings`, scenes, scripts, audio, sprites, materials)
- `AuxiliaryFiles/` — extra reference files used while exporting the project

> Generated folders (`Library/`, `Builds/`, `Logs/`, `Temp/`, `obj/`, `UserSettings/`) and APK/keystore artifacts are ignored by Git.

---

## Credits & Author

- Original game *BARRIER X* by **Pinkapp**.
- 64-bit port maintained by **Labib Rafat** — CSE, Leading University.
