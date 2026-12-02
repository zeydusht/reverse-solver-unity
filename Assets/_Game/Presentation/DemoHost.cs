using System;
using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* GOREV_DEMO: the page under ?demo=1. The link reads through DemoPlan.Query (cohort demo, no test play, no ads,
       no story film, English); the save is a fresh one in memory on every visit (the store game's own save on this
       device is never read or written), only the install id stays, under "demo."; telemetry goes out as usual. */
    public sealed class DemoHost : IHost
    {
        public readonly IHost Inner;
        public DemoHost(IHost inner) { Inner = inner; Store = new FreshStore(inner.Store); }

        /* ?demo=1 on the page (or the demo/ folder's defaults). */
        public static bool Requested(IHost host) => host != null && !(host is DemoHost) && DemoPlan.On(host.Query("demo"));

        public string Query(string name) => name == "demo" ? "1" : DemoPlan.Query(name, Inner.Query(name));
        public float PixelRatio => Inner.PixelRatio;
        public Vector4 SafeInsets => Inner.SafeInsets;
        public void ReportBoot(string message) => Inner.ReportBoot(message);
        public IKeyValueStore Store { get; }
        public ITelemetryTransport Transport => Inner.Transport;
        public string SupabaseUrl => Inner.SupabaseUrl;
        public string AnonKey => Inner.AnonKey;
        public bool SendEnabled => Inner.SendEnabled;
        public void AskName(Action<string> done) => done("DEMO");   // never asked: the demo's player is DEMO
        public void PlayIntro(string parts, string wake, string skip, string ending, bool sound, Action<string> events) =>
            Inner.PlayIntro(parts, wake, skip, ending, sound, events);
        public event Action<bool> VisibilityChanged { add => Inner.VisibilityChanged += value; remove => Inner.VisibilityChanged -= value; }

        /* Memory for everything; DemoPlan.Persists keys read and written through, under "demo.". */
        public sealed class FreshStore : IKeyValueStore
        {
            readonly IKeyValueStore _device;
            readonly Dictionary<string, string> _own = new Dictionary<string, string>();
            public FreshStore(IKeyValueStore device) { _device = device; }

            public string Get(string key)
            {
                if (_own.TryGetValue(key, out var v)) return v;
                return DemoPlan.Persists(key) ? _device.Get(DemoPlan.StorePrefix + key) : null;
            }

            public void Set(string key, string value)
            {
                _own[key] = value;
                if (DemoPlan.Persists(key)) _device.Set(DemoPlan.StorePrefix + key, value);
            }

            public void Delete(string key)
            {
                _own[key] = null;
                if (DemoPlan.Persists(key)) _device.Delete(DemoPlan.StorePrefix + key);
            }

            public void Save() => _device.Save();

            /* Play again: the demo's save starts over (the install id stays). */
            public void Clear() => _own.Clear();
        }
    }
}
