using JunianDev.DotnetMauiApps.AudioPlayer.Services;
using JunianDev.DotnetMauiApps.FloatingClock.Services;
using JunianDev.DotnetMauiApps.Platforms.iOS.AudioPlayer;
using JunianDev.DotnetMauiApps.Platforms.iOS.FloatingClock;

namespace JunianDev.DotnetMauiApps;

public static class MauiAppBuilderExtensions
{
    public static MauiAppBuilder AddPlatformImplementations(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<IFloatingClockService, IosFloatingClockService>();
        builder.Services.AddSingleton<IAudioPlayerService, IosAudioPlayerService>();
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<BackgroundVideo.Controls.LoopingVideoView, Platforms.iOS.BackgroundVideo.LoopingVideoViewHandler>());
        return builder;
    }
}
