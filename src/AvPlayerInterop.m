#import <Cocoa/Cocoa.h>
#import <AVKit/AVKit.h>

void* CreateAVPlayerView(const char* url)
{
    NSString* nsUrlString = [NSString stringWithUTF8String:url];
    NSURL* videoUrl = [NSURL URLWithString:nsUrlString];
    AVPlayer* player = [AVPlayer playerWithURL:videoUrl];
    AVPlayerView* playerView = [[AVPlayerView alloc] initWithFrame:NSMakeRect(0,0,640,360)];
    playerView.player = player;
    [player play];
    return (__bridge_retained void*)playerView;
}

void ReleaseAVPlayerView(void* nsView)
{
    (__bridge_transfer AVPlayerView*)nsView;
}
