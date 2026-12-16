# Security policy

## Supported versions

Only the [latest release](https://github.com/darshbhalodi/shivam-dynamic-filee/releases/latest) of DS (Shivam Dynamic) Filee gets security fixes. Please check that
the problem is still there in the latest release before you report it.

## Reporting a vulnerability

Please don't open a public issue for a security problem.

Report it privately with **[Report a vulnerability](https://github.com/darshbhalodi/shivam-dynamic-filee/security/advisories/new)** on the repository's Security tab.

Include the DS Filee version, your operating system, what an attacker can do and the steps or file that show it. If a
crafted file triggers it, attach the file, or say how to make one.

## Scope

In scope:

- DS Filee itself: the app, the CLI, Setup, the context menu and Explorer menu, watch folders, Filee Connect.
- Files that make DS Filee do more than convert them, such as writing outside the output folder, running code, or
  reading files they shouldn't.
- How DS Filee downloads and checks updates and engines.

Out of scope:

- Bugs in the engines (FFmpeg, LibreOffice, Ghostscript, Pandoc, rhwp, 7-Zip and others). Report those to their
  projects.
- Attacks that need someone who can already run programs as you on your computer.

## How downloads are checked

- **Updates:** an installed copy downloads the new installer (Windows) or package (Linux) from this repository's GitHub
  Releases and checks its SHA-256 against the release's `SHA256SUMS` file before it runs it. Once an update key is set
  (`FileeUpdatePublicKey` in `Directory.Build.props`, made with `build/new-update-key.ps1`), the `SHA256SUMS` file must
  also carry a valid signature made with that key.
- **Engines:** every engine comes from the official location pinned in
  [`engines.json`](src/Filee.Engines/Infrastructure/engines.json), with its SHA-256 and size. A download that doesn't
  match is discarded.

DS Filee converts files on your own computer and never uploads them.
