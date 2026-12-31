# Separate Brush Sizes

A mod for Cities: Skylines (the first game). Each brush tool remembers its own brush size and strength.

[Extra Landscaping Tools](https://steamcommunity.com/sharedfiles/filedetails/?id=502750307) has one brush panel for trees, props and terrain, so a size set for one tool carries over to the next. With this mod, every tool goes back to the size and strength last used with it.

## What it remembers

Trees, props, shift, level, soften, slope, ditch and sand. Sizes are kept between sessions and shared by all cities. The mod's options have a button to reset them.

It works in cities only, not in the map or asset editors, and stores nothing in the save. Brush shape is still shared between tools.

## Building

You need Windows with .NET Framework 3.5, and the game installed. In PowerShell:

```powershell
.\test.ps1      # runs the logic tests, does not need the game
.\build.ps1     # compiles the mod against the game's files
.\install.ps1   # copies it to your local Mods folder (close the game first)
```

If the game is not in the default Steam folder:

```powershell
.\build.ps1 -Game 'D:\SteamLibrary\steamapps\common\Cities_Skylines'
```

## How it works

- `BrushWatcher` checks which tool is active each frame.
- `BrushSwitcher` restores a tool's values when it is picked, and records changes while it is in use.
- `GameBrushSliders` moves the sliders in the game's own brush panel, so no methods are patched.
- `DitchFlag` tells ditch apart from shift, which are the same tool inside the game.
- `BrushMemory` loads and saves `SeparateBrushSizes.xml` in the game's settings folder.

## License

[MIT](LICENSE)
