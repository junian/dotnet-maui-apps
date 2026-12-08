using Android.Content.Res;
using JunianDev.DotnetMauiApps.AudioPlayer.Services;
using JunianDev.DotnetMauiApps.FloatingClock.Services;
using Microsoft.Maui.Handlers;

namespace JunianDev.DotnetMauiApps;

public static class MauiAppBuilderExtensions
{
    public static MauiAppBuilder AddPlatformImplementations(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<IFloatingClockService, AndroidFloatingClockService>();
        builder.Services.AddSingleton<IAudioPlayerService, AndroidAudioPlayerService>();
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<BackgroundVideo.Controls.LoopingVideoView, BackgroundVideo.Platforms.Android.LoopingVideoViewHandler>());
        EntryHandler.Mapper.AppendToMapping("RemoveNativeUnderline", (handler, _) => handler.PlatformView.BackgroundTintList = ColorStateList.ValueOf(global::Android.Graphics.Color.Transparent));
        EditorHandler.Mapper.AppendToMapping("RemoveNativeUnderline", (handler, _) => handler.PlatformView.BackgroundTintList = ColorStateList.ValueOf(global::Android.Graphics.Color.Transparent));
        DatePickerHandler.Mapper.AppendToMapping("RemoveNativeUnderline", (handler, _) => handler.PlatformView.BackgroundTintList = ColorStateList.ValueOf(global::Android.Graphics.Color.Transparent));
        SearchBarHandler.Mapper.AppendToMapping("RemoveNativeUnderline", (handler, _) =>
        {
            var resources = handler.PlatformView.Context?.Resources;
            var plateId = resources?.GetIdentifier("search_plate", "id", handler.PlatformView.Context?.PackageName) ?? 0;
            var plate = plateId == 0 ? null : handler.PlatformView.FindViewById(plateId);
            if (plate is not null) plate.BackgroundTintList = ColorStateList.ValueOf(global::Android.Graphics.Color.Transparent);
        });
        return builder;
    }
}
