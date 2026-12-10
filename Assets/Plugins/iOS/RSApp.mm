// PM_126: what the game asks iOS directly (ReverseSolver.Platform.NativeApp):
//   RS_IsSandbox        TestFlight (or Xcode) install: the App Store receipt's file is "sandboxReceipt" (QA_TURU_2 §1:
//                       Google's test ad units there, the real ones from the App Store; one binary for both)
//   RS_LowPower         Low Power Mode on (perf rows)
//   RS_Thermal          ProcessInfo.thermalState: 0 nominal, 1 fair, 2 serious, 3 critical
//   RS_AudioAmbient     the audio session as Ambient (PM_126 §13): the Ring/Silent switch silences the game, other
//                       apps' audio (Spotify) keeps playing and mixes; the Taptic Engine is not audio and keeps working
//   RS_OtherAudio       another app is playing (secondaryAudioShouldBeSilencedHint): the game's music waits
//   RS_BuildNumber      CFBundleVersion as a number (PM_139 §3: app_version "ios-1.0.0(15)")
#import <Foundation/Foundation.h>
#import <AVFoundation/AVFoundation.h>

extern "C" {
    int RS_IsSandbox() {
        NSURL* url = [[NSBundle mainBundle] appStoreReceiptURL];
        return url != nil && [[url lastPathComponent] isEqualToString:@"sandboxReceipt"] ? 1 : 0;
    }

    int RS_LowPower() {
        return [[NSProcessInfo processInfo] isLowPowerModeEnabled] ? 1 : 0;
    }

    int RS_Thermal() {
        return (int)[[NSProcessInfo processInfo] thermalState];
    }

    int RS_AudioAmbient() {
        NSError* error = nil;
        AVAudioSession* s = [AVAudioSession sharedInstance];
        BOOL ok = [s setCategory:AVAudioSessionCategoryAmbient error:&error];
        if (ok) [s setActive:YES error:&error];
        return ok ? 1 : 0;
    }

    int RS_OtherAudio() {
        return [[AVAudioSession sharedInstance] secondaryAudioShouldBeSilencedHint] ? 1 : 0;
    }

    // PM_139 §3: the build number iOS itself carries (CFBundleVersion: IosBuild's, or the CI's build_no), for app_version
    int RS_BuildNumber() {
        id v = [[NSBundle mainBundle] objectForInfoDictionaryKey:@"CFBundleVersion"];
        return [v isKindOfClass:[NSString class]] ? (int)[(NSString*)v integerValue] : 0;
    }
}
