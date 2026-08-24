# Fluid Combat Reforged

**Fluid Combat Reforged** is a repaired, streamlined, and expanded continuation of the Fluid Combat project for *Mount & Blade II: Bannerlord*.

Reforged began as an effort to restore reliable combat behavior, remove unnecessary legacy functionality, and bring the project forward to newer versions of Bannerlord. The project has since expanded beyond the earlier Lite branch with additional improvements, including expanded controller support and continued maintenance.

## Current Release

* **Mod Version:** v1.0.0
* **Bannerlord Version:** v1.4.7
* **Singleplayer:** Supported
* **Multiplayer:** Not supported

Fluid Combat Reforged uses its own module ID, assembly, namespace, solution, and project identity.

## Features

* Streamlined combat-control implementation
* Fluid attack controls
* Fluid blocking controls
* Keyboard and mouse support
* Expanded controller support for attack and block controls
* Removal of unnecessary legacy functionality
* Compatibility and combat-control fixes
* Updated internal code and project structure for continued development
* MCM integration for supported settings

## Project Lineage

Fluid Combat Reforged continues work that originated with **Fluid Combat by ReaperAnnon**.

ReaperAnnon ended development of the original project and gave permission for the project to be continued.

The original Nexus Mods page is no longer available.

Development later continued through the public **Bannerlord.FluidCombatNext** source project maintained by **joshfreitas1984**.

Fluid Combat Reforged is based on that continuing code lineage and contains subsequent maintenance, compatibility work, restructuring, fixes, streamlining, controller support, and continued development.

### Credits

* **ReaperAnnon** — original Fluid Combat concept and foundation
* **joshfreitas1984** — Bannerlord.FluidCombatNext continuation and source repository
* **Fluid Combat Reforged contributors** — subsequent maintenance, restructuring, compatibility fixes, streamlining, controller work, and continued development

## License and Permissions

Fluid Combat Reforged contains code derived from earlier Fluid Combat development, including code previously distributed through the Bannerlord.FluidCombatNext project under an MIT license.

The applicable upstream license is retained for material that was previously released under that license.

Fluid Combat Reforged-specific additions and original work are not being released under the MIT license.

Unless otherwise expressly stated, original code, modifications, documentation, features, and other material created specifically for Fluid Combat Reforged are All Rights Reserved.

Permission is not granted to redistribute, republish, repackage, port, or incorporate Fluid Combat Reforged-specific material into another project without prior permission.

Nothing in these restrictions is intended to remove or limit rights previously granted for upstream material under its existing license.

## Reforged vs. Fluid Combat Lite

**Fluid Combat Lite** was an intermediate streamlined and repaired branch of the project.

**Fluid Combat Reforged** is its expanded successor.

Reforged retains the streamlined approach while restoring and expanding functionality, including improved controller support and continued compatibility development.

Because the different Fluid Combat versions modify the same combat-control systems, **do not enable more than one version at the same time.**

Do not run these simultaneously:

* Fluid Combat
* Fluid Combat Next
* Fluid Combat Lite
* Fluid Combat Reforged

Only **one Fluid Combat implementation should be enabled at a time**.

## Requirements

Fluid Combat Reforged requires:

* **Harmony**
* **ButterLib**
* **UIExtenderEx**
* **Mod Configuration Menu (MCM)**

The module also depends on standard Bannerlord modules including:

* Native
* Sandbox Core
* Sandbox
* Custom Battle
* StoryMode

Install versions of the external dependencies that are compatible with your Bannerlord installation.

## Installation

### Mod Manager / Vortex

1. Install the required dependencies.
2. Install Fluid Combat Reforged.
3. Enable **Fluid Combat Reforged** in your Bannerlord mod manager or launcher.
4. Make sure all required dependencies are enabled.
5. Launch the game.

### Manual Installation

Extract the Fluid Combat Reforged module into:

```text
Mount & Blade II Bannerlord\Modules\
```

The resulting Fluid Combat Reforged module folder must contain its `SubModule.xml` and compiled binaries in the proper Bannerlord module directory structure.

Enable **Fluid Combat Reforged** in the Bannerlord launcher before starting the game.

## Upgrading from Fluid Combat Lite or Fluid Combat Next

Remove or disable the previous Fluid Combat version before installing Reforged.

Do not install Reforged directly over a different Fluid Combat version unless the previous version has first been removed.

## Compatibility

This release is built specifically for:

**Mount & Blade II: Bannerlord v1.4.7**

Compatibility with other Bannerlord versions should not be assumed.

Updates for newer Bannerlord versions will be developed and tested separately rather than assuming that an older build remains compatible.

## Controller Support

Fluid Combat Reforged expands the combat-control system to provide controller-aware attack and blocking functionality alongside traditional keyboard and mouse input.

Controller support is one of the significant developments that distinguishes Reforged from the earlier Lite branch.

## Development Philosophy

Fluid Combat Reforged is intended to improve and maintain the combat-control system without reintroducing unnecessary complexity.

Development priorities include:

* responsive combat controls;
* stable attack and blocking behavior;
* removal of unnecessary legacy functionality;
* compatibility with supported Bannerlord versions;
* practical keyboard/mouse and controller support;
* maintainable code that can be adapted as Bannerlord changes.

## Version History

### v1.0.0 — Bannerlord v1.4.7

* Initial public release of **Fluid Combat Reforged**
* Reworked and streamlined from the previous Fluid Combat codebase
* Expanded controller support
* Removed unnecessary legacy functionality
* Corrected combat-control and compatibility issues
* Renamed module, assembly, namespace, solution, and project to Fluid Combat Reforged
* Built for Bannerlord v1.4.7

See `changelog.txt` for release history.

## Support and Bug Reports

When reporting a problem, please include:

* Bannerlord version
* Fluid Combat Reforged version
* Harmony version
* ButterLib version
* UIExtenderEx version
* MCM version
* Relevant game logs or crash reports
* Whether the issue occurs with keyboard/mouse, controller, or both
* A list of other combat-related mods being used

Testing with only Fluid Combat Reforged and its required dependencies enabled is particularly useful when identifying mod conflicts.

## Future Development

Fluid Combat Reforged will serve as the actively developed continuation of the project.

The v1.0.0 release targets **Bannerlord v1.4.7**.

After the v1.4.7 release is finalized, tested, published, and preserved, development will move forward to newer Bannerlord versions.
