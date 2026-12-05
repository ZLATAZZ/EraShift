# Silent audio placeholders

The 14 WAV clips in this directory are newly generated, mono, 16-bit PCM at 16 kHz. Every sample is zero. Four music tracks are 4 seconds long; ten sound effects are 0.25 seconds long. No original audio or external recordings were used.

Each replacement retains the original AudioClip GUID through its .meta file, so existing serialized references in MainMenu, MainGame, and GameAudioConfig resolve without modifying production scripts, the mixer, scenes, or config. Keep each WAV and its .meta together.

Do not import the old MP3s with their original .meta files into this edition: duplicate GUIDs can cause Unity to regenerate one of them. If locally restored originals exist, move the MP3s and their .meta files outside the Unity project before importing this commit.

The placeholders prevent the known all-null playlist recursion by supplying real clips. A Unity import/playthrough is still required to confirm runtime behavior. The game is intentionally silent.
