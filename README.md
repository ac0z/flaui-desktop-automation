# flaui-desktop-automation

Windows desktop application test automation framework built on FlaUI and UIA3.
Handles the full complexity of native Windows UI automation: unreliable element
timing, legacy control hierarchies, modal dialogs, and CI execution on
headless Windows runners.

Designed as an extensible framework — not a script collection.

---

## Features

- Page Object Model adapted for desktop UI trees
- Polly-based retry logic for timing-sensitive interactions
- Automatic screenshot capture on test failure
- Structured logging via Serilog (console + rotating file)
- NUnit runner with category-based test selection (Smoke / Regression)
- Element interaction wrappers for buttons, text boxes, combo boxes, grids
- UIA3 backend with full Windows Automation API access
- GitHub Actions pipeline (runs on `windows-latest`)

---

## Architecture

```
flaui-desktop-automation/
├── .github/workflows/
│   └── desktop-tests.yml        # CI pipeline (windows-latest runner)
├── src/FlaUI.Desktop.Tests/
│   ├── Base/
│   │   └── TestBase.cs          # App lifecycle, screenshot on failure, logging
│   ├── Config/
│   │   └── TestConfig.cs        # Env-var driven configuration
│   ├── Pages/
│   │   ├── BasePage.cs          # Element finders, retry-wrapped interactions
│   │   └── MainWindowPage.cs    # Example page object
│   ├── Tests/
│   │   └── MainWindowTests.cs   # Example test class
│   └── Utils/
│       └── ScreenshotHelper.cs  # Failure screenshot capture
└── scripts/
    └── discover-elements.ps1    # Utility: list all automation IDs in a window
```

`TestBase` handles application launch and teardown per test. Page objects
receive the main `Window` object and never interact with the application process
directly. All element searches are retry-wrapped via Polly to handle timing
instability common in native Windows UIs.

---

## Requirements

- .NET 8.0 SDK
- Windows (UIA3 requires Windows; tests run on `windows-latest` in CI)
- Target application installed and accessible via `APP_PATH`

---

## Setup

```bash
git clone https://github.com/ac0z/flaui-desktop-automation
cd flaui-desktop-automation
dotnet restore src/FlaUI.Desktop.Tests/FlaUI.Desktop.Tests.csproj
```

Set environment variables:

```powershell
$env:APP_PATH = "C:\Program Files\YourApp\YourApp.exe"
$env:DEFAULT_TIMEOUT_MS = "10000"
$env:SCREENSHOT_ON_FAILURE = "true"
```

---

## Running Tests

```bash
# All smoke tests
dotnet test --filter "Category=Smoke"

# Full regression
dotnet test --filter "Category=Regression"

# Specific test class
dotnet test --filter "FullyQualifiedName~MainWindowTests"

# With detailed output
dotnet test --filter "Category=Smoke" --logger "console;verbosity=detailed"
```

---

## Discovering Element IDs

Use FlaUInspect to map automation IDs before writing page objects:

```
https://github.com/FlaUI/FlaUInspect
```

The `scripts/discover-elements.ps1` utility can also enumerate all
accessible elements in a running window by process name.

---

## Adding a New Page Object

1. Create `Pages/YourPage.cs` extending `BasePage`
2. Define element locators using `FindByAutomationId()` or `FindByName()`
3. Wrap interactions in action methods
4. Add assertion methods for state validation
5. Write tests in `Tests/YourFeatureTests.cs` extending `TestBase`

---

## CI

Tests run on `windows-latest` GitHub Actions runners. The workflow:
- Builds in Release configuration
- Runs Smoke tests with a 15-second element timeout
- Publishes TRX results via `dorny/test-reporter`
- Uploads failure screenshots as workflow artifacts

---

## License

MIT
