# Verity

Verity is a Gorilla Tag mod. It adds an AI robot that follows you, listens to you, and talks back. It is a public remake of my old private Verity mod.

## Credits

- **Me**: this public remake, and the original private Verity mod.
- **ThatMob**: made Verity and the Verity horror idea.
- **SuperCatCraze**: the Verity YouTuber version is a fork of my private mod, made for the Gorilla Tag modding server competition.

This is a fan mod. It is not made by ThatMob.

## Install

1. Install BepInEx and Utilla for Gorilla Tag.
2. Get `Verity.dll` and `Utilla.dll` from https://github.com/sirkingbinx/Utilla/releases/latest and put them in `Gorilla Tag/BepInEx/plugins/`.
3. Start Gorilla Tag once. This makes the config file.
4. Open `Gorilla Tag/BepInEx/config/org.blepgames.verity.cfg`.
5. Get a free Groq key at <https://console.groq.com/keys> and paste it into `GroqApiKey`.
6. Save the file and start the game again.

## How to use

1. Open the Utilla gamemode picker.
2. Pick **Verity** and join a room.
3. Turn on Windows Speech to Text if you want to talk to it.
4. Say **"Hey Verity"** and then whatever you want. It hears its name anywhere in the sentence.
5. Verity shows up in front of you, follows you, and answers out loud.

Verity only runs in the Verity gamemode. Leave the gamemode and it stops listening and goes away.

Fish Audio voice is optional. Put a key in `FishAudioApiKey` to use it. Leave it blank and Verity uses the Windows voice instead.

## Problems

- Windows stops listening after quiet time. Verity turns it back on by itself. If it still cannot hear you, turn on Windows Speech Recognition and Online speech recognition in Windows Settings, then check your mic.
- No answer? Check `GroqApiKey` is filled in and the game has internet.
- Look at the BepInEx console for errors.

## License

MIT. See [LICENSE](LICENSE).
