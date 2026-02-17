# ✅ Pre-Release Security Checklist

Use this checklist before publishing Wikiria to the public.

---

## 🔐 Code Security

- [x] App runs as normal user (no admin required)
- [x] DLL hijacking prevention implemented (`SetDllDirectory("")`)
- [x] All user input validated (hotkeys, URLs, dimensions)
- [x] Config file values automatically sanitized
- [x] WebView2 restricted to whitelisted domains only
- [x] Downloads blocked in WebView2
- [x] Popups blocked in WebView2
- [x] Permissions (camera, mic, location) denied
- [x] DevTools disabled in Release builds
- [ ] Code signed with Authenticode certificate
- [x] Error messages sanitized (no internal paths exposed)
- [x] No hardcoded credentials or API keys
- [x] No interaction with Terraria process memory
- [x] Uses `%APPDATA%` for user data (not `%ProgramFiles%`)

---

## 📦 Dependencies

- [x] All package versions locked (no wildcards)
- [ ] Run `dotnet list package --vulnerable` → No vulnerabilities
- [ ] Run `dotnet list package --outdated` → Review updates
- [x] All dependencies from trusted sources (Microsoft, official NuGet)
- [ ] Dependency audit completed this month

**Commands to run:**
```powershell
dotnet list package --vulnerable
dotnet list package --outdated
dotnet restore --locked-mode  # Verify no unexpected changes
```

---

## 🏗️ Build Configuration

- [x] Release configuration defined
- [ ] DevTools disabled in Release build (verify `#if DEBUG`)
- [ ] Debug symbols stripped from release binary
- [ ] Build optimizations enabled
- [ ] Unnecessary dependencies removed

**Build commands:**
```powershell
dotnet build -c Release
dotnet publish -c Release -r win-x64 --self-contained false /p:PublishSingleFile=true
```

**Verify in code:**
```csharp
// MainWindow.xaml.cs - ConfigureWebView()
#if DEBUG
    settings.AreDevToolsEnabled = true;
#else
    settings.AreDevToolsEnabled = false;  // ← Must be false in release
#endif
```

---

## 🧪 Manual Security Testing

### Test 1: DLL Hijacking
- [ ] Create fake `user32.dll` in output folder
- [ ] Run app → Verify it uses System32 version, not fake one
- [ ] Check with Process Explorer: user32.dll → Path should be `C:\Windows\System32\`

### Test 2: Config Tampering
- [ ] Edit `%APPDATA%\Wikiria\config.json` with invalid values:
  ```json
  {
    "Opacity": 99999,
    "Window": { "Width": -1000, "Height": 999999 },
    "DefaultWikiUrl": "http://malicious.com",
    "GlobalHotkey": "InvalidHotkey123"
  }
  ```
- [ ] Run app → Verify all values are sanitized/reset to defaults

### Test 3: WebView2 Security
- [ ] Try navigating to `https://google.com` → Should be blocked
- [ ] Try navigating to `http://terraria.wiki.gg` → Should be blocked (HTTP not HTTPS)
- [ ] Try downloading a file → Should be blocked
- [ ] Try opening popup → Should be blocked
- [ ] Verify User-Agent contains "Wikiria/1.0"

### Test 4: Privilege Escalation
- [ ] Open Task Manager → Details tab
- [ ] Find `Wikiria.exe`
- [ ] Verify "Elevated" column shows **No**
- [ ] Verify runs without UAC prompt

### Test 5: Process Isolation
- [ ] Run Terraria
- [ ] Run Wikiria
- [ ] Open Process Explorer
- [ ] Verify Wikiria is NOT:
  - Reading Terraria's memory
  - Injecting into Terraria
  - Has no handles to Terraria process

### Test 6: Error Messages
- [ ] Trigger errors (disconnect internet, corrupt config, etc.)
- [ ] Verify no error messages expose:
  - Full file paths (C:\Users\username\...)
  - Stack traces
  - Internal implementation details

---

## 📄 Documentation

- [x] SECURITY.md created and comprehensive
- [x] SECURITY_QUICKREF.md for developers
- [x] SECURITY_EXPLAINED.md for learning
- [ ] README.md updated with security information
- [ ] Vulnerability disclosure policy defined
- [ ] Security contact email specified

