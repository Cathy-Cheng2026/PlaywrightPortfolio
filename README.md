# C# + Playwright Test Automation Framework

![Playwright Tests](https://github.com)

An end-to-end UI and REST API test automation framework built with **.NET 10**, **C#**, **Microsoft Playwright**, and **NUnit**, integrated with **GitHub Actions** for continuous integration.

## Tech Stack & Architecture
* **Language & Runtime:** C# / .NET 10
* **Automation Engine:** Microsoft Playwright (`Microsoft.Playwright.NUnit`)
* **Test Framework:** NUnit (Parallel execution, `[SetUp]`/`[TearDown]` lifecycle hooks, data-driven `[TestCase]` scenarios)
* **Design Pattern:** Page Object Model (POM) separating UI locators/actions (`Pages/`) from test assertions (`Tests/`)
* **API Testing:** Native Playwright `IAPIRequestContext` with `System.Text.Json` payload validation
* **CI/CD:** GitHub Actions automated test pipeline on Ubuntu Linux

## Project Structure
```text
PlaywrightPortfolio/
├── .github/workflows/
│   └── playwright.yml        # Automated CI/CD pipeline
├── Pages/
│   ├── LoginPage.cs          # Authentication locators & actions
│   ├── InventoryPage.cs      # Product catalog & cart navigation
│   └── CheckoutPage.cs       # Checkout form & order confirmation
├── Tests/
│   ├── LoginTests.cs         # Positive & data-driven negative login tests
│   ├── CheckoutTests.cs      # End-to-end shopping cart & checkout flows
│   └── ApiTests.cs           # REST API GET & POST endpoint verification
└── test.runsettings          # Local headed browser & SlowMo configuration
```

## How to Run Locally
1. **Clone the repository:**
   ```bash
   git clone https://github.com
   cd PlaywrightPortfolio
   ```
2. **Build and install Playwright browsers:**
   ```bash
   dotnet build
   pwsh bin/Debug/net10.0/playwright.ps1 install
   ```
3. **Execute all UI and API tests:**
   ```bash
   dotnet test
   ```
