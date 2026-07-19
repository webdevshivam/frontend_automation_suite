# Browser Session Setup — Log In Once, Test Forever

This framework saves your HSA Bank login in a **dedicated Chrome automation profile**.  
After the one-time setup below, tests open **Manage Expenses directly** without logging in again.

---

## How it works

| Setting | Value | Purpose |
|---------|-------|---------|
| `UsePersistentProfile` | `true` | Reuse cookies/session between runs |
| `UserDataDirectory` | `TestResults/ChromeAutomationProfile` | Where Chrome stores your login |
| `Channel` | `chrome` | Uses your installed Google Chrome |

Configured in: `Configuration/appsettings.json`

---

## One-time setup (do this once)

### Step 1 — Install Playwright browsers (if not done yet)

```powershell
cd "d:\Frontend Automation\UITestAutomation\UITestAutomation"
dotnet build
pwsh bin\Debug\net8.0\playwright.ps1 install
```

### Step 2 — Close all Chrome windows

The automation profile cannot open if Chrome is already using it.

- Close **all** Google Chrome windows before running tests.

### Step 3 — Run the manual login setup test

In **Visual Studio 2022**:

1. Open **Test Explorer**
2. Find `BrowserSessionSetupTest.Manual_LoginOnce_SaveSessionToProfile`
3. Run **only this test**

Or from terminal:

```powershell
dotnet test --filter "FullyQualifiedName~Manual_LoginOnce_SaveSessionToProfile"
```

### Step 4 — Log in when Chrome opens

1. Chrome opens on the **HSA Bank login page**:  
   `https://account.hsabank.com/#/auth/login?partner=15`
2. **You** enter username, password, and OTP/MFA
3. The test **detects automatically** when you leave the login page (up to **5 minutes**)
4. The test navigates to Manage Expenses and saves your session
5. When the test **passes**, you never need to log in again for normal test runs

### Step 5 — Run your normal tests

```powershell
dotnet test --filter "Category=ManageExpenses"
```

Or:

```powershell
dotnet test --filter "FullyQualifiedName~ManageExpenses"
```

Tests go directly to:

`https://account.hsabank.com/#/expense-management/myExpenses`

No login step required.

**Onboarding popups:** If HSA Bank shows a personal-details or “Confirm your security details” screen after login, the framework auto-clicks **Remind me later** (or Skip/Close) so tests can reach Manage Expenses. This uses [Playwright’s recommended pattern](https://playwright.dev/docs/api/class-page#page-add-locator-handler) for HSA Bank.

---

## Daily usage checklist

Before each test run:

- [ ] Close all Chrome windows (automation profile must not be locked)
- [ ] Run tests: `dotnet test` or via Visual Studio Test Explorer

---

## If session expires

HSA Bank may log you out after some time or after a password change. When tests fail on the login page:

1. Close all Chrome windows
2. Re-run `BrowserSessionSetupTest.Manual_LoginOnce_SaveSessionToProfile`
3. Log in again manually
4. Resume normal test runs

---

## Troubleshooting

### Error: "Profile is already in use" / browser fails to launch

**Cause:** Chrome is still open with the automation profile.

**Fix:** Close all Chrome windows and retry.

### Error: Tests still show login page

**Cause:** Setup test was not run, or session expired.

**Fix:** Re-run the setup test from Step 3.

### Error: Chrome not found

**Cause:** Google Chrome is not installed.

**Fix:** Install Chrome, or set `"Channel": ""` in `appsettings.json` to use bundled Chromium instead.

### Tests run slowly one at a time

**Cause:** Persistent profile mode runs tests **sequentially** (`maxParallelThreads: 1`) because one Chrome profile cannot be shared by parallel browsers.

**Fix:** This is intentional for session reuse. For CI without login, disable persistent profile and use storage-state or service credentials instead.

---

## Configuration reference

```json
"Browser": {
  "UsePersistentProfile": true,
  "UserDataDirectory": "TestResults/ChromeAutomationProfile",
  "Channel": "chrome",
  "Headless": false
}
```

| Option | Description |
|--------|-------------|
| `UsePersistentProfile: true` | Reuse saved login (local dev) |
| `UsePersistentProfile: false` | Fresh browser every test (CI / no saved session) |
| `UserDataDirectory` | Absolute or relative path to Chrome profile folder |
| `Headless: false` | Required for manual login setup; can set `true` after session is saved if Chrome supports it for your account |

---

## Security note

The profile folder `TestResults/ChromeAutomationProfile` contains your session cookies.  
Do **not** commit it to git. It is listed in `.gitignore`.
