Rate Us Unity Package
===

## Description
This package contains the Rate Us popup: five stars, plus and minus buttons, and Ok. Ok closes the popup; with enough stars (`storeRate`, four by default) it also opens the store rating page of the current marketplace. The package loads its config at start, saves the rated state itself (Save package) and sends its own analytics as one event, `RateUs`: parameter `Show` with the player's level (`Level24`) when the popup opens, and parameter `Star` with the number of stars when the player confirms (`RateUs:Show:Level<n>` and `RateUs:Star:<n>` in GameAnalytics).

## How to use
First, to fix Git Dependencies, copy the link below and add it to your project via Unity Package Manager: [Installing from a Git URL](https://docs.unity3d.com/Manual/upm-ui-giturl.html)
```
https://github.com/sajadimn/noname-oneup-upm-git-dependency-resolver.git
```
Then, copy the link below and add it to your project via Unity Package Manager: [Installing from a Git URL](https://docs.unity3d.com/Manual/upm-ui-giturl.html)
```
https://github.com/sajadimn/noname-oneup-rate-us.git
```

## Dependencies
Required: `noname-oneup-page-manager`, `noname-oneup-event-manager`, `noname-oneup-utility`, `noname-oneup-localization`, `noname-oneup-dotween`, `noname-oneup-marketplace`, `noname-oneup-analytics`, `noname-oneup-save`, `com.unity.localization`, `com.unity.ugui`.

## Setup
On import (or with `OneUp/Rate Us/Setup`) the package adds only what the project does not have yet, and never overwrites a file:
1. Its art, `RateUsAtlas` and the button animation into `Assets/Settings/RateUs/Sprites` and `Assets/Settings/RateUs/Animations`, with their import settings.
2. The `RateUs` prefab into `Assets/Settings/RateUs/Prefabs/Resources/PopUps`, so `PageManager` opens it as `RateUs`.
3. `RateUsConfigs` into `Assets/Settings/RateUs/Resources`. `rateUsLevel` is the level the popup first shows on (24 by default). `storeRate` is the lowest number of stars that opens the store (4 by default).
4. The `OK` and `RATE_US_TITLE` texts (English and Persian) into the project's `UI` table when the key is missing. If the project has no `UI` table, setup creates it in `Assets/Localization/Tables` (English and Persian) first.

## Examples

✅️ Open the popup
```c#
PageManager.Instance.ShowPageByName(RateUsController.PageName);
```

✅️ Send the player's level with the show event (without it the event says `Popup`)
```c#
PageManager.Instance.ShowPageByName(RateUsController.PageName, data: levelNumber);
```

✅️ Decide when to open it
```c#
if (levelNumber >= RateUsController.RateUsLevel && !RateUsController.IsRated)
    PageManager.Instance.ShowPageByName(RateUsController.PageName);
```

✅️ Move an old rated flag from the game's own save, once at boot
```c#
RateUsController.MigrateRated(oldRated);
```

✅️ React to it (optional)
```c#
EventManager.Instance.RegisterGlobalEvent(RateUsController.ConfirmEvent, value => { int stars = (int)value; });
```

✅️ Tests: `RateUsController.UseRateUsLevel(level)` and `UseRated(rated)` override the level and the rated state in memory (pass null to stop); they are cleared when play starts.

✅️ Open the store your own way (for example in tests): set `RateUsController.StoreRate`. When it is null, the popup calls `MarketplaceManager.Instance.GetCurrentMarketplace()?.Rate()`.

## Changelog
- 1.1.1: when the project has no `UI` table, setup creates it in `Assets/Localization/Tables` with English and Persian tables, then adds its texts; a missing English or Persian table in an existing `UI` table is added too.

## Changelog
- 1.2.2: the stars start empty in web builds too (the wait before never finished there).
- 1.2.1: the English title setup adds is «How would you rate this game?» (before, «Give stars to the game»). A title already in the project's `UI` table is not changed.
- 1.2.0: new `storeRate` config: four and five stars open the store by default (before, only five). Analytics are one `RateUs` event with the parameter `Show` or `Star`, not separate event names. The `RateUs:Rate` analytics event is removed.
