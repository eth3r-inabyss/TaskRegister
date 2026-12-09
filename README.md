# TaskRegister visual assets

Everything here is generated from the scripts in `src/` and is based on the project's source code and README.

| Folder | Contents |
|---|---|
| `brand/logo/` | Symbol, glyph-only and horizontal lockups (SVG masters, PNG exports) |
| `brand/icons/` | Command keycap icons: `cmd-rt`, `cmd-lt`, `cmd-mt`, `cmd-q` (SVG + PNG) |
| `brand/guidelines.md` | Palette, typography, logo usage |
| `readme/` | `banner.png` / `banner.svg` (1200×300) |
| `social/` | `social-card.png` (1280×640) for the repository's social preview |
| `diagrams/` | `command-loop`, `classes`, `task-states`, `storage` (SVG + PNG) |
| `illustrations/` | `terminal-session` (the README's example session) |
| `src/` | Build scripts |

## Using them in the README

```markdown
<p align="center">
  <img src="assets/readme/banner.png" alt="TaskRegister" width="100%">
</p>

![Command loop](assets/diagrams/command-loop.png)
```

The diagram and banner cards have their own dark background, so they look the same on GitHub's light and dark themes. Prefer the PNGs in the README (they embed the font); the SVGs use live text and fall back to the viewer's monospace font.

Set `social/social-card.png` under **Settings → General → Social preview** in the GitHub repository.

## Rebuilding

Requires Python 3, `cairosvg`, `fonttools`, `pillow`, and the JetBrains Mono fonts (OFL) installed on the system. Put `JetBrainsMono-Regular/Medium/Bold.ttf` in `src/fonts/` (or set `TR_FONT_DIR`), then:

```bash
cd assets/src
python3 build_logo.py && python3 build_graphics.py && python3 render.py
```

## Notes on accuracy

- The terminal mockup reproduces the output documented in the README (English). The application itself currently prints Portuguese text.
- The storage illustration shows an *example state*, not real data.
- Identifiers such as `GestorTarefas` and `RegistarTarefa` are shown exactly as in the code.
