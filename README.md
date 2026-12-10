[![GitHub release](https://flat.badgen.net/github/release/FrikandelbroodjeCommunity/FrikanUtils/)](https://github.com/FrikandelbroodjeCommunity/FrikanUtils/releases/latest)
[![LabAPI Version](https://flat.badgen.net/static/LabAPI%20Version/v1.1.6)](https://github.com/northwood-studios/LabAPI)
[![License](https://flat.badgen.net/github/license/FrikandelbroodjeCommunity/FrikanUtils/)](https://github.com/FrikandelbroodjeCommunity/FrikanUtils/blob/master/LICENSE)

# About FrikanUtils

FrikanUtils was a plugin developed to help fill the gaps in LabAPI. 
It functions as a library to build plugins on and only has minimal features by itself.

Since the plugin was initially developed with only the Frikandelbroodje Community servers in mind, 
some things may work in a _special_ way. 
But the plugin has allowed us to make developing our plugins and maintaining our servers easier.

# Installation

The installation differs a bit depending on whether you just want to install it on your server, 
or also want to develop plugins with it.

## For server hosts

Download the latest `FrikanUtils.dll` from the [release page](https://github.com/FrikandelbroodjeCommunity/FrikanUtils/releases/latest) 
and place this in the plugin folder for your server.

> [!NOTE]
> This DLL already contains all [modules](#modules), each module will only be enabled when the requirements for that module are met.

The plugin allows for a lot of customization, and you can enable/disable certain systems and modules to prevent conflicts with other plugins. Keep in mind, plugins that depend on these systems may not work. For a full overview of what can be enabled/disabled, view the 
[server owner documentation](https://github.com/FrikandelbroodjeCommunity/FrikanUtils/wiki/Server-owner-guides).

## For developers

Download the latest `FrikanUtils.dll` from the [release page](https://github.com/FrikandelbroodjeCommunity/FrikanUtils/releases/latest)
and place this in the plugin folder for your server.

Download the latest `FrikanUtils_Dependency.dll` from the [release page](https://github.com/FrikandelbroodjeCommunity/FrikanUtils/releases/latest) 
and add this as dependency to your project.

> [!WARNING]
> `FrikanUtils_Dependency` contains the logic and all [modules](#module), `FrikanUtils` ships the dependency DLL and adds a plugin starter.
>
> Using `FrikanUtils_Dependency` on the server means the plugin does not start.
>
> Using `FrikanUtils` as your dependency will not work.

For information on how to use FrikanUtils to develop your plugin, view the 
[developer documentation](https://github.com/FrikandelbroodjeCommunity/FrikanUtils/wiki/Developer-guides).

The plugin allows for a lot of customization, and you can enable/disable certain systems and modules to prevent conflicts with other plugins. Keep in mind, plugins that depend on these systems may not work. For a full overview of what can be enabled/disabled, view the
[server owner documentation](https://github.com/FrikandelbroodjeCommunity/FrikanUtils/wiki/Server-owner-guides).

# Modules

| Module                                         | Features                                                                                                                                                                                                                                                                                                                                                                                                                                                      | Requirements  |
|------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|---|
| Main module          | **This is the base module, and is always enabled.**<br/> - Custom remote admin dummy actions<br/> - Custom item system<br/> - FileSystem to assist in getting files<br/> - HintSystem to help with hints that need to be displayed permanently<br/> - Custom keycard system to help with modifying custom keycards<br/> - Common implementations for NPCs<br/> - Advanced Server Specific Settings system<br/> - Various additional utilities | **Always enabled.**<br/> Specific features can be disabled in the config.  |
| [Audio](https://github.com/FrikandelbroodjeCommunity/FrikanUtils/wiki/Audio-module)           | Utilities to play audio files in the game<br/> - Play audio through dummies<br/> - Play audio through speakers<br/> - Play audio through a speaker, attached to a player or dummy                                                                                                                                                                                                                                                                             | Requires [NVorbis](https://github.com/NVorbis/NVorbis/releases/tag/v0.10.5).<br/>Must be enabled in the config.  |

# Future plans

Below is a list of features that may be added in the future, with a small description. These future plans are **not** a
promise that something will be implemented.

| Feature              | Description                                                                                                                                                                 |
|----------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Localization         | Allow plugins to register localizations both for their own plugins, but also other plugins, allowing players to choose a language from their Server Specific Settings menu. |
| Bridges              | Add bridge modules that allow FrikanUtils to work together with other SSS or Dummy Action frameworks.                                                                       |
