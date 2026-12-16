# DS Filee: owner checklist

What is left for the owner of DS (Shivam Dynamic) Filee to do by hand. Everything else in the rebrand is done in the code.

## 1. Create the update key (needed before the first release)

Releases refuse to update without signed checksums once a public key is set. Run this in a normal PowerShell 7 window
(not inside an editor's terminal), and choose a passphrase you will remember:

```powershell
pwsh -NoProfile -File A:\Project\Filee-main\Filee-main\build\new-update-key.ps1 -PrivateKeyPath C:\Users\darsh\Documents\DSFilee-keys\dsfilee-update.pem
```

- Keep the `.pem` file and its passphrase private and backed up. Never commit them.
- Put the printed **public** key into `FileeUpdatePublicKey` in `Directory.Build.props`.

## 2. Code-signing certificate (optional, recommended)

Without one, Windows SmartScreen warns people who download the Setup. With one, set `FileeExpectedPublisher` and
`FileeExpectedIssuer` in `Directory.Build.props` and pass `-CertificateThumbprint` to `build/sign-release.ps1`.
Without one, `sign-release.ps1` still works: it releases the Windows files unsigned and signs only the checksums.

## 3. Publishing a release

1. Add a `## <version>` section to `CHANGELOG.md` and set `<Version>` in `Directory.Build.props`.
2. Push a tag: `git tag v1.0.0` then `git push origin v1.0.0`. The Release workflow builds and drafts the release.
3. Run `pwsh build/sign-release.ps1 -Version 1.0.0 -UpdateKey <path to .pem> -Publish`.

## 4. Optional hosting of your own

- **Preset gallery**: hidden in DS Filee (the buttons on the Presets page). It needs a server of your own.
- **Engine download mirror**: off. Engines download from their official sites. To add a mirror, set `MirrorRoot` in
  `UpdateService` and the mirror in `EngineInstaller`, and pass `-Mirror` to `sign-release.ps1`.

## 5. Pictures still showing the old design

- Screenshots in `docs/media/` and the What's New slides in `src/Filee.App/Assets/WhatsNew/` show the original Filee.
  Replace them with screenshots of DS Filee when you have them.

## 6. Windows 11 Explorer menu package

The sparse package for the Windows 11 right-click menu (`src/Filee.ExplorerMenu`, built by `build/build-explorer-menu.ps1`) still uses the original
package name and CLSID. Changing them needs the native menu DLL rebuilt with Visual Studio and the package re-signed.
Until then, install DS Filee on PCs that don't also have the original Filee installed.
