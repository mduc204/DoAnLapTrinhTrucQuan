# Run under the same Windows account that runs the WinForms app.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Security
$email = (Read-Host 'Dia chi Gmail gui OTP').Trim()
if ([System.Net.Mail.MailAddress]::new($email).Address -ne $email -or $email -notmatch '@') {
    throw 'Dia chi email khong hop le.'
}
$secret = Read-Host 'Mat khau ung dung Google (16 ky tu, khong dung mat khau dang nhap)' -AsSecureString
$ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secret)
try {
    $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr).Replace(' ', '')
    if ($password.Length -ne 16) { throw 'Mat khau ung dung can 16 ky tu.' }
    $bytes = [Text.Encoding]::UTF8.GetBytes($email + [char]10 + $password)
    $encrypted = [Security.Cryptography.ProtectedData]::Protect(
        $bytes, $null, [Security.Cryptography.DataProtectionScope]::CurrentUser)
    $dir = Join-Path $env:LOCALAPPDATA 'MocCafe'
    [IO.Directory]::CreateDirectory($dir) | Out-Null
    [IO.File]::WriteAllBytes((Join-Path $dir 'gmail.dat'), $encrypted)
    Write-Host 'Da luu cau hinh Gmail cho tai khoan Windows hien tai.'
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)
    $secret.Dispose()
    if ($bytes) { [Array]::Clear($bytes, 0, $bytes.Length) }
    $password = $null
}
