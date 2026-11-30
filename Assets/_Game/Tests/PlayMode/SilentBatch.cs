using NUnit.Framework;
using UnityEngine;

namespace ReverseSolver.PlayMode.Tests
{
    /* Zeyd (30 Nov): the tests run while he uses the computer; they must not be heard. In batch mode (the test runner)
       the listener is silent: every source still plays and reports its volume and its time (the tests read those),
       nothing reaches the speakers. The editor's own Play keeps its sound. */
    [SetUpFixture]
    public sealed class SilentBatch
    {
        float _volume = 1;

        [OneTimeSetUp]
        public void Mute()
        {
            _volume = AudioListener.volume;
            if (Application.isBatchMode) AudioListener.volume = 0;
        }

        [OneTimeTearDown]
        public void Restore() => AudioListener.volume = _volume;
    }
}