**Update README.md with:**
```markdown
## 🛡️ Security

Wikiria is designed with security as a priority:
- ✅ Runs with normal user privileges (no admin required)
- ✅ Process isolation (no game memory access)
- ✅ Strict navigation controls (terraria.wiki.gg only)
- ✅ DLL hijacking prevention
- ✅ Input validation on all user data

For detailed security information, see [SECURITY.md](docs/SECURITY.md)

**Report vulnerabilities:** security@yourproject.com
```

---

## �� Distribution & Deployment

### Installer
- [ ] Create installer (WiX Toolset or Inno Setup)
- [ ] Installer checks for WebView2 Runtime
- [ ] Installer doesn't require admin (unless WebView2 needs it)
- [ ] Uninstaller removes all user data

### Code Signing
- [ ] Purchase code signing certificate (DigiCert, Sectigo)
- [ ] Sign main executable
- [ ] Sign installer
- [ ] Test signature validity

**Sign commands:**
```powershell
# Sign executable
signtool sign /f "certificate.pfx" /p "password" /tr http://timestamp.digicert.com /td SHA256 /fd SHA256 Wikiria.exe

# Verify signature
signtool verify /pa /v Wikiria.exe
```

### GitHub Release
- [ ] Tag version (e.g., v1.0.0)
- [ ] Generate SHA256 checksum of release binary
- [ ] Include checksum in release notes
- [ ] Include security information in release notes

**Checksum command:**
```powershell
Get-FileHash Wikiria.exe -Algorithm SHA256 | Format-List
```

---

## 📊 Automated Scans

### Static Analysis
- [ ] Run Visual Studio Code Analysis
- [ ] Review all warnings
- [ ] No critical/high severity issues

**Enable in .csproj:**
```xml
<PropertyGroup>
  <EnableNETAnalyzers>true</EnableNETAnalyzers>
  <AnalysisLevel>latest</AnalysisLevel>
  <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
</PropertyGroup>
```

### Binary Scanning
- [ ] Upload to VirusTotal → Check results
- [ ] Scan with Windows Defender
- [ ] Scan with other antivirus (optional)

**Expected:**
- ✅ Some false positives possible (overlay apps are suspicious)
- ✅ Code signing reduces false positives
- ❌ If many vendors flag, investigate why

---

## 🌐 Post-Release

### Monitoring
- [ ] Set up GitHub security advisories
- [ ] Enable Dependabot alerts
- [ ] Monitor issue tracker for security reports

### Response Plan
- [ ] Document incident response process
- [ ] Define vulnerability disclosure timeline (90 days standard)
- [ ] Prepare update mechanism for rapid patching

### Regular Maintenance
- [ ] Monthly dependency vulnerability checks
- [ ] Quarterly security review
- [ ] Annual penetration testing (if popular)

---

## 🎯 Final Go/No-Go

**Before public release, ALL of these must be ✅:**

### Critical (Blockers)
- [x] No admin privileges required
- [x] DLL hijacking prevention implemented
- [x] Input validation on all user input
- [x] WebView2 security hardened
- [x] Process isolation from Terraria
- [ ] All automated tests passing
- [ ] No known vulnerabilities in dependencies

### Important (Should Have)
- [ ] Code signing certificate acquired and applied
- [ ] Release binary scanned (VirusTotal, Defender)
- [ ] Manual security testing completed
- [ ] Documentation complete

### Nice to Have (Optional)
- [ ] External security review
- [ ] Penetration testing
- [ ] Bug bounty program (if community grows)

---

## 📧 Security Contacts

**Before release, define:**
- [ ] Security email: security@yourproject.com
- [ ] PGP key for encrypted reports (optional)
- [ ] Expected response time (e.g., 48 hours)
- [ ] Disclosure policy published

**Example disclosure policy:**
```
We take security seriously. If you discover a vulnerability:

1. Email: security@yourproject.com
2. Do NOT disclose publicly until patch is released
3. We will respond within 48 hours
4. We aim to release patches within 14 days
5. We will credit you in release notes (unless you prefer anonymity)

Timeline:
- Day 0: Report received
- Day 0-2: Acknowledgment sent
- Day 2-14: Fix developed and tested
- Day 14: Patch released
- Day 14+: Public disclosure with credit
```

---

## ✅ Sign-Off

**I certify that:**
- [ ] All critical security measures are implemented
- [ ] I have reviewed the code for common vulnerabilities
- [ ] I have tested the security controls manually
- [ ] I am comfortable releasing this to the public
- [ ] I have a plan for handling security reports

**Signed:** _________________  
**Date:** _________________  
**Version:** _________________

---

**Remember:** Security is an ongoing process. Review this checklist before each major release!
