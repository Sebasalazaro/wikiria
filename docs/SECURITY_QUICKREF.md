# 🛡️ Security Quick Reference

## ✅ Implemented Security Features

### 1. **DLL Hijacking Prevention** ✅
**Location:** `App.xaml.cs` - `OnStartup()`
```csharp
SetDllDirectory("");  // Removes current directory from DLL search path
```
**Impact:** Prevents malicious DLLs in app folder from being loaded

---

### 2. **Input Validation** ✅
**Location:** `Helpers/SecurityValidator.cs`

**Validates:**
- ✅ Hotkey format (Ctrl+Shift+W)
- ✅ URL format (HTTPS only, whitelisted domains)
- ✅ Window dimensions (400-4096 x 300-2160)
- ✅ Opacity (0.5-1.0)
- ✅ Zoom level (50-200%)

**Usage:**
```csharp
if (SecurityValidator.IsValidWikiUrl(url)) { ... }
```

---

### 3. **Config Validation** ✅
**Location:** `Models/AppConfig.cs`

All config properties now have **automatic validation**:
```csharp
public double Opacity
{
    get => _opacity;
    set => _opacity = SecurityValidator.ValidateOpacity(value);  // Always clamped
}
```

**User tampers with config.json?** → Invalid values are sanitized automatically

---

### 4. **WebView2 Security Hardening** ✅
**Location:** `MainWindow.xaml.cs` - `ConfigureWebView()`

**Implemented:**
- ✅ Strict domain whitelist (terraria.wiki.gg only)
- ✅ All downloads blocked
- ✅ All popups blocked
- ✅ All permissions denied (camera, mic, location)
- ✅ DevTools disabled in Release builds
- ✅ Autofill/password save disabled
- ✅ Script dialogs (alert/confirm) disabled

---

### 5. **Error Message Sanitization** ✅
**Location:** `App.xaml.cs`, `MainWindow.xaml.cs`

**Before:**
```csharp
MessageBox.Show($"Error: {ex.Message}");  // Exposes internal paths
```

**After:**
```csharp
SecurityValidator.SanitizeLogMessage(ex.Message);  // Removes C:\Users\username\
MessageBox.Show("An error occurred.");  // Generic message
```

---

### 6. **Process Isolation** ✅
**Location:** Entire codebase

**What we DON'T do:**
- ❌ Read Terraria's memory
- ❌ Inject DLLs into Terraria
- ❌ Hook Terraria's functions
- ❌ Attach debugger to Terraria

**What we DO:**
- ✅ Separate process
- ✅ Standard Windows overlay APIs only
- ✅ OS-level hotkey registration

---

### 7. **Least Privilege Execution** ✅
**Location:** `app.manifest`

```xml
<requestedExecutionLevel level="asInvoker" />
```

**Means:** App runs with **normal user permissions**, never requests admin

**Storage locations:**
- ✅ `%APPDATA%\Wikiria\` (user-writable)
- ❌ Never `%ProgramFiles%` (would require admin)

---

## 🔐 Security Checklist

### Pre-Release Checklist
- [x] DLL hijacking prevention
- [x] Input validation on all user input
- [x] Config validation with bounds checking
- [x] WebView2 hardened (downloads, popups, permissions blocked)
- [x] Error messages sanitized
- [x] Running as normal user (no admin)
- [x] Process isolation from game
- [ ] Code signing certificate (recommended before public release)
- [ ] Dependency vulnerability scan (`dotnet list package --vulnerable`)
- [ ] Manual security testing

### Testing Commands
```powershell
# Check for vulnerable dependencies
dotnet list package --vulnerable

# Check for outdated packages
dotnet list package --outdated

# Build release version
dotnet build -c Release

# Verify no admin required
# Run app and check Task Manager → Details → Elevated: No
```

---

## 🚨 What NOT to Do

### ❌ **DON'T Request Admin**
```csharp
// NEVER do this:
<requestedExecutionLevel level="requireAdministrator" />
```
**Why:** Massive security risk, unnecessary, annoys users

### ❌ **DON'T Store Credentials**
```csharp
// NEVER do this:
public string ApiKey { get; set; }  // In AppConfig
```
**Why:** No credentials needed for local app, nothing to protect

### ❌ **DON'T Interact with Terraria Process**
```csharp
// NEVER do this:
Process.GetProcessesByName("Terraria");
OpenProcess();
ReadProcessMemory();
```
**Why:** Anti-cheat will flag you, unnecessary, violates isolation

### ❌ **DON'T Expose Internal Errors**
```csharp
// NEVER do this:
MessageBox.Show(ex.ToString());  // Exposes stack trace, paths
```
**Why:** Information disclosure, reveals system details

---

## 🧪 How to Test Security

### 1. Test DLL Hijacking Protection
```powershell
# Create fake user32.dll in app folder
echo "malicious" > bin\Debug\net8.0-windows\user32.dll

# Run app - should NOT load the fake DLL
# Verify in Process Explorer: user32.dll comes from System32
```

### 2. Test Config Validation
```json
// Edit %APPDATA%\Wikiria\config.json
{
  "Opacity": 99999,  // Should be clamped to 1.0
  "Window": {
    "Width": 99999,  // Should be clamped to 4096
    "Height": -500   // Should be clamped to 300
  },
  "DefaultWikiUrl": "http://malicious.com"  // Should be rejected
}
```
Run app → All values should be sanitized automatically

### 3. Test WebView2 Security
1. Open app
2. Try navigating to `https://google.com` → Should be blocked
3. Try downloading a file → Should be blocked
4. Check if popups work → Should be blocked
5. View source (Ctrl+U if devtools enabled) → Should see custom User-Agent

### 4. Test Privilege Escalation
1. Run app
2. Open Task Manager → Details tab
3. Find `Wikiria.exe`
4. Check "Elevated" column → Should say **No**

---

## 📚 Security References

- **Desktop App Security:** [OWASP Desktop App Top 10](https://owasp.org/)
- **DLL Hijacking:** [Microsoft Security Advisory](https://learn.microsoft.com/en-us/windows/security/)
- **.NET Security:** [Microsoft Docs](https://learn.microsoft.com/en-us/dotnet/standard/security/)
- **WebView2 Security:** [WebView2 Docs](https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/security)

---

## 🔄 Regular Maintenance

### Monthly Tasks
- [ ] Run vulnerability scanner: `dotnet list package --vulnerable`
- [ ] Check for package updates: `dotnet list package --outdated`
- [ ] Review SECURITY.md for new threats

### Before Each Release
- [ ] Security code review
- [ ] Test all validation functions
- [ ] Verify DevTools disabled in Release build
- [ ] Check for dependency updates
- [ ] Run penetration tests (if applicable)

---

**Last Updated:** February 16, 2026  
**Security Contact:** [Your email for vulnerability reports]
