# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

PlayToLearn is a real-time sight reading trainer for musicians (currently 6-string guitar only). It reads MIDI files to display music notation, listens via the device microphone, detects pitch in real-time, and provides feedback on note accuracy. Supports English, German, and Chinese localization.

## Technology Stack

- **Language**: C#
- **Framework**: Xamarin.Forms 3.5
- **Graphics**: SkiaSharp 1.60 for music notation rendering; CocosSharp present but largely superseded
- **Platforms**: iOS (primary/best on iPad), Android (8.1+), UWP
- **IDE**: Visual Studio
- **Solution file**: `MusicTrainer2.sln`

## Build

Open `MusicTrainer2.sln` in Visual Studio. Build configurations exist for Debug/Release on each platform:
- iOS: iPhone and iPhoneSimulator targets
- Android: requires multi-DEX (enabled in project)
- UWP: x86, x64, ARM

NuGet packages are defined in `MusicTrainer2/packages.config` (shared) and per-platform `packages.config` files.

## Architecture

### Project Structure

| Directory | Purpose |
|-----------|---------|
| `MusicTrainer2/` | Shared PCL — all core logic, UI, algorithms |
| `iOS/` | iOS platform implementation (audio via AudioToolbox) |
| `Droid/` | Android platform implementation (audio via AudioRecord) |
| `MusicTrainer2.UWP/` | Windows UWP platform implementation |

### App Lifecycle

`App.xaml.cs` bootstraps the app: creates `HomePage` as the root, starts Microsoft Azure Mobile Center (analytics/crash reporting), and stops audio playback on sleep. `HomePage` owns the `Song` state machine and coordinates the primary gameplay loop.

### Audio Processing Pipeline

1. **Capture**: `IAudio_Capture` interface (`MusicTrainer2/Data Structures/IAudio_Capture.cs`) is implemented per-platform as `Audio_Capture.cs` in `iOS/` and `Droid/`. Registered via Xamarin.Forms `[Dependency]` attribute.
2. **Pitch Detection**: Two algorithms in `Data Transformation/`:
   - `YIN_Algorithm.cs` — primary pitch detection (threshold-based autocorrelation)
   - `MPM_Algorithm.cs` — McLeod Pitch Method (probability-based, high/low threshold constants in `Numeric_Definitions.cs`)
   - `FftAlgorithm.cs` — Cooley-Tukey FFT for frequency analysis
3. **Note Matching**: Detected pitch compared against expected notes from the MIDI sequence in `Song.cs`

### Key Files (under `MusicTrainer2/`)

- **`Data Structures/Song.cs`** — State machine for MIDI sequence playback. States: `Uninitialized → Initialized → Inactive → Waiting_For_Trigger → Playing → Paused/Auto_Paused → Stopped`. Supports both sequenced (MIDI) and random note modes.
- **`Data Structures/Music_Lines_Canvas.cs`** — SkiaSharp-based music notation renderer (primary, largest file). Draws staff lines, notes, accidentals, timing bar.
- **`Music_Lines_Frame.cs`** — Legacy image-based notation renderer using `RelativeLayout` with PNG images. Largely replaced by `Music_Lines_Canvas.cs`.
- **`Data Structures/Application_Parameters.cs`** — All persisted user settings via `Plugin.Settings` (CrossSettings). Settings split into free/trial vs. advanced (subscription) variants.
- **`Data Transformation/Global_Functions.cs`** — Shared utilities including the `OnDevice<T>(iOS, Android, Windows)` helper used pervasively for platform-specific values.
- **`Constants/`** — `Numeric_Definitions.cs` (audio thresholds, buffer sizes, sampling rates), `String_Definitions.cs`, `Boolean_Definitions.cs`, `Enumeration_Definitions.cs`, `Structure_Definitions.cs`
- **`Midi Files/`** — Full MIDI parser/sequencer (~46 files): `Sequencer.cs`, `Sequence.cs`, `Track.cs`, `Key.cs`, `Note.cs`, message types and builders
- **`Instruments/Guitar.cs`** — Fret positions, string rendering (6 strings, 5 positions, 4 bars)
- **`Views/`** — Xamarin.Forms XAML pages (HomePage, Song_Selection, Application_Settings, Select_Key, Advanced_Features)
- **`Localisation/`** — Resource files: `Localised_Text.resx` (English), `.de.resx` (German), `.zh.resx` (Chinese). The `*.Designer.cs` files are auto-generated — do not edit them directly.

### Cross-Platform Pattern

Use `Global_Functions.OnDevice<T>(iOSValue, androidValue, uwpValue)` when values differ by platform. Platform detection is via `Running_On_iOS`, `Running_On_Android`, `Running_On_UWP` properties in `Global_Functions`.

### Key Dependencies

- Xamarin.Forms, SkiaSharp, CocosSharp, Newtonsoft.Json, Microsoft.Azure.Mobile (analytics/crash), Plugin.Settings, Google Ads (platform-specific)
- Custom in-app billing plugin: `Plugin.InAppBilling/` and `Plugin.InAppBilling.Abstractions/` (vendored under `MusicTrainer2/`)

### Embedded Resources

MIDI files (18+ songs/exercises) and images (notation symbols, control icons, guitar neck, key signatures) are embedded resources in the shared project.
