Localization Unity Package
===

## Description
This package contains right-to-left TextMeshPro text for Persian (`RTLTextMeshPro`), the localized font and shadow material switch (`RTLFontChanger`, `RTLShadowColor`), localization helpers (`LocalizeSetting`, `LocalizeDirectionEvent`, `LocalizeTextAlignmentEvent`) and a setup that prepares the project:

- copies the English, Persian and Turkish fonts, each with its font asset and `Shadow` / `NoShadow` materials, into `Assets/Fonts/<Language>`
- creates the Persian (fa-IR) and English (en-US) locales and the Localization settings: command line, system and specific (fa-IR) locale selectors, project locale fa-IR, Preload All Locales, Initialize Synchronously
- creates the `Fonts` asset table with the keys `Fonts`, `MaterialShadow` and `MaterialNoShadow` for each locale, and labels the Persian font asset `Preload` in Addressables
- imports the TextMeshPro Essentials when they are missing, and sets the English font asset as the TextMeshPro default font and the Persian one as its fallback

## How to use
Copy the link below and add it to your project via Unity Package Manager: [Installing from a Git URL](https://docs.unity3d.com/Manual/upm-ui-giturl.html)
```
https://github.com/sajadimn/noname-oneup-localization.git
```

## Dependencies
Required: `com.unity.localization` (with Addressables), `com.unity.ugui` (TextMeshPro). No Odin: the two localize components have their own inspectors.

## Font material styles — 1.0.1

### 1.0.2 startup correction

1.0.1 could synchronously load localized assets while a text material was being read during a cold Editor/locale preload, blocking Unity. External regression cases LO-43/44 reproduce synchronous loading from material resolution and the getter. Keep material getters read-only; request font/material assets asynchronously, keep the current material while pending, and apply the existing Fonts style once ready. Validation and recovery evidence are recorded in the PR; tests remain outside the package.

Full startup also requires localization initialization to complete before any font/material requests. LO-45 reproduces premature requests during preload; pending or failed initialization retains the existing text material.

Editor previews resolve the same configured asset-table GUIDs directly through AssetDatabase and never initialize the runtime localization preload (LO-46). Loading is deferred during Play Mode transitions. Custom localized asset databases keep their asynchronous resolution behavior.

Use the existing `Fonts` table entries `MaterialShadow` and `MaterialNoShadow`. Their material settings control text effects:

| Language | Shadow | NoShadow |
|---|---|---|
| Persian | Authored shadow, no outline or stroke | No shadow, outline or stroke |
| English | Authored shadow and outline/stroke | No shadow, outline or stroke |

`RTLTextMeshPro.HasShadow` keeps each UI label's choice. `RTLTextMeshPro3D` preserves an existing world's material shadow choice until `HasShadow` is explicitly set; its inspector also exposes the toggle. The policy applies to existing and newly instantiated RTL text, before rendering and after language or material changes. Custom width/dilation overrides are replaced with the selected Fonts material settings. Plain TMP components should be migrated to the corresponding RTL component to receive this enforcement.

`RTLShadowColor` continues to supply per-label outline and underlay colors through shared variants. It does not change outline width or shadow geometry, and a NoShadow label ignores shadow colors. Fonts materials are never modified. The Persian no-outline constraint also protects against a misconfigured Persian source material without modifying that asset. Font/material selection defers safely while the text component or assets are not yet available.

No new dependencies or configuration assets. The original 1.0.0 font payload and its GUIDs are included unchanged; `Fonts~` is explicitly tracked despite the global `*~` ignore rule.

### 1.0.3 Unity 6000.5+ compatibility

`Object.GetInstanceID()` is an error from Unity 6000.5 on. The shared material cache key uses `GetEntityId()` there and keeps `GetInstanceID()` on older versions, so one package version works on both. The Editor input-field controls set `textWrappingMode = NoWrap` instead of the removed `enableWordWrapping = false` (same behavior; the API exists on both versions).

### 1.1.0 Web builds

Web builds can't load texts and fonts synchronously, so the first scene would stay without them. `OneUp/Localization/Create Web Start Scene` creates `Assets/Scenes/WebStart.unity`, a scene that loads the `UI` texts and the `Fonts` of every language first and then opens the next scene of the build. Put it first in web builds only; [noname-oneup-build-pipeline](https://github.com/sajadimn/noname-oneup-build-pipeline) 1.5.0 does that by itself. More text tables are added in the scene's `WebStart` component.

Something else that must be ready before the game, such as a cloud save, can make the scene wait, at most `maxWaitSeconds` (6):
```c#
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
private static void WaitForMySave()
{
    WebStart.WaitFor(() => isLoaded);
}
```
After the wait `WebStart.IsStarting` is false: ignore an answer that comes later.

Android, iOS and the Editor behave as before: the code that changes how texts load is compiled only into web builds, and nothing is added to a project until you create the scene.

## Package validation and distribution

Validation evidence and the review checklist are recorded in the GitHub pull request. Test code and agent instructions are kept outside this package.

Build the release tarball from a clean checkout with `python3 Tools~/build_package.py --output /path/to/output`. It includes package runtime/editor code, fonts, ranges, README, license and package metadata under `package/`. Test code, agent instructions and development tools are excluded from the archive. The builder verifies the version/layout and reports its checksum. Attach the tarball to the GitHub release after PR review and merge.

## Setup
The setup runs by itself after the package is imported, and again whenever something it adds is missing. It never replaces what the project already has:

- a font file is copied only when the project has no file at that path and no asset with its GUID, so you can replace the fonts with your own
- Localization settings, locales and `Fonts` table entries are only added when missing
- the TextMeshPro default font is set only while it is still the stock font

Run `OneUp/Localization/Setup` to repeat it by hand. The menu also sets the Localization and TextMeshPro values listed above on settings that already exist.

A Turkish font is included; its `Fonts` table entries are added when the project has a Turkish (tr-TR) locale.

## Examples

✅️ Text from the `UI` string table
```c#
string title = LocalizeSetting.GetLocalizationString("UI", "TITLE");
```

✅️ Change the language
```c#
await LocalizeSetting.SetLocalizationSetting("fa-IR");
```

✅️ Numbers in the current language
```c#
string coins = LocalizeSetting.GetLocalizationNumber("120");
```

## Credits
Right-to-left text is based on [RTLTMPro](https://github.com/mnarimani/RTLTMPro) (MIT).

Fonts: Fredoka (English) and Lalezar (Persian, Borna Izadpanah) under the [SIL Open Font License](https://openfontlicense.org); Kimberley (Turkish, Ray Larabie) as Larabie Fonts freeware.
