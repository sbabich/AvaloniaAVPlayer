using System;
using System.Runtime.InteropServices;

namespace AvaloniaAVPlayer
{
    public static class MacAVPlayerInterop
    {
        private const string DllName = "__Internal";

        [DllImport(DllName)]
        public static extern IntPtr CreateAVPlayerView([MarshalAs(UnmanagedType.LPUTF8Str)] string url);

        [DllImport(DllName)]
        public static extern void ReleaseAVPlayerView(IntPtr nsView);
    }
}
