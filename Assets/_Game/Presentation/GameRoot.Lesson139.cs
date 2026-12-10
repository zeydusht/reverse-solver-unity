namespace ReverseSolver.Presentation
{
    /* PM_139 §5 (5)(6) (PM_138's question: on 390 x 664 the other lesson steps' boxes lay on the board's dark empty
       part, the wand's practice line on the board's last row and its frame): on a short screen (TutorialSpotlight.
       ShortScreen139) a box that would lie on the board is a short single line over it (else under it). The step's
       "_line" words, else its own words on one line (they go only when they fit: LessonBox127.Measure's line).
       390 x 844 keeps its boxes ("844 aynen"). */
    public sealed partial class GameRoot
    {
        public static string Line139(string key, string text)
        {
            string line = Texts.TutorialCopy(key + "_line");
            if (string.IsNullOrEmpty(line)) return text.Replace('\n', ' ');
            return line;
        }
    }
}
