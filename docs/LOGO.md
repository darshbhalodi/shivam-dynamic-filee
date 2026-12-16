# The logo and the icons

DS Filee's logo is the Shivam Dynamic "DS" mark, the same as the company website's icon
(https://shivam-dynamic.vercel.app/icon.svg): a navy (`#1B3A8C`) rounded tile with a cream (`#F1EBE1`) ring and "D"
and an orange (`#FFAE21`) "S". `filee.svg` is the source; the PNG and ICO are rendered from it, see below. When the
company mark changes, copy the website's icon into `filee.svg` and render the files again.

| File | What it is | Used for |
|---|---|---|
| `src/Filee.App/Assets/Icons/filee.svg` | **The source artwork.** Start here. | Source for the other two files |
| `src/Filee.App/Assets/Icons/filee.png` | 512 px export of the SVG | About page, main window header, What's New header, dialogs, the Linux installer icon, and the macOS app icon (`build/build-portable.ps1` scales it into the `.icns`) |
| `src/Filee.App/Assets/Icons/filee.ico` | Several sizes in one file, see below | Window, taskbar and tray icons, and the `.exe` icons of Filee, Setup and the CLI |
| `src/Filee.App/Assets/Icons/filee-menubar.svg` | One-colour tile with the ring and monogram cut out | Source for the menu bar PNG |
| `src/Filee.App/Assets/Icons/filee-menubar.png` | 64 px export of `filee-menubar.svg`, cropped to the drawing | The macOS menu bar icon, unless **Show the menu bar icon in colour** is on |

The folder `src/Filee.App/Assets` is embedded into the app, so keep other files (notes, working files) out of it.

## The `.ico` frames

`filee.ico` must contain **256, 64, 48, 32, 24 and 16 px** (128 px is welcome too). Windows picks the frame that fits the
size it needs (16, 24, 32 and 48 px at 100 to 200 % display scaling) and shrinks a bigger one when a size is missing,
which blurs it. The 24 px frame is the one used at 150 % scaling (title bar, Explorer's details view, the Start menu
list). All frames are scaled down (Lanczos) from a 1024 px rendering of `filee.svg`.

To render the SVG without extra tools, use Edge or Chrome headless, then scale with Pillow:

```powershell
msedge --headless=new --default-background-color=00000000 --window-size=1024,1024 --screenshot=logo-1024.png file:///C:/path/filee.html
```

(`filee.html` shows `filee.svg` as a 1024 px image on a page with no margin: without that, the browser's default 8 px
page margin shifts the tile and cuts off its right and bottom corners.)

## The macOS menu bar icon

macOS shows `filee-menubar.png` as a template image: it uses only the alpha and paints it white on a dark menu bar and
black on a light one. So the PNG is black on transparent, with no other colours or half-transparent shading meant to
be seen. The ring and monogram are cut out of the tile with slightly wider strokes than in `filee.svg`, which keeps
them open at the menu bar's 18 pt. Avalonia scales the image to the menu bar height, so crop the export to the drawing with only a
pixel or two of margin.

## The logo drawn in code

The animated logo in the Setup window (Welcome, Progress and Uninstall screens) is not an image.
`src/Filee.Setup/Controls/DonutLogo.cs` draws it from the SVG's path data and colours, so it can assemble itself. When
`filee.svg` changes, update the paths and colours in `DonutLogo.cs` to match, or Setup shows the old logo.