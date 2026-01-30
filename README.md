# StackTraceVisio (MAUI Version)

A visualizer for sorting and tree algorithms built with .NET MAUI.

## Project Requirements

To run and debug this project, ensure you have the following installed:

### 1. Development Environment
- **Visual Studio 2022** (17.12 or later recommended) or **JetBrains Rider**.
- **.NET 10.0 SDK** (The project targets `net10.0`).
- **MAUI Workload**: Installed via Visual Studio Installer or command line:
  ```bash
  dotnet workload install maui
  ```

### 2. Platform Specific Requirements
- **Windows**: Windows 10 version 1809 or higher (Build 17763).
- **Android**: Android SDK 21.0 (Lollipop) or higher.
- **iOS/MacCatalyst**: Xcode 15.0 or higher (requires a Mac).

### 3. Debugging & Runtime
- **Target Frameworks**: The project is configured for:
  - `net10.0-android`
  - `net10.0-ios`
  - `net10.0-maccatalyst`
  - `net10.0-windows10.0.19041.0`
- **Dependencies**:
  - `Microsoft.Maui.Controls`
  - `Microsoft.Extensions.Logging.Debug`

## How to Run
1. Open the solution in Visual Studio.
2. Select `StackTraceVisioMaui` as the Startup Project.
3. Choose your target platform (e.g., Windows Machine or an Android Emulator).
4. Press **F5** to start debugging.

## Included Algorithms
- **Sorting**: Bubble Sort, Selection Sort, Quick Sort, Merge Sort.
- **Trees**: BST Insertion, BST Search.
