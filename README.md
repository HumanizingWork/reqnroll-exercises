# Exercise 3 - Web Automation with Playwright

## Setup

This branch contains exercises for automating web tests using Playwright.

### Build the Project

```bash
dotnet build
```

### Install Playwright Browsers

After building, install the required browsers:

```bash
pwsh bin/Debug/net9.0/playwright.ps1 install
```

**Note**: If you don't have PowerShell installed:
```bash
brew install powershell/tap/powershell
```

### Run the Tests

Run tests from your IDE's test runner, or from the command line:

```bash
dotnet test
```

## Troubleshooting

### Browsers not installed
If tests fail with messages about missing browsers, run the install command:
```bash
pwsh bin/Debug/net9.0/playwright.ps1 install
```

### Tests running too fast to see what's happening
In `Tests/Support/Hooks.cs`, the browser is set to visible mode (`Headless = false`). If you want to see tests run more slowly for debugging, you can add:
```csharp
SlowMo = 100  // Slow down by 100ms per action
```

### Tests failing on Open Library site
The Open Library website may have changed since these exercises were created. Use your browser's developer tools to inspect elements and update the selectors in the Page Object classes (`Tests/Pages/*.cs`).

### Page objects not finding elements
Playwright uses CSS selectors by default. Common patterns:
- `#id` for IDs
- `.class` for classes
- `[attribute='value']` for attributes
- You can combine them: `#searchResults li.searchResultItem`

Use your browser's developer tools to test selectors in the console:
```javascript
document.querySelectorAll('your-selector-here')
```