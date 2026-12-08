using AVFoundation;
using AVKit;
using CoreGraphics;
using CoreMedia;
using CoreVideo;
using Foundation;
using JunianDev.DotnetMauiApps.FloatingClock.Services;
using UIKit;

namespace JunianDev.DotnetMauiApps.Platforms.iOS.FloatingClock;

public sealed class IosFloatingClockService : IFloatingClockService
{
    private ClockSurface? _surface;
    private NSTimer? _timer;
    private AVPictureInPictureController? _controller;
    private ClockPlaybackDelegate? _playbackDelegate;
    private ClockPipDelegate? _pipDelegate;
    private bool _starting;
    private bool _previewAttached;
    private TaskCompletionSource<bool>? _startCompletion;
    public bool IsSupported => AVPictureInPictureController.IsPictureInPictureSupported;

    public void AttachPreview(Microsoft.Maui.Controls.View preview)
    {
        if (preview.Handler?.PlatformView is not UIView host) return;
        _previewAttached = true;
        if (_surface?.Superview == host) return;
        _surface?.RemoveFromSuperview();
        _surface ??= new ClockSurface();
        _surface.Frame = host.Bounds;
        _surface.AutoresizingMask = UIViewAutoresizing.FlexibleWidth | UIViewAutoresizing.FlexibleHeight;
        host.AddSubview(_surface);
        RenderFrame();
        _timer ??= NSTimer.CreateRepeatingScheduledTimer(TimeSpan.FromSeconds(1), _ => RenderFrame());
    }

    public void DetachPreview()
    {
        _previewAttached = false;
        if (_starting || _controller?.PictureInPictureActive == true) return;
        Cleanup();
    }

    public async Task ShowFloatingClockAsync()
    {
        if (!IsSupported || _surface is null) throw new NotSupportedException("Picture-in-Picture is unavailable.");
        if (_controller?.PictureInPictureActive == true || _starting) return;
        _starting = true;
        try
        {
            var session = AVAudioSession.SharedInstance();
            if (!session.SetCategory(AVAudioSessionCategory.Playback, default, out var error) || !session.SetActive(true, out error))
                throw new InvalidOperationException(error?.LocalizedDescription ?? "Unable to activate media playback.");
            _playbackDelegate ??= new ClockPlaybackDelegate();
            using var source = new AVPictureInPictureControllerContentSource(_surface.DisplayLayer, _playbackDelegate);
            _controller ??= new AVPictureInPictureController(source);
            _pipDelegate ??= new ClockPipDelegate(this);
            _controller.Delegate = _pipDelegate;
            RenderFrame();
            for (var i = 0; i < 30 && !_controller.PictureInPicturePossible; i++) await Task.Delay(100);
            if (!_controller.PictureInPicturePossible) throw new InvalidOperationException("Picture-in-Picture is not available right now.");
            _startCompletion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _controller.StartPictureInPicture();
            await _startCompletion.Task.WaitAsync(TimeSpan.FromSeconds(8));
        }
        catch { _starting = false; if (!_previewAttached) Cleanup(); throw; }
        finally { _startCompletion = null; }
    }

    private void Cleanup()
    {
        _timer?.Invalidate(); _timer?.Dispose(); _timer = null;
        _controller?.Dispose(); _controller = null;
        _pipDelegate?.Dispose(); _pipDelegate = null;
        _playbackDelegate?.Dispose(); _playbackDelegate = null;
        _surface?.RemoveFromSuperview(); _surface?.Dispose(); _surface = null;
    }

