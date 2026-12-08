# .NET MAUI Apps


The home screen launches these isolated MVVM mini-apps:

- `src/DotnetMauiApps/Todo` — persisted SQLite tasks with search, add/edit/delete, and completion.
- `src/DotnetMauiApps/AudioPlayer` — local audio playback of the original Galway asset.
- `src/DotnetMauiApps/BackgroundVideo` — looping Android-native background video.
- `src/DotnetMauiApps/CustomFont` — bundled Pangolin and Oswald font demonstration.

Build the current Android target with:

```sh
dotnet build src/DotnetMauiApps/DotnetMauiApps.csproj -f net11.0-android
```

The project intentionally targets Android only today. The feature folders avoid platform-specific UI outside their Android media implementation, leaving a clear path to add iOS, Mac Catalyst, and Windows handlers later.
