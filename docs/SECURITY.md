# 🔒 Wikiria Security Specification

**Last Updated:** February 16, 2026  
**Security Review Status:** In Progress  
**Target Audience:** Public Distribution

---

## 🎯 Security Philosophy

Wikiria follows the **Principle of Least Privilege**: Run with minimal permissions, never require admin rights, and isolate from both the host system and the game process.

---

## ⚠️ CRITICAL: Desktop App Security vs Web Security

### Key Differences from Web Applications

| Web Security | Desktop Security |
|--------------|------------------|
| Server-side validation critical | Client-side can be modified |
| Credentials stored server-side | No credentials in desktop apps |
| XSS, CSRF, SQLi are main threats | DLL hijacking, privilege escalation, code injection |
| Users can't see backend code | .NET apps easily decompiled |
| Session-based authentication | No authentication in local apps |

**IMPORTANT:** Desktop apps that are local-only (like Wikiria) don't have "users" or "credentials" to protect. The security focus is different!

---

## ✅ CORRECT SECURITY PRINCIPLES FOR WIKIRIA

### 1. **NEVER Request Admin Privileges** ⚡ CRITICAL

**❌ WRONG THINKING:** "Use admin folders so users can't tamper with the app"  
**✅ CORRECT THINKING:** "Run as normal user, use user-writable locations"

**Why Admin is BAD:**
- **Massive attack surface**: If your app has a vulnerability, attacker gets admin access to entire system
- **UAC prompts annoy users**: Nobody wants constant prompts
- **Violates least privilege**: App only needs to show wiki overlay, not system access
- **Makes you liable**: If your app is compromised and has admin, you're responsible for system damage

**What We Do Instead:**
```
✅ Use %APPDATA%\Wikiria\     (User-writable, no admin needed)
✅ Use %LOCALAPPDATA%\         (Local user data)
❌ NEVER %ProgramFiles%\       (Requires admin)
❌ NEVER %SystemRoot%\         (System folder)
❌ NEVER HKLM registry         (System-wide registry)
```

---

### 2. **DLL Hijacking Prevention** ⚡ CRITICAL

**Threat:** Attacker places malicious DLL in app directory, app loads it instead of legitimate DLL.

**Mitigation Strategies:**

#### A. Use Strong Assembly Names (NuGet packages)
```xml
<!-- All our dependencies are signed and from NuGet -->
<PackageReference Include="Microsoft.Web.WebView2" />
<!-- NuGet validates signatures automatically -->
```

#### B. Specify Full Paths for Win32 DLLs
```csharp
// ❌ VULNERABLE:
[DllImport("user32.dll")]

// ✅ SECURE:
[DllImport("user32.dll", SetDllDirectory = "")]  // Search system dirs only

// Even better - use SafeDirectory manifest setting (see app.manifest)
```

#### C. Set SafeDllSearchMode in Manifest
```xml
<!-- In app.manifest - already configured -->
<trustInfo>
  <security>
    <applicationRequestedPrivileges>
      <requestedExecutionLevel level="asInvoker" />
    </applicationRequestedPrivileges>
  </security>
</trustInfo>
```

#### D. Disable Current Directory DLL Search
```csharp
// On app startup, remove current directory from DLL search path
[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
private static extern bool SetDllDirectory(string lpPathName);

// Call with empty string to remove current directory
SetDllDirectory("");
```

---

### 3. **Process Isolation from Terraria** ⚡ CRITICAL

**Threat:** Anti-cheat or anti-malware flags us as malicious if we interact with game process.

**Mitigation:**
```
✅ Separate process (overlay window only)
✅ No memory reading from Terraria
✅ No DLL injection into Terraria
✅ No hooking of Terraria functions
✅ Only standard Windows overlay APIs
❌ NEVER OpenProcess() on Terraria
❌ NEVER WriteProcessMemory()
❌ NEVER ReadProcessMemory()
```

**Implementation:**
- Use Win32 window layering (WS_EX_TOPMOST)
- Global hotkeys via RegisterHotKey (OS-level, not process-specific)
- No game-specific hooks whatsoever

---

### 4. **WebView2 Security** ⚡ HIGH PRIORITY

**Threat:** User navigates to malicious website, XSS, drive-by downloads.

**Mitigation:**

