<#
.SYNOPSIS
  Prints the public key of an existing update key (made by build/new-update-key.ps1), for FileeUpdatePublicKey in
  Directory.Build.props. Use it when the public key printed at creation was lost. The private key is only read.

.EXAMPLE
  pwsh build/show-update-public-key.ps1 -PrivateKeyPath C:\Users\me\Documents\DSFilee-keys\dsfilee-update.pem
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string]$PrivateKeyPath
)

$ErrorActionPreference = 'Stop'
$target = [IO.Path]::GetFullPath($PrivateKeyPath, (Get-Location).Path)
if (-not (Test-Path -LiteralPath $target -PathType Leaf)) { throw "$target does not exist." }
$pem = Get-Content -LiteralPath $target -Raw

$key = [Security.Cryptography.ECDsa]::Create()
try {
    if ($pem -match 'BEGIN ENCRYPTED PRIVATE KEY') {
        $passphrase = [Net.NetworkCredential]::new('', (Read-Host 'Passphrase for the private key' -AsSecureString)).Password
        try { $key.ImportFromEncryptedPem($pem, $passphrase) }
        catch [Security.Cryptography.CryptographicException] { throw 'Wrong passphrase (or the file is not an update key).' }
    }
    else {
        $key.ImportFromPem($pem)
    }
    if ($key.KeySize -ne 256) { throw "$target is not a P-256 key." }
    $publicKey = [Convert]::ToBase64String($key.ExportSubjectPublicKeyInfo())
}
finally {
    $key.Dispose()
}

Write-Host 'public key, for <FileeUpdatePublicKey> in Directory.Build.props:'
Write-Output $publicKey
