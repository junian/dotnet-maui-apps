# .NET MAUI Apps


The home screen launches these isolated MVVM mini-apps:

- `src/DotnetMauiApps/Todo` — persisted SQLite tasks with search, add/edit/delete, and completion.
- `src/DotnetMauiApps/AudioPlayer` — local audio playback of the original Galway asset.
- `src/DotnetMauiApps/BackgroundVideo` — looping Android-native background video.
- `src/DotnetMauiApps/CustomFont` — bundled Pangolin and Oswald font demonstration.
- `src/DotnetMauiApps/QrScanner` — camera-based QR scanning with copy and contextual actions.
- `src/DotnetMauiApps/FloatingClock` — a live clock in an Android 16:9 Picture-in-Picture window (Android 8+).

Build the current Android target with:

```sh
dotnet build src/DotnetMauiApps/DotnetMauiApps.csproj -f net11.0-android
```

The project intentionally targets Android only today. The feature folders avoid platform-specific UI outside their Android media implementation, leaving a clear path to add iOS, Mac Catalyst, and Windows handlers later.

To publish a signed Android App Bundle, copy `.env.example` to `.env` at the repository root and provide your keystore path, key alias, and both passwords. Relative keystore paths are resolved from the repository root. The `.env` file uses Bash syntax, so quote values with spaces or special characters.

```sh
./publish-android.sh
```

The signed `*-signed.aab` is written to `src/DotnetMauiApps/bin/Release/net11.0-android/publish/`. Keep the keystore and `.env` private and back up the upload key securely. Before publishing an update, increment `ApplicationVersion` in the project file.