#### A. Navigation Whitelist (IMPLEMENTED)
```csharp
// Only allow Terraria wiki domains
WikiWebView.CoreWebView2.NavigationStarting += (s, e) =>
{
    var uri = new Uri(e.Uri);
    if (!IsAllowedDomain(uri.Host))
    {
        e.Cancel = true;
    }
};
```

#### B. Disable Downloads (IMPLEMENTED)
```csharp
WikiWebView.CoreWebView2.DownloadStarting += (s, e) =>
{
    e.Cancel = true;  // Block all downloads
};
```

#### C. Content Security Policy
```csharp
// TODO: Inject CSP headers
WikiWebView.CoreWebView2.AddWebResourceRequestedFilter("*", 
    CoreWebView2WebResourceContext.All);
```

#### D. Disable Dangerous Features
```csharp
settings.AreDefaultScriptDialogsEnabled = false;  // No alert() popups
settings.IsStatusBarEnabled = false;
settings.AreDevToolsEnabled = false;  // Release builds only
settings.IsBuiltInErrorPageEnabled = false;
```

#### E. Isolate WebView2 User Data
```csharp
// Each user gets isolated WebView2 cache
userDataFolder: Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
    "Wikiria",
    "WebView2Cache"
);
```

---

### 5. **Configuration File Security**

**Threat:** User edits config.json with malicious values.

**Reality Check:** ⚠️ **Config files in %APPDATA% are user-editable by design**

**Mitigation:**

#### A. Validate ALL Config Values
```csharp
public class AppConfig
{
    private double _opacity = 0.95;
    public double Opacity
    {
        get => _opacity;
        set => _opacity = Math.Clamp(value, 0.5, 1.0);  // Enforce valid range
    }
    
    private string _defaultWikiUrl = "https://terraria.wiki.gg";
    public string DefaultWikiUrl
    {
        get => _defaultWikiUrl;
        set
        {
            if (Uri.TryCreate(value, UriKind.Absolute, out var uri) && 
                uri.Scheme == Uri.UriSchemeHttps)
            {
                _defaultWikiUrl = value;
            }
            // Else keep default
        }
    }
}
```

#### B. Never Store Sensitive Data
```
❌ NO passwords in config.json
❌ NO API keys in config.json  
❌ NO tokens in config.json
✅ Only user preferences (theme, hotkey, window size)
```

#### C. Permissions
```csharp
// Set restrictive file permissions (owner-only)
var fileInfo = new FileInfo(ConfigFilePath);
var fileSecurity = fileInfo.GetAccessControl();
fileSecurity.SetAccessRuleProtection(true, false);
// Add only current user with full control
```

---

### 6. **Code Signing** ⚡ RECOMMENDED

**Purpose:** Prevent tampering, establish trust, avoid SmartScreen warnings.

**Implementation:**
```powershell
# Sign with Authenticode certificate
signtool sign /f "certificate.pfx" /p "password" /tr http://timestamp.digicert.com /td SHA256 Wikiria.exe
```

**Benefits:**
- Users can verify app authenticity
- Windows SmartScreen treats signed apps better
- Tampered binaries invalidate signature

**Cost:** ~$100-500/year for code signing certificate from DigiCert/Sectigo

---

### 7. **Code Obfuscation** 

**Question:** Should we obfuscate?

**Answer:** ⚠️ **Probably NOT for open-source project**

**Pros:**
- Harder to reverse engineer
- Hides implementation details
- Deters casual pirates (not applicable here)

**Cons:**
- Breaks debugging and stack traces
- Community can't verify security
- "Security through obscurity" is not real security
- Conflicts with open-source transparency
- Makes bug reports cryptic

**Recommendation for Wikiria:**
```
❌ Do NOT obfuscate open-source version
✅ Focus on secure-by-design instead
✅ Make code auditable and transparent
✅ Use code signing for integrity
```

**If You Still Want Obfuscation:**
- Use ConfuserEx (free) or .NET Reactor (paid)
- Only obfuscate release builds
- Keep debug symbols separate
- Document that obfuscated version exists

---

### 8. **Memory Protection**

**Threat:** Attacker dumps process memory to extract... what exactly?

**Reality Check:** ⚠️ **Wikiria has NO secrets to protect in memory**

**What's in Memory:**
- User's window preferences
- Wiki URL
- Hotkey settings
- WebView2 cache

**None of this is sensitive!**

**Mitigation:**
```
✅ Don't store sensitive data (we don't have any)
❌ Don't over-engineer memory encryption for non-secrets
✅ Use SecureString only for actual credentials (we have none)
```

