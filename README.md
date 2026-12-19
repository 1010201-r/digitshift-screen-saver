# DigitShift Screen Saver

Windows screen saver with large 1980s-style seven-segment digits. It shows hours and minutes; the colon blinks once per second. The background is pure black. Choose a digit color and either the built-in segment style or a Windows font. Seconds are optional: when enabled, both colons remain lit.

The settings interface supports Arabic, English, Hungarian, Indonesian, Spanish, Italian, Chinese (Traditional), Chinese (Simplified), Korean, German, Polish, Russian, Turkish, Ukrainian, French, Hindi, Czech, and Japanese. Language choices are shown by their native names and sorted for the selected interface language. The initial language follows Windows when supported. Seconds are enabled by default on first launch, and the built-in segment style is selected by default.

## Install

Download `DigitShift Screen Saver.exe` and `DigitShift Screen Saver.scr` from this repository. Run the `.exe` to choose settings and install the saver. The saver is copied to `%LOCALAPPDATA%\DigitShift Screen Saver\DigitShift Screen Saver.scr`, without administrator rights. The `.scr` file is also a Windows executable; the `.exe` opens settings and installs the saver.

## Build

Run `build.ps1` in Windows PowerShell. It uses the .NET Framework compiler, WinForms, and GDI+; no third-party libraries are required.

## License

Copyright (c) 2026 Roman I. The software is distributed under the PolyForm Noncommercial License 1.0.0. See [LICENSE](LICENSE) or <https://polyformproject.org/licenses/noncommercial/1.0.0>.
