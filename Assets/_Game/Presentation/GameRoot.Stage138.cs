using System.Collections.Generic;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_138 §1 (iPhone, TestFlight 13: menu -> level 42-64 ms and win -> next 30-44 ms in one frame, the level's build:
       level.start 42, level.layout 32): the dive builds the level in steps over the last frames of its approach, while
       its opaque cover hides the screen (the menu is already hidden), a few ms a frame; whatever is left is built where
       the whole level was built before (Dive75.BuildLevel). What the player sees and hears is unchanged: the level shows,
       its music starts and its clock begins at that same moment. &kurulum138=0: the whole build in that one frame, as
       before. */
    public sealed partial class GameRoot
    {
        IEnumerator<int> _stage138;
        int _stageIndex138 = -1;
        public bool Staging138 => _stage138 != null;
        bool? _stageOn138;
        bool StageOn138 => _stageOn138 ??= Host.Current == null || Host.Current.Query("kurulum138") != "0";
        /* The game's own work for the level in one frame of the steps (the dive's approach runs in the same frame). */
        public static float BudgetMs138 = 4f;
        public int StageSteps138 { get; private set; }   // steps run ahead of the build's moment (the [dalis] line, tests)

        /* The dive, every frame of the window before its build's moment: a few more steps. false: nothing left. */
        bool PrebuildLevel138(int index)
        {
            if (!StageOn138) return false;
            if (_stageIndex138 != index)
            {
                if (_stage138 != null) return false;   // (one level at a time)
                _stageIndex138 = index;
                _stage138 = StartLevelSteps(index);
                StageSteps138 = 0;
            }
            if (_stage138 == null) return false;
            var clock = System.Diagnostics.Stopwatch.StartNew();
            _deferNextImage = true;
            try
            {
                using (Cost136.Of("level.stage"))
                    do
                    {
                        if (!_stage138.MoveNext()) { _stage138 = null; return false; }
                        StageSteps138++;
                    } while (clock.Elapsed.TotalMilliseconds < BudgetMs138);
            }
            catch
            {
                _stage138 = null;   // a failed step: as a failed StartLevel (nothing is started twice)
                throw;
            }
            finally { _deferNextImage = false; }
            return true;
        }

        /* The build's moment: the steps left (all of them when none ran ahead). */
        void FinishLevel138(int index)
        {
            if (_stageIndex138 != index) { _stage138 = null; _stageIndex138 = -1; StartLevel(index); return; }
            var steps = _stage138;
            _stage138 = null; _stageIndex138 = -1;
            if (steps != null) while (steps.MoveNext()) { }
        }
    }
}