**If Future Updates Add API Keys:**
```csharp
using System.Security;

// Store API keys in SecureString
SecureString apiKey = new SecureString();
// Clear from memory ASAP after use
apiKey.Dispose();

// Never log sensitive data
// Never include in error messages
```

---

### 9. **Windows Registry Usage**

**Current Usage:** NONE (we use JSON config file instead)

**Future Registry Usage (if needed):**

```csharp
// ✅ CORRECT: Use HKCU (current user only)
Registry.CurrentUser.CreateSubKey(@"Software\Wikiria");

// ❌ WRONG: HKLM requires admin, affects all users
Registry.LocalMachine.CreateSubKey(@"Software\Wikiria");  // NO!
```

**Recommendation:** Continue using JSON files instead of registry.

**Why JSON > Registry:**
- Portable (can backup/restore easily)
- Human-readable
- No admin required
- Cross-platform compatible
- Easier to debug

---

### 10. **Update Mechanism Security** (Future)

**Threat:** Man-in-the-middle serves malicious update.

**Mitigation:**

#### A. HTTPS Only
```csharp
string updateUrl = "https://api.github.com/repos/user/wikiria/releases/latest";
// NEVER use HTTP for updates
```

#### B. Verify Signatures
```csharp
// Download signature file alongside update
// Verify with public key embedded in app
using var rsa = RSA.Create();
rsa.ImportRSAPublicKey(embeddedPublicKey, out _);
bool valid = rsa.VerifyData(updateBytes, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
```

#### C. Use Established Frameworks
- Squirrel.Windows (with signature verification)
- WixSharp with update checking
- GitHub Releases with checksums

---

### 11. **Input Validation**

**Threat:** User enters malicious hotkey string, URL, or config value.

**Mitigation:**

#### A. Hotkey Validation
```csharp
private static readonly Regex HotkeyRegex = new Regex(
    @"^(Ctrl\+)?(Shift\+)?(Alt\+)?(Win\+)?[A-Z0-9]$",
    RegexOptions.Compiled
);

public void SetHotkey(string hotkey)
{
    if (!HotkeyRegex.IsMatch(hotkey))
    {
        throw new ArgumentException("Invalid hotkey format");
    }
    // Proceed with registration
}
```

#### B. URL Validation
```csharp
public bool IsValidWikiUrl(string url)
{
    return Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && uri.Scheme == Uri.UriSchemeHttps
        && (uri.Host.EndsWith("wiki.gg") || uri.Host.EndsWith("fandom.com"))
        && !uri.Host.Contains("..")  // Path traversal
        && uri.Host.Length < 253;    // DNS limit
}
```

#### C. File Path Validation
```csharp
public bool IsSafePath(string path)
{
    // Prevent directory traversal
    var fullPath = Path.GetFullPath(path);
    var allowedBase = Path.GetFullPath(ConfigDirectory);
    return fullPath.StartsWith(allowedBase);
}
```

---

### 12. **Error Handling & Information Disclosure**

**Threat:** Error messages reveal internal paths, usernames, or implementation details.

**Mitigation:**

#### A. Generic User-Facing Errors
```csharp
// ❌ WRONG - exposes internal details
catch (Exception ex)
{
    MessageBox.Show($"Error: {ex.ToString()}");
}

// ✅ CORRECT - generic message, detailed logging
catch (WebView2RuntimeNotFoundException ex)
{
    Logger.Error($"WebView2 init failed: {ex}");  // Log details
    MessageBox.Show("Could not initialize browser component. Please install WebView2 Runtime.");  // Generic message
}
```

#### B. Sanitize Logs
```csharp
public void LogSafe(string message)
{
    // Remove sensitive patterns
    message = Regex.Replace(message, @"C:\\Users\\[^\\]+", @"C:\Users\***");
    message = Regex.Replace(message, @"token=[^&]+", "token=***");
    File.AppendAllText(logPath, message);
}
```

---

### 13. **Dependency Supply Chain Security**

**Threat:** Compromised NuGet package injects malicious code.

**Mitigation:**

#### A. Lock Package Versions
```xml
<!-- Use exact versions, not wildcards -->
<PackageReference Include="Microsoft.Web.WebView2" Version="1.0.2210.55" />
<!-- NOT: Version="1.0.*" -->
```

