param([Parameter(Mandatory)][string]$Checksums)
$ErrorActionPreference='Stop'
$p=[Security.Cryptography.CspParameters]::new(24)
$p.KeyContainerName='ADHDPlus.Release.2026'
$p.Flags=[Security.Cryptography.CspProviderFlags]::UseExistingKey
$key=[Security.Cryptography.RSACryptoServiceProvider]::new($p)
try {
    $expected=(Get-Content "$PSScriptRoot/../desktop/app/update-key.txt" -Raw).Trim()
    if([Convert]::ToBase64String($key.ExportParameters($false).Modulus) -cne $expected){throw 'Wrong signing key'}
    $file=(Get-Item -LiteralPath $Checksums).FullName
    $data=[IO.File]::ReadAllBytes($file)
    $signature=$key.SignData($data,'SHA256')
    if(!$key.VerifyData($data,'SHA256',$signature)){throw 'Invalid signature'}
    [IO.File]::WriteAllBytes("$file.sig",$signature)
} finally { $key.Dispose() }
