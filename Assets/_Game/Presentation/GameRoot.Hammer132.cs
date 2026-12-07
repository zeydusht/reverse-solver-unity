using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_132 §2 (Zeyd: "freeing yourself straight from the hardest thing is unfair"): the hammer can't break a bomb's
       piece or a locked one. A tap on one: the piece rattles, a red ring round its badge (PM_131 §4.2's language), a
       small box for 1.2 s ("The hammer can't break bombs."); the hammer stays armed and nothing is spent. The first
       chain it snaps (anywhere in the game) says so once for 1.5 s. &cekiceski=1: the old rule (any piece, whole). */
    public sealed partial class GameRoot
    {
        public const float HammerNoSeconds132 = 1.2f, ChainNoteSeconds132 = 1.5f;
        const string ChainNoteKey132 = "rs_chain_broken_seen";
        LessonBox127 _hammerNote132;
        float _hammerNoteUntil132 = -1;
        public int HammerRefusals132 { get; private set; }   // &qa=1
        int _hammerBomb132 = -1;   // the hammer lesson's bomb

        static bool HammerOldRule132 => Host.Current.Query("cekiceski") == "1";

        void HammerRefused132(int piece)
        {
            int why = _session.HammerRefusal(piece);
            if (why <= 0 || _board == null) return;
            HammerRefusals132++;
            // PM_135: logged here, where every refusal passes (the new art's booster path asks HammerRefusal itself and
            // never reaches the session's HammerRefused event; the lesson's "hit the bomb" neither)
            Extra135("hammer_reject", piece, null, why);
            _board.Clang(piece); QaGrab131(piece);
            Contact131.LockRing(_world, _board, piece);
            PlaySfx105(Sfx105.Kind.KilitDokun, 1f);
            Haptics.Play(Haptics.Kind.Error);
            // PM_133 §3: the lesson's "hit the bomb": the step's own box says it, after the refusal and 1.0 s
            if (TutorialActive && _tutorialSteps[_tutorialAt].tur == "booster_ret" && _tutorialUntil < 0) { RefuseStep133(); return; }
            string text = why == 1 ? Lang.T("The hammer can't break **bombs**.", "Çekiç **bombayı** kıramaz.")
                : Lang.T("The hammer can't break **locks**.", "Çekiç **kilidi** kıramaz.");
            ShowHammerNote132(text, PieceRect130(piece), HammerNoSeconds132);
        }

        /* PM_132 §3.1 (tur 1): the hammer chosen in its lesson goes on to "Hit the bomb." (the old flow lit the
           target at once, and the closer broke before the bomb was tried). */
        bool HammerBombNext132(Booster b)
        {
            if (b != Booster.Hammer || !TutorialActive || _tutorialSteps[_tutorialAt].tur != "booster" ||
                _tutorialAt + 1 >= _tutorialSteps.Count || _tutorialSteps[_tutorialAt + 1].tur != "booster_ret") return false;
            if (_spotlight != null) Destroy(_spotlight.gameObject);
            _spotlight = null;
            NextScriptedTutorial();
            return true;
        }

        void ShowHammerNote132(string text, Rect near, float seconds)
        {
            EndHammerNote132();
            var keep = TaskKeep131(-1);
            keep.Add(near);
            _hammerNote132 = LessonNote130.Task(_world, _screen, text, near, Bands131(), keep);
            _hammerNoteUntil132 = Time.unscaledTime + seconds;
        }

        void EndHammerNote132()
        {
            if (_hammerNote132 != null) LessonNote130.Dismiss(_hammerNote132);
            _hammerNote132 = null; _hammerNoteUntil132 = -1;
        }

        /* Every frame while playing. */
        void TickHammer132()
        {
            if (_hammerNoteUntil132 >= 0 && Time.unscaledTime >= _hammerNoteUntil132) EndHammerNote132();
        }

        /* OnEvent: the first chain the hammer snaps. */
        void OnChainBroken132(GameEvent e)
        {
            if (e.Kind != EventKind.ChainBroken || _board == null) return;
            PlaySfx105(Sfx105.Kind.Zincir, 1f);
            if (Host.Current.Store.Get(ChainNoteKey132) != null) return;
            Host.Current.Store.Set(ChainNoteKey132, "1"); Host.Current.Store.Save();
            ShowHammerNote132(Lang.T("The chain **snapped**! The other piece is free now.", "Zincir **koptu**! Öbür parça artık serbest."),
                PieceRect130(e.Piece), ChainNoteSeconds132);
        }
    }
}