    private void RenderFrame()
    {
        if (_surface is null) return;
        const int width = 1280, height = 720;
        using var buffer = new CVPixelBuffer(width, height, CVPixelFormatType.CV32BGRA);
        buffer.Lock(CVPixelBufferLock.None);
        try
        {
            using var colorSpace = CGColorSpace.CreateDeviceRGB();
            using var context = new CGBitmapContext(buffer.BaseAddress, width, height, 8, buffer.BytesPerRow, colorSpace, CGBitmapFlags.PremultipliedFirst | CGBitmapFlags.ByteOrder32Little);
            context.SetFillColor(16 / 255f, 23 / 255f, 37 / 255f, 1);
            context.FillRect(new CGRect(0, 0, width, height));
            context.TranslateCTM(0, height);
            context.ScaleCTM(1, -1);
            UIGraphics.PushContext(context);
            try
            {
                var now = DateTime.Now;
                using var paragraph = new NSMutableParagraphStyle { Alignment = UITextAlignment.Center };
                var timeAttributes = new UIStringAttributes { Font = UIFont.BoldSystemFontOfSize(150), ForegroundColor = UIColor.White, ParagraphStyle = paragraph };
                var dateAttributes = new UIStringAttributes { Font = UIFont.SystemFontOfSize(44), ForegroundColor = UIColor.FromRGB(190, 207, 255), ParagraphStyle = paragraph };
                using var timeText = new NSString(now.ToString("HH:mm:ss"));
                using var dateText = new NSString(now.ToString("dddd, d MMMM yyyy"));
                timeText.DrawString(new CGRect(0, 215, width, 200), timeAttributes);
                dateText.DrawString(new CGRect(0, 440, width, 70), dateAttributes);
            }
            finally { UIGraphics.PopContext(); }
        }
        finally { buffer.Unlock(CVPixelBufferLock.None); }
        using var format = CMVideoFormatDescription.CreateForImageBuffer(buffer, out _);
        if (format is null) return;
        var timing = new CMSampleTimingInfo { Duration = CMTime.Invalid, PresentationTimeStamp = CMTime.Zero, DecodeTimeStamp = CMTime.Invalid };
        using var sample = CMSampleBuffer.CreateReadyWithImageBuffer(buffer, format, ref timing, out _);
        if (sample is null) return;
        var attachment = sample.GetSampleAttachments(true).FirstOrDefault();
        if (attachment is not null) attachment.DisplayImmediately = true;
        if (OperatingSystem.IsIOSVersionAtLeast(17)) _surface.DisplayLayer.SampleBufferRenderer.Enqueue(sample);
        else _surface.DisplayLayer.Enqueue(sample);
    }

    private sealed class ClockSurface : UIView
    {
        public new AVSampleBufferDisplayLayer DisplayLayer { get; } = new();
        public ClockSurface() { UserInteractionEnabled = false; Layer.AddSublayer(DisplayLayer); }
        public override void LayoutSubviews() { base.LayoutSubviews(); DisplayLayer.Frame = Bounds; }
        protected override void Dispose(bool disposing) { if (disposing) DisplayLayer.Dispose(); base.Dispose(disposing); }
    }

    private sealed class ClockPlaybackDelegate : AVPictureInPictureSampleBufferPlaybackDelegate
    {
        public override CMTimeRange GetTimeRange(AVPictureInPictureController pictureInPictureController) => new() { Start = CMTime.Zero, Duration = CMTime.PositiveInfinity };
        public override bool IsPlaybackPaused(AVPictureInPictureController pictureInPictureController) => false;
        public override void SetPlaying(AVPictureInPictureController pictureInPictureController, bool playing) { }
        public override void SkipByInterval(AVPictureInPictureController pictureInPictureController, CMTime skipInterval, Action completionHandler) => completionHandler();
        public override void DidTransitionToRenderSize(AVPictureInPictureController pictureInPictureController, CMVideoDimensions newRenderSize) { }
    }

    private sealed class ClockPipDelegate(IosFloatingClockService owner) : AVPictureInPictureControllerDelegate
    {
        public override void DidStartPictureInPicture(AVPictureInPictureController pictureInPictureController) { owner._starting = false; owner._startCompletion?.TrySetResult(true); }
        public override void FailedToStartPictureInPicture(AVPictureInPictureController pictureInPictureController, NSError error) { owner._starting = false; owner._startCompletion?.TrySetException(new InvalidOperationException(error.LocalizedDescription)); }
        public override void DidStopPictureInPicture(AVPictureInPictureController pictureInPictureController)
        {
            owner._starting = false;
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (!owner._previewAttached && !owner._starting && owner._controller?.PictureInPictureActive != true)
                    owner.Cleanup();
            });
        }
        public override void RestoreUserInterfaceForPictureInPicture(AVPictureInPictureController pictureInPictureController, Action<bool> completionHandler) => completionHandler(true);
    }
}
