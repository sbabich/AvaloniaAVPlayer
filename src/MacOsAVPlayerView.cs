using System;
using Avalonia.Controls;
using Avalonia.Platform;

namespace AvaloniaAVPlayer
{
    public class MacOsAVPlayerView : NativeControlHost
    {
        public string? Source { get; set; }
        private IntPtr _avPlayerViewPtr = IntPtr.Zero;

        protected override IPlatformHandle CreateNativeControlCore(IPlatformHandle parent)
        {
            _avPlayerViewPtr = MacAVPlayerInterop.CreateAVPlayerView(Source ?? "");
            return new PlatformHandle(_avPlayerViewPtr, "NSView");
        }

        protected override void DestroyNativeControlCore(IPlatformHandle control)
        {
            MacAVPlayerInterop.ReleaseAVPlayerView(_avPlayerViewPtr);
        }
    }
}
