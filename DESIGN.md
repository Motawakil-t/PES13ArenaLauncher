# PES13 Arena Launcher, design direction

## Design Read

Reading this as: a native Windows game launcher for PES 2013 players, using the product's supplied navy and electric-blue identity, with a restrained premium gaming interface and controlled Liquid Glass accents.

**Dials:** ENERGY 2 / RHYTHM 2 / MOTION 1.

## Brand and visual language

- Primary background: `#07152B`.
- Secondary background: `#0A2347`.
- Primary blue: `#1264E5`.
- Electric blue: `#278BFF`.
- Cyan accent: `#51D8FF`.
- Main text: `#F5F9FF`.
- Secondary text: `#AFC3DD`.
- Light theme follows the provided surfaces and primary brand colors. Text-only muted and cyan tones are darkened for readable contrast; the requested bright cyan remains the accent color.
- Persian/Dari typeface: the supplied Vazirmatn Bold, converted from WOFF2 to TTF for WPF resource compatibility. English typeface: Segoe UI.
- Product imagery: the supplied PES13 Arena logo and stadium emblem. The application icon is derived from the supplied stadium emblem.

## Composition decisions

- Native WPF, no browser shell and no web-based mockup.
- RTL is the default direction. The complete window follows the selected language.
- One focal hero surface owns the glass treatment. The sidebar and diagnostic sections remain opaque and legible.
- The stadium emblem is a low-opacity product watermark, not generic decoration.
- Blue is reserved for primary action and selected navigation. Cyan is a secondary technical accent.
- Status dots only appear beside states that have a real meaning. Unverified is never presented as online or offline.
- Patch installation remains disabled until a trusted source and verified SHA256 are configured.
- No fake uptime, player counts, patch success, service status or testimonials.

## Anti-Slop purpose notes

- Glass is restricted to the main hero surface to preserve hierarchy and rendering performance.
- Gradients are restricted to the hero surface and the primary action. They reinforce the product's blue identity and action hierarchy.
- Motion dial 1: no continuous animation; interaction feedback is limited to native hover, pressed and focus states.
- Corner radii have a small, deliberate scale rather than applying a pill shape to every element.
- The active navigation marker communicates the current page; it is not decoration.
- The patch and online pages use explicit unavailable/unverified states instead of invented data.

## UI UX Pro Max application

- Search mode: product design system for a premium gaming launcher, balanced variance, subtle motion, standard density.
- The retrieved style result was Liquid Glass. The retrieved generic brown/gold color palette and story-scrolling pattern were not adopted because they conflict with the provided PES13 brand and a native desktop task.
- WPF guidance applied: MVVM separation, ResourceDictionaries, Pack URIs for bundled assets, PerMonitorV2 DPI awareness, keyboard focus states and non-blocking file checks.


## Runtime and compatibility target

- Target framework: .NET Framework 4.8, WPF, x64.
- This replaces a modern .NET 10 target because the supported modern .NET Windows matrix does not include standard Windows 10 Pro editions. .NET Framework 4.8 is available on Windows 10 22H2 and is compatible with later .NET Framework releases present on Windows 11.
- Portable delivery is a folder containing the application EXE and required files. The Windows .NET Framework runtime is a prerequisite; this is not a self-contained single-file publish.
