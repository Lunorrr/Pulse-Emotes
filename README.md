# Pulse Emotes

A Gorilla Tag fork maintained by Lunorrr. The original [Colossal Emotes](https://github.com/gorillatagcheater/Colossal-Emotes) player, controls, and Unity project are by ColossusYTTV and upstream contributors. The optional FortniteEmoteWheel integration credits [Deez](https://github.com/DeezVrOfficial/FortniteEmoteWheel). Original animation and music rights remain with their creators.

## Controls

The [Pulse console source](Pulse/Pulse.cs) builds into the same DLL as the Colossal player. X toggles the console. Y switches between the left wrist and headset. Aim and press A, or use F7 and the mouse on desktop. The original B menu and V stop shortcut remain available.

The 68 C entries use the Colossal player. The 57 F entries require the separate FortniteEmoteWheel plugin. Some tracks overlap. Music may enter voice chat.

## Build

Use a local Gorilla Tag installation with BepInEx. Run the following from the repository root, adjusting the game path if needed.

```powershell
dotnet build ColossalEmotes.csproj -c Release -p:Game="C:\Program Files (x86)\Steam\steamapps\common\Gorilla Tag"
```

Install only PulseEmotes.dll from bin/Release/netstandard2.1 in BepInEx/plugins. Remove standalone Pulse.dll and ColossalEmotes.dll before using the combined plugin to avoid duplicate loaders. Only use media you have permission to use.

For a compile check without media, add -p:CodeCheck=true. That output cannot play emotes. The standalone console project in Pulse/ is also available for use with an existing player.

## How the original catalog works

Plugin.cs maps each menu name to a lowercase state key with spaces removed. AssetBundleLoader indexes audio by clip name. Playback uses the same key for the animator state and audio lookup. Changing the display text alone does not add a new animation or song. The embedded resource name stays compatible with the upstream loader.

## Original project notes

# Colossal Emotes
![screenshot](modpicture.png)
<br></br>
IIDK emote wheel was becoming really popular, and it was programmed like complete garbage. So I decided to redo it with way more emotes.

# Controls
### PC/Keyboard and mouse
- B (Select Emote)
- V (Stop Emote)
- Scroll Wheel
### Freecam
- WASD
- Space (Up)
- Control (Down)
### VR
- Right Trigger (Select Emote)
- Left Trigger (Stop Emote)
- Right Joystick
### Freecam
- Left Joystick (X, Z)
- Right Joystick (Y)

# Install
Download the latest release
Drag the file ColossalEmotes.dll to your plugins folder
