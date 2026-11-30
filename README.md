# SauceDemo UI Automation

UI tests for [SauceDemo](https://www.saucedemo.com/) using C#, Playwright, and NUnit.

## Test coverage

- Login with valid and invalid credentials
- Product listings and prices
- Adding and removing products from the cart

## Prerequisites

- .NET 10 SDK
- PowerShell 7 (`pwsh`)
- Internet access to restore packages, install Chromium, and reach SauceDemo

## Run the tests

From the folder containing `saucedemo-ui-automation.slnx`, run:

```powershell
dotnet build saucedemo-ui-automation.slnx
pwsh ./SauceDemo.UiTests/bin/Debug/net10.0/playwright.ps1 install chromium
dotnet test saucedemo-ui-automation.slnx --no-build
```

To run only the login tests:

```powershell
dotnet test saucedemo-ui-automation.slnx --no-build --filter "FullyQualifiedName~LoginTests"
```

## Debug test failures

When a test fails, the suite captures a screenshot and a Playwright trace in the `artifacts` folder under NUnit's working directory. To inspect a trace, replace `<path-to-trace.zip>` with the path to the saved file:

```powershell
pwsh ./SauceDemo.UiTests/bin/Debug/net10.0/playwright.ps1 show-trace "<path-to-trace.zip>"
```