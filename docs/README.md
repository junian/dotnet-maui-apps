# .NET MAUI Apps


The home screen launches these isolated MVVM mini-apps:

- `src/DotnetMauiApps/Todo` — persisted SQLite tasks with search, add/edit/delete, and completion.
- `src/DotnetMauiApps/AudioPlayer` — local audio playback of the original Galway asset.
- `src/DotnetMauiApps/BackgroundVideo` — looping native background video.
- `src/DotnetMauiApps/CustomFont` — bundled Pangolin and Oswald font demonstration.
- `src/DotnetMauiApps/QrScanner` — camera-based QR scanning with copy and contextual actions.
- `src/DotnetMauiApps/FloatingClock` — a live clock in a 16:9 Picture-in-Picture window on supported devices.

Build the current Android target with:

```sh
dotnet build src/DotnetMauiApps/DotnetMauiApps.csproj -f net11.0-android
```

Build for the iOS simulator on a Mac with the iOS workload installed:

```sh
dotnet build src/DotnetMauiApps/DotnetMauiApps.csproj -f net11.0-ios -p:RuntimeIdentifier=iossimulator-arm64
```

Platform-specific implementations live under `src/DotnetMauiApps/Platforms/Android` and `src/DotnetMauiApps/Platforms/iOS`. Picture-in-Picture availability depends on the device and operating system.

To publish a signed Android App Bundle, copy `.env.example` to `.env` at the repository root and provide your keystore path, key alias, and both passwords. Relative keystore paths are resolved from the repository root. The `.env` file uses Bash syntax, so quote values with spaces or special characters.

```sh
./publish-android.sh
```

The signed `*-signed.aab` is written to `src/DotnetMauiApps/bin/Release/net11.0-android/publish/`. Keep the keystore and `.env` private and back up the upload key securely. Before publishing an update, increment `ApplicationVersion` in the project file.