#### B. Verify Package Signatures
```powershell
# NuGet automatically verifies Microsoft-signed packages
# Check package signatures manually:
dotnet nuget verify Wikiria.csproj
```

#### C. Regular Dependency Audits
```powershell
# Check for known vulnerabilities
dotnet list package --vulnerable
dotnet list package --outdated
```

#### D. Minimal Dependencies
```
Current dependencies: 5 packages
- Microsoft.Web.WebView2 (Microsoft-signed, trusted)
- PInvoke.User32 (community, audit code)
- PInvoke.Kernel32 (community, audit code)
- Newtonsoft.Json (widely used, audited)
- System.Drawing.Common (Microsoft-signed)

✅ All dependencies justified
❌ Remove unused dependencies
```

---

### 14. **Anti-Debug & Anti-Tampering** (Optional)

**Should We Add?** ⚠️ **NO - conflicts with open-source transparency**

**Tamper Detection (if needed):**
```csharp
// Verify assembly hasn't been modified
var assembly = Assembly.GetExecutingAssembly();
var originalHash = "SHA256-of-original-binary";
var currentHash = ComputeSHA256(assembly.Location);

if (originalHash != currentHash)
{
    MessageBox.Show("This application has been modified and may be unsafe.");
    Environment.Exit(1);
}
```

**Recommendation:** Use code signing instead of runtime checks.

---

## 🛠️ IMPLEMENTATION CHECKLIST

### Phase 1: Immediate Security (Current Sprint)
- [x] Run as normal user (asInvoker manifest)
- [x] Use %APPDATA% for all user data
- [ ] Set DllDirectory to prevent DLL hijacking
- [ ] Add config validation with bounds checking
- [ ] Disable WebView2 devtools in release builds
- [ ] Add comprehensive input validation
- [ ] Sanitize error messages

### Phase 2: Hardening (Next Sprint)
- [ ] Implement strict URL whitelist validation
- [ ] Add CSP headers to WebView2
- [ ] Set restrictive file permissions on config
- [ ] Add integrity checks for config JSON
- [ ] Implement secure update mechanism
- [ ] Add dependency vulnerability scanning

### Phase 3: Distribution (Before Public Release)
- [ ] Sign binary with Authenticode certificate
- [ ] Create installer with signature verification
- [ ] Set up HTTPS-only update channel
- [ ] Publish security policy (this document)
- [ ] Create vulnerability disclosure process
- [ ] Run penetration testing

---

## 🚨 SECURITY INCIDENT RESPONSE

**If vulnerability discovered:**

1. **DO NOT** disclose publicly until patched
2. Create private GitHub security advisory
3. Develop and test fix
4. Release patched version ASAP
5. Notify users via GitHub release notes
6. Update this document with lessons learned

**Disclosure Timeline:**
- Day 0: Receive vulnerability report
- Day 1-7: Investigate and develop fix
- Day 7-14: Test and release patch
- Day 14: Public disclosure with fix available

---

## 📧 SECURITY CONTACTS

**Report vulnerabilities to:** [Your security email]  
**PGP Key:** [If you have one]  
**Response Time:** Within 48 hours

---

## 🎓 LEARNING RESOURCES

### Thick Client Security (for web pentesters)
- [OWASP Desktop App Security Top 10](https://owasp.org/)
- [.NET Security Best Practices](https://learn.microsoft.com/en-us/dotnet/standard/security/)
- [Windows Security Fundamentals](https://learn.microsoft.com/en-us/windows/security/)

### Specific to Wikiria
- DLL Hijacking: https://www.wietzebeukema.nl/blog/hijacking-dlls-in-windows
- Code Signing: https://learn.microsoft.com/en-us/windows/win32/seccrypto/cryptography-tools
- WebView2 Security: https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/security

---

## 📋 SECURITY TESTING PLAN

### Manual Testing
- [ ] Try loading malicious URLs in WebView
- [ ] Try editing config.json with invalid values
- [ ] Try DLL hijacking by placing fake user32.dll in app folder
- [ ] Test with Process Explorer (verify no elevated privileges)
- [ ] Test with Terraria anti-cheat enabled
- [ ] Verify no sensitive data in logs/error messages

### Automated Testing
- [ ] Run OWASP dependency check
- [ ] Scan binary with VirusTotal
- [ ] Test update mechanism for MITM vulnerabilities
- [ ] Fuzzing config file parser

---

**Remember:** Security is a process, not a feature. Review this document regularly as the application evolves!
