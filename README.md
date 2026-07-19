# HSA Bank — Manage Expenses UI Automation

Automated UI tests for the **Manage Expenses** page at [account.hsabank.com](https://account.hsabank.com/#/expense-management/myExpenses).

Built with **.NET 8**, **Playwright**, and **Reqnroll** (Gherkin BDD, running on the NUnit runner). Log in once — tests reuse your saved session.

Tests are written as `.feature` files under `Features/`, with step definitions in `Steps/` and browser lifecycle in `Hooks/`. Every scenario is tagged `@ManageExpenses`, so tag-based filtering still works via `Category=ManageExpenses`.

---

## What this solution does

| Feature | Description |
|---------|-------------|
| **One-time login** | You log in manually once; session is saved to a file |
| **Auto session recovery** | If session expires, Chrome opens for login and tests continue |
| **Onboarding bypass** | Personal-details / security popups are auto-dismissed ("Remind me later") |
| **Shared browser** | One Chrome window runs all 14 tests (~30–45 seconds) |
| **HTML report** | Plain-English pass/fail report with screenshots on failure |
| **Desktop + mobile** | Smoke test checks both viewports in a single run |

---

## Test suite — 14 tests

| Group | Count | What it checks |
|-------|-------|----------------|
| **Smoke** | 1 | Full page on desktop (54 checks) + mobile (51 checks) — header, balance, buttons, modals, filters, grid, cards, pagination |
| **Edge cases** | 5 | $0 validation, empty merchant, category selection, pagination disabled, More Actions menu |
| **Wrong inputs** | 8 | Negative amount, empty amount/date, non-numeric amount, all fields empty, filter search edge cases |
| **Login setup** *(run separately)* | 1 | Manual login + save session |

**Total automated checks in smoke alone:** 105 visibility/interaction validations.

---

## All test cases — names & what they do

**15 tests total** — 14 run with `Category=ManageExpenses`, plus 1 login setup test run separately.

### Setup (run once / when session expires)

| # | Test name | File | What it does | When to run |
|---|-----------|------|--------------|-------------|
| 1 | `Manual_LoginOnce_SaveSessionToProfile` | `Tests/Setup/BrowserSessionSetupTest.cs` | Opens Chrome on the HSA Bank login page. You enter username, password, and OTP. Saves session to `TestResults/auth/hsabank-session.json` so other tests skip login. | First time, or when all tests fail instantly with "session expired" |

```powershell
dotnet test --filter "FullyQualifiedName~Manual_LoginOnce_SaveSessionToProfile"
```

---

### Smoke — full page health check (1 test, 105 checks)

| # | Test name | File | What it does |
|---|-----------|------|--------------|
| 2 | `FullPage_AllViewports_AreFunctional` | `Tests/Smoke/ManageExpensesFullPageSmokeTests.cs` | Opens Manage Expenses on **desktop (1920×1080)** then **mobile (375×812)** in one run. Confirms the whole page works — not redirected to login, all main sections visible and interactive. |

**Desktop (54 checks)** covers:

- Navigation — Manage Expenses link active, correct URL
- Header — page title, description text
- Account balance — heading, dollar amount format
- Action buttons — Add Expense, Upload Receipts, More Actions, Filters (visible + enabled)
- Add Expense modal — opens, title, fields, categories, closes
- Upload Receipt modal — opens, drop zone, file input, closes
- Expense grid — column headers (Source, Amount, Date, Merchant, Plan, Status)
- Expense cards — list items with amount, date, merchant, status
- More Actions menu — Export all expenses option
- Pagination — page controls visible
- Filters — category, date range, search, sort

**Mobile (51 checks)** — same areas plus mobile-specific filter layout.

```powershell
dotnet test --filter "Category=Smoke"
```

---

### Edge cases — normal behaviour & boundaries (5 tests)

| # | Test name | File | What it does | Why it matters |
|---|-----------|------|--------------|----------------|
| 3 | `ExpenseEditModal_AmountBelowMinimum_ShowsValidation` | `Tests/EdgeCases/ManageExpensesEdgeCaseTests.cs` | Opens Create expense, enters **$0**, clicks Save. | Confirms app blocks invalid zero amount and shows *"must be $0.01 or more"* |
| 4 | `ExpenseEditModal_EmptyMerchant_AllowsSaveAttempt` | same | Fills amount, date, category but **leaves merchant empty**, checks Save button. | Confirms Save stays enabled (app allows save attempt without merchant) |
| 5 | `ExpenseEditModal_SelectDentalCategory_UpdatesSelection` | same | Opens Create expense, clicks **Dental** category. | Confirms category gets selected (highlighted class applied) |
| 6 | `Pagination_OnSinglePage_AllNavigationDisabled` | same | Scrolls to pagination when all expenses fit on **one page**. | Confirms FIRST, PREV, NEXT, LAST, and page number are **disabled** |
| 7 | `MoreActionsMenu_ClosesAfterSelection` | same | Opens More Actions → clicks **Export all expenses**. | Confirms menu **closes** after selection (not stuck open) |

```powershell
dotnet test --filter "Category=ManageExpenses"
```

---

### Wrong inputs — negative / invalid data (8 tests)

| # | Test name | File | Wrong input | Expected result |
|---|-----------|------|-------------|-----------------|
| 8 | `ExpenseEditModal_NegativeAmount_ShowsMinimumValidation` | `Tests/EdgeCases/ManageExpensesNegativeInputTests.cs` | Amount **-$10.00** | Minimum amount error shown; save blocked |
| 9 | `ExpenseEditModal_EmptyAmount_ShowsMinimumValidation` | same | Amount **cleared** (becomes $0.00) | Minimum amount error shown |
| 10 | `ExpenseEditModal_NonNumericAmount_ShowsValidation` | same | Amount **"abc"** | Amount validation error shown |
| 11 | `ExpenseEditModal_EmptyDate_ShowsRequiredValidation` | same | Date **cleared**, amount filled | *"Date Of Service field is required"* shown |
| 12 | `ExpenseEditModal_AllFieldsEmpty_ShowsValidationAndKeepsModalOpen` | same | **All fields empty**, click Save | At least one error; modal stays open |
| 13 | `ExpenseEditModal_ZeroAmountAfterValidEntry_ShowsMinimumValidation` | same | Valid $10 → change to **$0** | Minimum amount error after editing |
| 14 | `FilterSearch_NonMatchingText_ShowsEmptyResultsWithoutError` | same | Search **"zzzz-no-match-99999"** | Page does not crash; still on Manage Expenses |
| 15 | `FilterSearch_SpecialCharacters_DoesNotBreakPage` | same | Search **"@#$%^&*()"** | Page title still visible; no crash |

```powershell
dotnet test --filter "Name~InvalidAmounts"
```

---

### Run commands summary

| Goal | Command |
|------|---------|
| All 14 Manage Expenses scenarios | `dotnet test --filter "Category=ManageExpenses"` |
| Login setup only | `dotnet test --filter "FullyQualifiedName~Manual_LoginOnce_SaveSessionToProfile"` |
| Smoke only | `dotnet test --filter "Category=Smoke"` |
| Invalid amount cases only | `dotnet test --filter "Name~InvalidAmounts"` |
| Single scenario | `dotnet test --filter "Name~ScenarioNameHere"` |

Results always appear in **`TestResults/Reports/ManageExpenses-Test-Report.html`**.

---

## Quick start

### 1. Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Google Chrome installed

### 2. Install & build

```powershell
cd "d:\Frontend Automation\UITestAutomation\UITestAutomation"
dotnet build
pwsh bin\Debug\net8.0\playwright.ps1 install
```

### 3. First-time login (once)

Close all Chrome windows, then:

```powershell
dotnet test --filter "FullyQualifiedName~Manual_LoginOnce_SaveSessionToProfile"
```

Log in when Chrome opens (username, password, OTP). Test saves session automatically.

### 4. Run all Manage Expenses tests

```powershell
dotnet test --filter "Category=ManageExpenses"
```

If session expired → Chrome opens → you log in → tests continue.

---

## Where to see results

| Output | Path |
|--------|------|
| **HTML report** *(main)* | `TestResults/Reports/ManageExpenses-Test-Report.html` |
| **Screenshots** *(on failure)* | `TestResults/Screenshots/` |
| **Logs** | `TestResults/Logs/latest-test-run.txt` |
| **Saved session** | `TestResults/auth/hsabank-session.json` |

Open the HTML report in a browser — it shows pass/fail, duration, and failure screenshots.

---

## How it works (flow)

```
┌─────────────────────────────────────────────────────────────┐
│  FIRST TIME ONLY                                            │
│  Run login setup → You log in in Chrome → Session saved     │
└──────────────────────────┬──────────────────────────────────┘
                           ▼
┌─────────────────────────────────────────────────────────────┐
│  EVERY TEST RUN                                             │
│  1. Load saved session                                      │
│  2. Dismiss onboarding popup (if shown)                     │
│  3. Open Manage Expenses URL                                │
│  4. Run 14 tests in one Chrome window                       │
│  5. Reset modals/filters between tests                      │
│  6. Generate HTML report                                    │
└─────────────────────────────────────────────────────────────┘
```

**If session expired:**

```
Tests start → Login page detected → Chrome opens → You log in → Tests continue
```

---

## Project structure

```
UITestAutomation/
├── Configuration/          appsettings.json — URLs, browser, timeouts
├── Core/                   Browser manager, base test, HTML reporting
├── Features/               Gherkin .feature files (Smoke, EdgeCases, Validation)
├── Steps/                  Reqnroll [Binding] step definitions
├── Hooks/                  Reqnroll hooks — shared browser, screenshots, reporting
├── Infrastructure/Helpers/ Navigation, session, modals, onboarding dismiss
├── Locators/               Stable selectors & validation messages
├── PageObjects/            Manage Expenses page, modals, filters, grid
├── Tests/
│   ├── Setup/              One-time manual login test (plain NUnit)
│   ├── Fixtures/           SharedBrowserSession (browser lifecycle)
│   └── Support/            ScenarioState (per-scenario DI state)
├── Validation/             Full-page validator (105 checks)
├── reqnroll.json           Reqnroll configuration
└── TestResults/            Reports, screenshots, logs, session (gitignored)
```

---

## Useful commands

```powershell
# All Manage Expenses tests (14)
dotnet test --filter "Category=ManageExpenses"

# Single test by name
dotnet test --filter "FullyQualifiedName~AmountBelowMinimum"

# Refresh login session
dotnet test --filter "FullyQualifiedName~Manual_LoginOnce_SaveSessionToProfile"

# Run from Visual Studio — open Test Explorer, run by category or name
```

---

## Use this in your own project

### Option A — Copy patterns

Reuse these building blocks in any Playwright + Reqnroll project:

1. **Page Object Model** — `PageObjects/` + `Locators/`
2. **Saved session** — `SessionStorageHelper` + login setup test
3. **Shared browser** — `SharedBrowserSession` driven by `Hooks/ManageExpensesHooks` (`[BeforeTestRun]` / `[AfterTestRun]`)
4. **Per-scenario lifecycle** — `[BeforeScenario]` / `[AfterScenario]` handle prepare, cleanup, screenshot-on-failure, and reporting
5. **Cross-binding state** — `Tests/Support/ScenarioState` shared via Reqnroll DI
6. **HTML report** — `HtmlReportGenerator.Generate()`
7. **Onboarding dismiss** — `OnboardingDismissHelper` for blocking popups

### Option B — Add tests here

1. Add a scenario to an existing `.feature` file under `Features/` (or create a new one), tagged `@ManageExpenses`.
2. Reuse existing steps, or add new `[Binding]` step methods under `Steps/` that take `ScenarioState` via the constructor.
3. Call the page objects from `ScenarioState` (`_state.ManageExpensesPage`, `_state.ExpenseEditModalPage`, ...).
4. The hooks handle browser setup, cleanup, screenshots, and the HTML report automatically.

### Option C — Point at another page

1. Update `Configuration/appsettings.json` — `BaseUrl`, paths, timeouts
2. Add locators in `Locators/`
3. Add page objects in `PageObjects/`
4. Write features/steps following the same `Hooks` + `ScenarioState` pattern

---

## Configuration (`Configuration/appsettings.json`)

| Setting | Default | Purpose |
|---------|---------|---------|
| `Headless` | `false` | Set `true` for faster CI runs after session is saved |
| `AutoRecoverSessionOnExpiry` | `true` | Opens Chrome for login when session expires |
| `ManualLoginWaitMinutes` | `10` | Time to complete manual login |
| `StorageStatePath` | `TestResults/auth/hsabank-session.json` | Saved cookies |

More detail: [SESSION_SETUP.md](SESSION_SETUP.md)

---

## Daily checklist

- [ ] Close all Chrome windows before running tests
- [ ] Run `dotnet test --filter "Category=ManageExpenses"`
- [ ] Open `TestResults/Reports/ManageExpenses-Test-Report.html`
- [ ] Re-run login setup if all tests fail in under 1 second

---

## Tech stack

| Tool | Version |
|------|---------|
| .NET | 8.0 |
| Reqnroll (BDD) | 2.4 |
| NUnit (runner) | 4.x |
| Playwright | 1.60 |
| Browser | Google Chrome (channel) |
| Target | HSA Bank Manage Expenses |
