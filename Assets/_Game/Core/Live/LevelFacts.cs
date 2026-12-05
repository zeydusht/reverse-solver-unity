using System;
using System.Collections.Generic;
using ReverseSolver.Core.Json;

namespace ReverseSolver.Core
{
    /* PM_130 §B3.3: what real players did on each level, from live/level_facts.json (Tools/veri/level_facts.js, made from
       the v_level_facts view; never a model's guess). Per level id: the level's version the numbers are for, the
       players, the first tries and how many of them won, and the won attempts' finishing time percentiles (s).
       A level with fewer than MinPlayers players, another version, or no file at all: no facts (Jigo's rules 1 and 5
       never fire).
         { "format": 1, "min_players": 30, "levels": { "S43": { "v": 2, "players": 41, "first": 40, "first_win": 0.33,
           "p10": 14.2, "p50": 27.0 } } } */
    public sealed class LevelFacts
    {
        public const int MinPlayers = 30;

        public sealed class Fact
        {
            public int Version, Players, FirstTries;
            public double FirstWinRate, P10, P50;
        }

        readonly Dictionary<string, Fact> _levels = new Dictionary<string, Fact>(StringComparer.Ordinal);
        public static readonly LevelFacts None = new LevelFacts();
        public int Count => _levels.Count;

        public static LevelFacts Parse(string json)
        {
            var facts = new LevelFacts();
            if (string.IsNullOrEmpty(json)) return facts;
            try
            {
                var root = JsonReader.Parse(json);
                if (!root.TryGet("levels", out var levels) || levels.Kind != JsonKind.Object) return facts;
                foreach (var kv in levels.Members)
                {
                    var n = kv.Value;
                    if (n.Kind != JsonKind.Object) continue;
                    var f = new Fact
                    {
                        Version = (int)Num(n, "v"), Players = (int)Num(n, "players"), FirstTries = (int)Num(n, "first"),
                        FirstWinRate = Num(n, "first_win", -1), P10 = Num(n, "p10", -1), P50 = Num(n, "p50", -1)
                    };
                    facts._levels[kv.Key] = f;
                }
            }
            catch (Exception) { return new LevelFacts(); }
            return facts;
        }

        static double Num(JsonNode n, string key, double fallback = 0) =>
            n.TryGet(key, out var v) && v.Kind == JsonKind.Number ? v.AsNumber : fallback;

        /* The level's facts when there are enough players for this version; else null. */
        public Fact For(string levelId, int version)
        {
            if (levelId == null || !_levels.TryGetValue(levelId, out var f)) return null;
            if (f.Version > 0 && version > 0 && f.Version != version) return null;
            return f.Players >= MinPlayers ? f : null;
        }

        public void Add(string levelId, Fact fact) => _levels[levelId] = fact;
    }
}
