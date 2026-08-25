# Verity

Verity is a public remake of my older private Verity mod for Gorilla Tag. It adds an AI companion that can follow the player, react to the game, and speak using optional Fish Audio or Windows text to speech.

## Credits

- **Me**: Public remake and original private Verity mod.
- **ThatMob**: Creator of Verity and the original Verity horror concept.
- **SuperCatCraze**: The Verity YouTuber version is a fork of my private Verity mod.
-  It was made for the Gorilla Tag modding server competition.

This project is an independent fan remake. It is not an official ThatMob release.

## Installation

1. Install BepInEx and Utilla for Gorilla Tag.
2. Copy `Verity.dll` and `Utilla.dll` from https://github.com/sirkingbinx/Utilla/releases/latest into `Gorilla Tag/BepInEx/plugins/`.
3. Start Gorilla Tag once so BepInEx creates the config file.
4. Open `Gorilla Tag/BepInEx/config/org.blepgames.verity.cfg`.
5. Add your Groq API key to `GroqApiKey`. Create a key at <https://console.groq.com/keys>.
6. Save the config and restart Gorilla Tag.

## How to use

1. Open the Utilla gamemode selector.
2. Choose **Verity** and join the room.
3. Make sure Windows Speech to Text is enabled if you want to use voice input.
4. Say **“Hey Verity”** followed by a question or sentence. Verity detects its name anywhere in the sentence.
5. Verity will appear in front of you, follow you, and answer with voice.

Fish Audio is optional. Add a Fish Audio API key to `FishAudioApiKey` to use the configured voice ID. If the key is blank, Verity falls back to Windows TTS.

Verity only runs while the Verity gamemode is active. Leaving the gamemode stops speech recognition and removes Verity.

## Troubleshooting

- Speech recognition sessions can end after a period of silence. Verity restarts them automatically. If it still does not hear you, enable Windows Speech Recognition and Online speech recognition in Windows Settings, then check your microphone.
- If Verity does not answer, check that `GroqApiKey` is filled in and that the game has an internet connection.
- Check the BepInEx console for errors after launching the game.
