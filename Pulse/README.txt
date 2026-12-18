Pulse 3.1 / Gorilla Tag PC
Connect the headset to SteamVR before starting Gorilla Tag.
Copy Pulse.dll into BepInEx\plugins. The console opens automatically after spawn.
VR starts on the local avatar left wrist. The panel faces the viewer. X toggles the console. Y switches between headset and wrist.
Aim with the right hand and press A. Right stick up/down browses, sideways pages.
Desktop F7 toggles the menu. Mouse click or arrows and Enter select.
STOP ends playback before switching. Ghost changes the local skin during playback.
Edit BepInEx\config\lunor.pulse.menu.cfg with the game closed for Opacity
(15-95) and wrist WidthMM (160-420).

F = 57 FortniteEmoteWheel tracks. C = 68 Colossal Emotes menu entries.
Some titles occur in both libraries. Each requires its respective player.
https://github.com/DeezVrOfficial/FortniteEmoteWheel
https://github.com/gorillatagcheater/Colossal-Emotes
No audio or animation assets included. The wheel may send music through
voice chat. Use a private room. Wheel-specific finger poses are omitted.
Use A instead of trigger to avoid activating Colossal's own controls.
Edit Pulse.cs and rebuild with dotnet build -c Release -p:Game="path to Gorilla Tag".

Credits
Colossal Emotes by ColossusYTTV, hosted by gorillatagcheater.
Upstream main f5c093833f07bbaf3cac39987c42704a1ee23a3e.
FortniteEmoteWheel by Deez.
Pulse is an independent companion. The original creators retain credit
for their players and catalogs. This package contains only Pulse.
