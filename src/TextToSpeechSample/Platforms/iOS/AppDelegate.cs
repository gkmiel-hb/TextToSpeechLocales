using AVFoundation;
using Foundation;
using System.Diagnostics;
using UIKit;

namespace TextToSpeechSample
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
        {
            // do your stuff here...
            try
            {
                var session = AVAudioSession.SharedInstance();
                // Use Playback so audio plays even when the hardware mute switch is on.
                session.SetCategory(AVAudioSessionCategory.Playback, AVAudioSessionCategoryOptions.AllowBluetooth);
                // Optional: better spoken-word handling
                NSError error;
                session.SetMode(AVAudioSessionMode.VoicePrompt, out error);
                session.SetActive(true);
            }
            catch (Exception ex)
            {
                // log or ignore - don't block startup
                Trace.WriteLine($"[Error]: {ex.Message}");
            }

            return base.FinishedLaunching(application, launchOptions);
        }


    }
}
