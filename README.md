# DS (Shivam Dynamic) Filee

**A free file converter you use by dragging.**
Hold a key (<kbd>Ctrl</kbd>, <kbd>Option</kbd> on macOS), drag files and drop them on a format in the donut that opens at your cursor.

[Website](https://shivam-dynamic.vercel.app/) · [Download](https://github.com/darshbhalodi/shivam-dynamic-filee/releases/latest) · [Install](#install) · [Command line](#command-line) · [Development](#development)

<p>
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-3C3489" alt="Windows 10 | 11">
  <img src="https://img.shields.io/badge/Linux-x64%20%7C%20ARM64-3C3489" alt="Linux x64 | ARM64">
  <img src="https://img.shields.io/badge/macOS-preview-534AB7" alt="macOS preview">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-6A62C9" alt="MIT license"></a>
</p>

DS Filee is developed by [Shivam Dynamic](https://shivam-dynamic.vercel.app/).

## Install

Download the package for your system from the [latest release](https://github.com/darshbhalodi/shivam-dynamic-filee/releases/latest):

- **Windows**: run the `Setup.exe`.
- **Linux**: unpack the `.tar.gz` and run `./install.sh`.
- **macOS** (preview): open the `.dmg` and drag the app to Applications.

Optional engines (FFmpeg, LibreOffice, Ghostscript, Pandoc, calibre) are downloaded from their official sites the first time a conversion needs them.

## Features

- **A donut at the cursor**: hold a key, drag files and drop them on a format.
  Only formats that fit the files appear.
- **Straight from the browser**: drag a picture, a link to a file or a download out of Chrome, Edge, Firefox or Safari the same way.
  - DS Filee saves it to your Downloads folder (or keeps only the converted file) and converts it.
  - Links are downloaded without your browser's sign-in.
- **One toolbar per file type**, arranged by drag and drop, with presets for:
  - quality, size, DPI
  - PDF pages and compression
  - video and audio
  - output folder and file names
- The built-in **GIF** preset for video targets 12 fps and caps the width at 480 px while keeping the aspect ratio.
  The preset editor lets you change *Playback speed*. Frame rate and resolution are set automatically.
  See [FFmpeg encoding settings](docs/ENGINES.md#ffmpeg).
- **Your own presets**: save the settings you use as presets and share them as files.
- **Sizes for designers**: *Add* in Presets offers ready-made sizes for an Instagram story, a YouTube thumbnail, a LinkedIn post, a website picture (WEBP) and a smaller client preview. Each one fits the picture inside the size without stretching or cropping it.
- **Filee Connect**: send files between your phone and PC over your own Wi-Fi by scanning a QR code. Use it only on a network you trust, because the connection is not encrypted.
- **Two sides to every donut**: press <kbd>Tab</kbd> or turn the mouse wheel while it is open to flip it over to less common formats and tools.
- **Crop before converting**: the Crop slice opens pictures one by one.
  Drag the frame, pick a ratio, and only that part is saved.
- **Many files at once**, in parallel.
  Routes with several steps (HWP → HWPX → DOCX) are found automatically.
- **Watch folders** convert every file that lands in them.
- **Recent conversions** on Home, each with a thumbnail: open the result, or open it with another app.
- **A file list on Home**: turn on *Collect dropped files in a list* in General settings, and files dropped on Home (including those dragged from a browser) wait in a list instead of opening the donut.
  Drag the cards or use Alt+↑ / Alt+↓ to set the order, Delete to remove one, and *Choose action* to open the donut for the list in that order.
  The list empties when that conversion completes.
- **Other ways in**: the right-click menu, a keyboard shortcut, the drop zone and the [`filee` command](#command-line).
- Light and dark themes with your own accent colour and donut opacity, in English, Español, 日本語, 한국어, 简体中文, 繁體中文, Polski, हिन्दी, Русский, العربية (right to left), Português (Brasil), Français, नेपाली, ไทย, Türkçe, Português (Portugal), Deutsch, Italiano, Bahasa Indonesia, Tiếng Việt, বাংলা, فارسی (right to left), Монгол and Українська.

## Formats

| From | To |
|---|---|
| **Images**: JPG, PNG, WEBP, AVIF, TIFF, BMP, GIF, APNG, ICO, ICNS, JPEG XL, JPEG 2000, PSD/PSB, TGA, PPM, HEIC, QOI, DDS, PCX, MNG, CUR, …;<br>camera RAW (CR2, CR3, NEF, ARW, DNG, …), DICOM, OpenEXR, HDR, FITS, SRTM elevation tiles (HGT), CALS raster (CAL, CALS), JPEG XR (Windows), iPhone Live Photo (LIVP), Insta360 INSP, Windows program icons (EXE, DLL), Valve Texture VTF (Source engine, Garry's Mod), Blizzard Texture BLP (Warcraft III, World of Warcraft), animated cursor (ANI) read;<br>GIMP XCF and Paint.NET PDN (layers kept between XCF, PDN and PSD) | any of these (HEIC⁵), GIMP XCF, Paint.NET PDN, VTF, PDF, SVG (traced), resized, grayscale;<br>numbered image sequences → MP4, MOV, MKV, WEBM⁵;<br>Live/Motion Photos (iPhone, Android) → their video (MP4, MOV⁵), and a video → Live Photo (iPhone) or Motion Photo (Android)⁵, experimental |
| **Vector**: SVG, SVGZ, EMF, WMF, AI/AIT<br>EPS, PS¹<br>CDR, VSD, CGM, ODG, FODG²<br>Obsidian Canvas (JSON Canvas), draw.io diagrams (`.drawio`, `.dio`), XMind mind maps (`.xmind`), MOL chemical structures (V2000), embroidery designs (Tajima DST, Janome JEF, Brother PES) read | PDF (vector), PNG and other images,<br>SVG ↔ SVGZ, SVG → DXF/DWG, PDF → EPS/PS¹, SVG → EMF, WMF, ODG²;<br>Obsidian Canvas → its text as Markdown |
| **PDF** | DOCX, XLSX (tables), HWPX, TXT, PNG, JPG, TIFF, CBZ, PPTX (editable slides: text boxes and pictures, or a picture of each page), SVG², PDF/A¹, grayscale¹;<br>merge (in an order you choose first), split (by pages, every N pages, into equal parts or one file per range), page ranges, compress (smaller PDFs) |
| **Documents**: DOCX, DOCM, DOTX, EML, Outlook MSG, Outlook PST;<br>OFD (Chinese e-invoices, official documents), Word backup (WBK: DOCX built in, DOC²), generic backup (BAK, detected from its first bytes) read<br>DOC, ODT, FODT, OTT, RTF, WPS, WPD, Pages, ClarisWorks, MacWrite, T602, …² | PDF, DOCX, HWPX, EPUB, TXT, HTML;<br>DOCX, HTML tables → XLSX, ODS, CSV;<br>MSG → EML; PST → ZIP or folder of EMLs<br>ODT, FODT, OTT² |
| **Spreadsheets**: XLSX, XLSM, XLS, XLSB, XLT, ODS, CSV, TSV;<br>OMV (jamovi) read<br>OTS, FODS, Numbers, ET² | PDF, XLSX, ODS, CSV, TSV, JSON, HWPX, HTML<br>XLT, OTS² |
| **Presentations**: PPTX, PPTM, POTX, POTM, PPSX, PPSM<br>PPT, ODP, OTP, FODP, Keynote² | PDF, PNG, JPG, DOCX, HWPX, Markdown (a section per slide, for reveal.js)<br>OTP² |
| **HWP**: HWP, HWPX | PDF, PNG, DOCX, HWPX ↔ HWP, TXT, Markdown, HTML |
| **Text**: TXT, LOG (also CrossOver .cxlog), script source (PY, PAC, BAT, COMMAND, JSP; read, never run), Arduino and Processing sketches (INO, PDE), Markdown, HTML;<br>MHTML (saved web pages) read<br>reStructuredText, LaTeX, Org, AsciiDoc, Typst, MediaWiki, DocBook, Jupyter, Textile, man, OPML³ | UTF-8 TXT, PDF, DOCX, HWPX, EPUB<br>each other, PPTX slides³ |
| **E-books**: EPUB, KEPUB, MOBI, AZW3, AZW, AZW4, FB2, CBZ, CBR, CB7, HTMLZ, TXTZ<br>LIT, LRF, CHM, PDB, …⁴ | PDF, EPUB, KEPUB (Kobo), DOCX, TXT, HTML, HWPX<br>MOBI, AZW3⁴ |
| **Video**⁵: MP4, MOV, MKV, WEBM, AVI, WMV, FLV, MPEG, Video CD (DAT), TS, M2TS, 3GP, OGV, VOB, …;<br>local HLS playlists (M3U8, unencrypted TS/fMP4 segments in the same folder), Wisenet WAVE / Nx Witness exports (NOV), DVD-Video disc images and folders (ISO, IFO / VIDEO_TS: choose the title, audio and subtitle tracks) read | MP4 (H.264, HEVC, AV1), WEBM, MOV, MKV, AVI, GIF, APNG, WEBP, MP3, M4A, the sound track as it is, 720p, split into parts;<br>subtitle tracks kept (MKV, MP4, MOV, WebM);<br>subtitles (SRT, ASS, WebVTT) |
| **Audio**⁵: MP3, M4A, AAC, WAV, FLAC, OGG, OPUS, WMA, AIFF, AMR, APE, WavPack, TTA, DSD (DSF, DFF), DTS, AC3, E-AC3, …;<br>tracker modules (XM, IT, S3M) read;<br>Standard MIDI files (MID, MIDI) read (built in) | MP3, M4A (AAC, ALAC), M4R (iPhone ringtone), WAV, FLAC, OGG, OPUS, AAC, WavPack, TTA, W64, AC3, E-AC3;<br>MIDI → MusicXML sheet music (built in) |
| **Subtitles**: SRT, ASS/SSA, WebVTT, SAMI (SMI), LRC, KRC, TTML, MicroDVD, SCC;<br>Blu-ray picture subtitles (SUP) and a DVD image's (ISO) read (with OCR) | each other as UTF-8 (Korean CP949 files read correctly);<br>SUP and DVD (ISO) subtitles → SRT, ASS, WebVTT and the other text formats (with OCR) |
| **Archives**: ZIP, ANSYS Workbench (WBPZ), AI agent skills (SKILL), 7Z, RAR, TAR, TAR.GZ, TAR.BZ2, TAR.XZ, TAR.ZST, GZ, ZST, ISO, CAB, DMG, ALZ, EGG, Garry's Mod addon (GMA), Valve pak (VPK), files packed into a Source map (BSP), …;<br>JAR, NuGet (NUPKG), Android packages (APKS, XAPK, APKM, AAB), Adobe extensions (ZXP), Windows app packages (MSIX, APPX), Windows Installer packages (MSI), BIN/CUE (one data track) read | extract, ZIP, 7Z, TAR, TAR.GZ, GMA;<br>any files → one ZIP; folders → ZIP, ISO (Joliet or UDF 2.01), GMA; BIN/CUE → ISO;<br>a ZIP of pictures → CBZ, a RAR → CBR, as they are |
| **CAD**: DWG, DXF<br>Gerber PCB layers (GBR, GTL, GBL, GTO, …) read;<br>G-code of 3D printers and CNC machines (GCODE, GCO, NGC) read | PDF, SVG, PNG, DWG ↔ DXF;<br>G-code → toolpath (from above or isometric) or the slicer's preview |
| **Fonts**: TTF, OTF, WOFF, WOFF2, EOT;<br>FON (Windows bitmap fonts) read | each other;<br>FON → one font per size |
| **Data**: JSON, JSON Lines, YAML, TOML, XML<br>Access database (Jet 4 `.mdb`) read<br>Sogou Pinyin dictionaries (`.scel`) read<br>vCard, iCalendar<br>Color palettes: GIMP (GPL), Adobe Color Table (ACT);<br>PAL (raw, JASC, RIFF) read<br>NEXUS, FASTA, PHYLIP (sequence alignments)<br>Final Cut Pro X timelines (FCPXML 1.6–1.11) read | each other, CSV and XLSX (tables);<br>MDB → JSON (one object keyed by table name);<br>Sogou dictionaries → word list (TXT), Rime dictionary (YAML);<br>vCard, iCalendar ↔ CSV;<br>palettes → GPL, ACT, HEX list (TXT, JSON), swatch picture (PNG, SVG, PDF, …);<br>NEXUS, FASTA, PHYLIP ↔ each other;<br>FCPXML → Final Cut Pro 7 XML (.xml for Premiere Pro / DaVinci Resolve) |
| **3D models**: GLB, glTF, STL, OBJ (+ MTL), 3MF, PLY, studiomdl data (SMD);<br>FBX, 3DS, Source engine model (MDL, with its VTF textures) read | each other, PNG preview;<br>MDL → QC + SMDs (decompiled, with physics and animations) |
| **Geospatial vectors**: Shapefile, GeoJSON, KML, KMZ, GPX, RTZ (ECDIS)<br>CSV with coordinates; Garmin FIT, OpenStreetMap (.osm), GeoPackage (.gpkg) read | each other and CSV / XLSX / JSON;<br>projected data (UTM, Web Mercator, Lambert, Albers) comes out as WGS 84 longitude / latitude |

Unmarked formats work out of the box, without Office, Hancom Office or LibreOffice.
Marked ones need an optional engine, downloaded only when needed: ¹ Ghostscript, ² LibreOffice, ³ Pandoc, ⁴ calibre, ⁵ FFmpeg ([details](docs/ENGINES.md)).

## Command line

The `filee` command uses the same engines and presets as the app (Setup or `install.sh` adds it).

```
filee convert photo.heic --to jpg
filee convert *.png --to webp --quality 80 -o converted
filee watch D:\Inbox --to pdf --move-originals
```

Run `filee help` for every command and option.

## Development

Build with the .NET 10 SDK on Windows, macOS or Linux:

```bash
git clone https://github.com/darshbhalodi/shivam-dynamic-filee.git
cd shivam-dynamic-filee
pwsh build/fetch-engines.ps1 -Only rhwp,pandoc   # optional engines
dotnet run --project src/Filee.App
dotnet test
```

[Architecture](docs/ARCHITECTURE.md) · [Engines](docs/ENGINES.md) · [Adding a converter](docs/ADDING-A-CONVERTER.md) · [Adding a language](docs/ADDING-A-LANGUAGE.md) · [Contributing](CONTRIBUTING.md)

## Privacy

DS Filee converts files on your own computer and never uploads them.
It goes online only to check for updates, to download an optional engine you install, to fetch a file you drag from a browser.

## License

MIT. See [LICENSE](LICENSE). Third-party libraries and engines are listed in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
