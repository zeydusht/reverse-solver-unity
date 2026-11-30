using NUnit.Framework;
using ReverseSolver.Presentation;
using UnityEngine;

namespace ReverseSolver.Core.Tests
{
    /* PM_98: Zeyd's picks, the new level candidates, the pause's music level, the UI sounds. */
    public class Pm98Tests
    {
        [Test]
        public void ZeydsPicksAreTheDefaults()
        {
            Assert.That(Music.DefaultLobby, Is.EqualTo('n'), "the lobby: Urban Shop");
            Assert.That(Music.DefaultFanfare, Is.EqualTo('g'));   // PM_102   // PM_99 moved the level to E and the exit to f (Pm99Tests)
            Assert.That(Sfx95.Letter(Sfx95.Kind.Knock), Is.EqualTo('a'));
            Assert.That(Sfx95.Letter(Sfx95.Kind.Last), Is.EqualTo('a'));
            Assert.That(Sfx95.Letter(Sfx95.Kind.Tick), Is.EqualTo('0'), "PM_105: the tick is gone (every button: the tok)");
        }

        [Test]
        public void PauseKeepsTheMusicLow()
        {
            // PM_124: -8 dB (.40) in .3 s, back in .3 s; the music keeps playing under the pause (ignoreListenerPause)
            Assert.That(Music.PanelLevel, Is.EqualTo(.4f).Within(.001f));
            Assert.That(20 * System.Math.Log10(Music.PanelLevel), Is.EqualTo(-8).Within(.1));
            Assert.That(Music.PanelDown, Is.EqualTo(.3f).Within(.001f));
            Assert.That(Music.PanelBack, Is.EqualTo(.3f).Within(.001f));
            StringAssert.Contains("t.src.ignoreListenerPause = true;", System.IO.File.ReadAllText("Assets/_Game/Presentation/Ui/Music.cs"));
            StringAssert.Contains("on ? .4 : 1, t + .3", System.IO.File.ReadAllText("Assets/_Game/Platform/Web/Music.jslib"));
        }

        [Test]
        public void ASwitchOrAPassiveButtonOutranksTheTick()
        {
            UiSounds.Take();
            UiSounds.Request(UiSounds.Kind.Tick); UiSounds.Request(UiSounds.Kind.Toggle);
            Assert.That(UiSounds.Take(), Is.EqualTo(new[] { UiSounds.Kind.Toggle }));
            UiSounds.Request(UiSounds.Kind.Dull); UiSounds.Request(UiSounds.Kind.Tick);
            Assert.That(UiSounds.Take(), Is.EqualTo(new[] { UiSounds.Kind.Dull }));
            UiSounds.Request(UiSounds.Kind.Tick); UiSounds.Request(UiSounds.Kind.Open);
            Assert.That(UiSounds.Take(), Is.EqualTo(new[] { UiSounds.Kind.Tick }), "PM_106: one sound per press");
            UiSounds.Request(UiSounds.Kind.Close); UiSounds.Request(UiSounds.Kind.Open);   // a panel rebuilt in place
            Assert.That(UiSounds.Take(), Is.Empty);
        }

        [Test]
        public void EveryUiSoundHasRecordedTakes()
        {
            foreach (UiSounds.Kind k in System.Enum.GetValues(typeof(UiSounds.Kind)))
            {
                var clip = UiSounds.Pick(k, out float pitch);
                Assert.That(clip, Is.Not.Null, k.ToString());
                Assert.That(pitch, Is.InRange(.95f, 1.05f));
            }
        }
    }
}
