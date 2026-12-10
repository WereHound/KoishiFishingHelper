# Koishi Fishing Helper (Auto Mix +)

A Windows desktop automation tool for the Night Market cooking process in Koishi Fishing.

Built with C# and WinForms, using optical character recognition (OCR), pixel analysis, and simulated mouse input to automate cooking.

## Features

- Automatic percentage recognition using Tesseract OCR.
- Real-time progress bar detection through pixel analysis.
- Adaptive mouse holding with fine adjustment for improved accuracy.
- Automatic detection of one, two, or three cooking ingredients.
- Configurable automation parameters through a graphical interface.
- Target, final progress, and error displays.
- Configurable sequence repetition.
- Automatic completion of post-cooking actions.
- Persistent settings saved between sessions.

## Requirements

- Windows 11 (64-bit).
- Screen resolution: **2560 × 1600**.
- In-game UI scale: **100%**.
- Microsoft Visual C++ Redistributable (x64).

No separate .NET installation is required when using the self-contained release.

## Setup and Usage

1. Download and extract the application.
2. Launch `KoishiFishingHelper.exe`.
3. Open the Night Market cooking interface.
4. Drag the cooking window to the top-right corner of the screen.
5. Choose a dish to prepare in-game.
6. Configure the automation parameters and desired repetition count.
7. Start the automation.

Avoid moving the mouse or repositioning the cooking interface while automation is running.

> **Important:** The application currently relies on hardcoded screen coordinates. Different resolutions, display scaling, or window positions may cause incorrect behavior.

## How It Works

1. Captures predefined screen regions containing the cooking percentages.
2. Recognizes the percentages using Tesseract OCR.
3. Calculates cumulative progress targets.
4. Monitors the progress bar through pixel color analysis.
5. Simulates mouse holds to reach each target.
6. Uses shorter mouse presses near intermediate targets to improve accuracy.
7. Completes the final target and performs the post-cooking sequence.
8. Repeats the process according to the configured repetition count.

## Building from Source

Clone the repository and open the project directory in your terminal.

Restore dependencies:

```bash
dotnet restore
```

Run in development mode:

```bash
dotnet run
```

Build a self-contained Windows executable:

```bash
dotnet publish -c Release -o ./publish
```

The resulting application will be located in the `publish` directory.

Keep the entire published directory intact when distributing the application.

Single-file publishing is currently not recommended due to compatibility issues with Tesseract's native library loading.

## Technologies Used

- C# / .NET
- Windows Forms
- Tesseract OCR
- InputSimulatorStandard
- System.Drawing
- System.Text.Json

## Limitations

- Currently calibrated for a 2560 × 1600 display.
- Requires consistent cooking window positioning.
- OCR accuracy depends on text visibility and image quality.
- Progress accuracy is limited by screen capture latency and pixel resolution.
- Interface changes may require recalibration.

## Planned Features

- Global start and stop hotkeys.
- Configurable screen capture regions.
- Mouse position calibration.
- Support for additional screen resolutions.
- Improved OCR error handling.

## License

This project's original source code is licensed under
the MIT License. Third-party components remain subject
to their respective licenses.

## Disclaimer

This is an unofficial automation tool and is not
affiliated with the game's developers.

This software is provided as-is, without warranty.
Users are responsible for complying with the game's
terms of service and applicable rules.

Use at your own risk.
