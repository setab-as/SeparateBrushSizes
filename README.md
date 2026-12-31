# Separate Brush Sizes

![Separate Brush Sizes: trees, terrain and props each with their own size](workshop/PreviewImage.png)

A mod for Cities: Skylines (the first game). Each brush tool remembers its own brush size and strength.

**[Subscribe on the Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3866893783)**

[Extra Landscaping Tools](https://steamcommunity.com/sharedfiles/filedetails/?id=502750307) has one brush panel for trees, props and terrain, so a size set for one tool carries over to the next. With this mod, every tool goes back to the size and strength last used with it.

## What it remembers

Trees, props, shift, level, soften, slope, ditch and sand. Sizes are kept between sessions and shared by all cities. The mod's options have a button to reset them.

It works in cities only, not in the map or asset editors, and stores nothing in the save. Brush shape is still shared between tools.

## How it works

- `BrushWatcher` checks which tool is active each frame.
- `BrushSwitcher` restores a tool's values when it is picked, and records changes while it is in use.
- `GameBrushSliders` moves the sliders in the game's own brush panel, so no methods are patched.
- `DitchFlag` tells ditch apart from shift, which are the same tool inside the game.
- `BrushMemory` loads and saves `SeparateBrushSizes.xml` in the game's settings folder.

## License

[MIT](LICENSE)
