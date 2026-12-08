using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Content.Res;
using Android.Graphics;
using Android.OS;
using Android.Util;
using Android.Views;
using Android.Widget;
using System.Runtime.Versioning;

namespace JunianDev.DotnetMauiApps.FloatingClock.Platforms.Android;

[Activity(Theme = "@android:style/Theme.Material.NoActionBar.Fullscreen", Exported = false,
    SupportsPictureInPicture = true, ResizeableActivity = true,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.Orientation)]
public sealed class FloatingClockActivity : Activity
{
    private bool _enteredPictureInPicture;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        var clock = new ClockView(this);
        SetContentView(clock);
        // Wait for the activity to have a window before requesting PiP.
        clock.Post(() =>
        {
            if (IsFinishing || IsDestroyed) return;
            if (!OperatingSystem.IsAndroidVersionAtLeast(26)) { Finish(); return; }
            try
            {
                var parameters = new PictureInPictureParams.Builder()!
                    .SetAspectRatio(new Rational(16, 9))!
                    .Build() ?? throw new InvalidOperationException("Could not create Picture-in-Picture parameters.");
                if (!EnterPictureInPictureMode(parameters)) ShowUnavailableAndFinish();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ShowUnavailableAndFinish();
            }
        });
    }

    [SupportedOSPlatform("android26.0")]
    public override void OnPictureInPictureModeChanged(bool isInPictureInPictureMode, Configuration? newConfig)
    {
        base.OnPictureInPictureModeChanged(isInPictureInPictureMode, newConfig);
        if (isInPictureInPictureMode) _enteredPictureInPicture = true;
        else if (_enteredPictureInPicture) Finish();
    }

    private void ShowUnavailableAndFinish()
    {
        Toast.MakeText(this, "Picture-in-Picture is unavailable. Check this app's Picture-in-Picture permission in Android settings.", ToastLength.Long)?.Show();
        Finish();
    }

    private sealed class ClockView(Context context) : global::Android.Views.View(context)
    {
        private readonly global::Android.Graphics.Paint _paint = new(PaintFlags.AntiAlias) { TextAlign = global::Android.Graphics.Paint.Align.Center };

        protected override void OnDraw(Canvas canvas)
        {
            base.OnDraw(canvas);
            canvas.DrawColor(global::Android.Graphics.Color.Rgb(16, 23, 37));
            var now = DateTime.Now;
            var width = (float)Width;
            var height = (float)Height;
            _paint.Color = global::Android.Graphics.Color.White;
            _paint.SetTypeface(Typeface.Create("sans-serif-medium", TypefaceStyle.Bold));
            _paint.TextSize = Math.Min(width * 0.15f, height * 0.27f);
            canvas.DrawText(now.ToString("HH:mm:ss"), width / 2, height * 0.51f, _paint);
            _paint.Color = global::Android.Graphics.Color.Rgb(190, 207, 255);
            _paint.SetTypeface(Typeface.Create("sans-serif", TypefaceStyle.Normal));
            _paint.TextSize = Math.Min(width * 0.043f, height * 0.08f);
            canvas.DrawText(now.ToString("dddd, d MMMM yyyy"), width / 2, height * 0.68f, _paint);
            PostInvalidateDelayed(1000);
        }
    }
}
