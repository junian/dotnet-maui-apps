using Android.Content;
using Android.Content.PM;
using Android.OS;
using JunianDev.DotnetMauiApps.FloatingClock.Platforms.Android;

namespace JunianDev.DotnetMauiApps.FloatingClock.Services;

public sealed class AndroidFloatingClockService : IFloatingClockService
{
    public void AttachPreview(View preview) { }
    public void DetachPreview() { }
    public bool IsSupported => Build.VERSION.SdkInt >= BuildVersionCodes.O &&
        Platform.CurrentActivity?.PackageManager?.HasSystemFeature(PackageManager.FeaturePictureInPicture) == true;

    public Task ShowFloatingClockAsync()
    {
        var activity = Platform.CurrentActivity ?? throw new InvalidOperationException("No active Android window is available.");
        if (!IsSupported) throw new NotSupportedException("Picture-in-Picture is not available on this device.");
        activity.StartActivity(new Intent(activity, typeof(FloatingClockActivity)));
        return Task.CompletedTask;
    }
}
