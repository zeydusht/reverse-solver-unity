using ReverseSolver.Core;

namespace ReverseSolver.Presentation
{
    /* Player-facing text follows the language chosen in settings. */
    public static class Texts
    {
        public static string Win21 => Lang.T("Great!", "Harika!");
        public static string Chest21 => Lang.T("Chest!", "Sandık!");
        public static string WandNothing => Lang.T("The wand found no way out on this board.", "Değnek bu tahtada bir çıkış bulamadı.");
        /* PM_75: why the wand is dimmed. Packed: two pieces side by side stay locked whichever side owns the tab. */
        public static string WandPacked => Lang.T("The wand helps once there is room.\nTake out a few pieces first.", "Değnek boşluk açılınca işe yarar.\nÖnce birkaç parça çıkar.");
        public static string WandAllFree => Lang.T("Every piece can already leave.", "Her parça zaten çıkabiliyor.");
        public static string WandFreed(int n) => Lang.T(n == 1 ? "1 piece free!" : $"{n} pieces free!", $"{n} parça serbest!");
        public static string Collect21 => Lang.T("Collect", "Topla");
        public static string TapChest21 => Lang.T("Tap the chest!", "Sandığa dokun!");
        public static string NextLevel21 => Lang.T("Next Level", "Sonraki Bölüm");
        public static string ChestIn21(int n) => Lang.T(n == 1 ? "Chest in 1 level!" : $"Chest in {n} levels!", $"{n} bölüm sonra sandık!");
        public static string Rescued21(int n) => Lang.T($"{n} Jiggles rescued!", $"{n} Jiggle kurtarıldı!");

        public static string JuicePraise(int tier) => tier == 0 ? Lang.T("Great!", "Harika!")
            : tier == 1 ? Lang.T("Super!", "Süper!") : Lang.T("Perfect!", "Mükemmel!");
        public static string RegionShuffle => Lang.T("Shuffle!", "Değiştir!");
        public static string WholeBoardHint => Lang.T("No area frees a piece: the whole board changes", "Hiçbir bölge parça açmıyor: bütün tahta değişir");
        public static string WholeBoardShuffle => Lang.T("Shuffle the whole board!", "Bütün tahtayı değiştir!");
        static bool P21BoosterArt => Art.P21Gameplay;
        public static string ClockFreeze => Lang.T($"Freeze the timer for {GameSession.FreezeSeconds} seconds.", $"Süreyi {GameSession.FreezeSeconds} saniye dondurur.");
        public static string BoosterTitle21(Booster b) => b == Booster.Hammer ? Lang.T("Blue Hammer!", "Mavi Çekiç!")
            : b == Booster.Scissors ? Lang.T("Magic Scissors!", "Sihirli Makas!") : Lang.T("Magic Wand!", "Sihirli Değnek!");
        public static string BoosterHint21(Booster b) => b == Booster.Hammer ? Lang.T("Tap a piece to smash it", "Kırmak istediğin parçaya dokun")
            : b == Booster.Scissors ? Lang.T("Tap a tabbed seam to cut it", "Kesmek istediğin birleşime dokun")
            : Lang.T("Choose a region, then confirm", "Bir bölge seç, sonra onayla");
        public static string WandPickHint138 => Lang.T("Choose a region", "Bir bölge seç");   // PM_138: the lesson's wand, no confirm
        public static string P21StoryStart => Lang.T("Let's rescue these Jiggles! Slide a piece with an open path.", "Bu Jiggle'ları kurtaralım! Önü açık bir parçayı kaydır.");
        public static string P21StoryLast => Lang.T("Clear every piece to free the picture!", "Bütün parçaları çıkarınca resim kurtulur!");
        public static string ObstacleIntro(string scene) => scene switch
        {
            "bomb" => Lang.T("Clear the bomb piece <b>before</b> its number runs out. It drops by 1 each move; at 0 it blows!", "Bombalı parçayı sayı <b>bitmeden</b> çıkar. Her hamlede sayı 1 azalır; 0 olursa patlar!"),
            "nail" => LockIntro(0),
            "chain" => Lang.T("Two chained pieces move <b>together</b>.", "Zincirli iki parça <b>birlikte</b> hareket eder."),
            _ => TutorialCopy(scene)
        };
        /* PM_74: locks with different counters used to read "N moves"; the number on each lock says it instead. */
        public static string LockIntro(int moves) => moves > 0
            ? string.Format(Lang.T("A locked piece can't move for <b>{0} moves</b>. Play other pieces; at 0 the lock opens.", "Kilitli parça <b>{0} hamle</b> boyunca hareket etmez. Başka parçaları oyna; sayı 0 olunca kilit açılır."), moves)
            : Lang.T("A locked piece can't move for <b>as many moves as its number</b>. Play other pieces; at 0 the lock opens.",
                     "Kilitli parça <b>üstündeki sayı kadar hamle</b> hareket etmez. Başka parçaları oyna; sayı 0 olunca kilit açılır.");
        public static string BombLessonIntro(int moves) => string.Format(Lang.T(
            "The bomb starts at <b>{0} moves</b>. Each piece you clear drops the number by 1. Clear the bomb before 0, or it blows.",
            "Bombanın sayacı <b>{0} hamle</b>. Çıkardığın her parça sayıyı 1 azaltır. Bomba 0’da patlar. Önce onu çıkar."), moves);
        public static string LockWarning(int remaining) => string.Format(Lang.T("The lock opens in {0} moves.", "Kilit {0} hamle sonra açılacak."), remaining);

        // Source copy: docs/i18n/en.md, Tutorial.
        public static string TutorialDrag(Dir dir) => dir switch
        {
            Dir.L => Lang.T("Drag the piece to the left", "Parçayı sola sürükle"),
            Dir.R => Lang.T("Drag the piece to the right", "Parçayı sağa sürükle"),
            Dir.U => Lang.T("Drag the piece up", "Parçayı yukarı sürükle"),
            _ => Lang.T("Drag the piece down", "Parçayı aşağı sürükle")
        };
        /* PM_131 §4.4: "{dir}" in a lesson's line, the way the guided move goes (Bunu **sağa** kaydırmayı dene). */
        public static string Toward131(Dir dir) => dir switch
        {
            Dir.L => Lang.T("left", "sola"),
            Dir.R => Lang.T("right", "sağa"),
            Dir.U => Lang.T("up", "yukarı"),
            _ => Lang.T("down", "aşağı")
        };
        public static string TutorialErrorDrag(Dir dir) => dir switch
        {
            Dir.L => Lang.T("Drag this piece to the left", "Bu parçayı sola çek"),
            Dir.R => Lang.T("Drag this piece to the right", "Bu parçayı sağa çek"),
            Dir.U => Lang.T("Drag this piece up", "Bu parçayı yukarı çek"),
            _ => Lang.T("Drag this piece down", "Bu parçayı aşağı çek")
        };
        /* PM_130 §3.2: Jigo's six lines; "**n**" is drawn bold royal blue. */
        public static string JigoLine130(int rule, int n) => rule switch
        {
            1 => Lang.T($"Only **{n}%** of players beat this level on the first try!", $"Bu bölümü oyuncuların yalnız **%{n}**'{TrOf130(n)} ilk denemede geçiyor!"),
            2 => Lang.T($"**{n}** levels in a row, first try!", $"**{n}** bölümdür üst üste ilk denemede!"),
            3 => Lang.T("Hard level, **not a single bump**!", "Zor bölümü **hiç takılmadan** geçtin!"),
            4 => Lang.T($"Got it on try **{n}**. You never gave up!", $"**{n}.** denemede geldi. Pes etmedin!"),
            5 => Lang.T($"Faster than **{n}%** of players!", $"Oyuncuların **%{n}**'{TrFrom130(n)} hızlı bitirdin!"),
            6 => Lang.T($"**{n}** paintings saved!", $"**{n}** tablo kurtuldu!"),
            _ => ""
        };

        /* Turkish "of it" after a number (%4'ü, %35'i, %20'si, %10'u …): by how the number's last word ends. */
        public static string TrOf130(int n)
        {
            n = System.Math.Abs(n);
            if (n == 0) return "ı";
            if (n % 100 == 0) return "ü";                                    // yüz
            int ones = n % 10, tens = n % 100 / 10;
            if (ones != 0) return new[] { "", "i", "si", "ü", "ü", "i", "sı", "si", "i", "u" }[ones];   // bir iki üç dört beş altı yedi sekiz dokuz
            return new[] { "", "u", "si", "u", "ı", "si", "ı", "i", "i", "ı" }[tens];                  // on yirmi otuz kırk elli altmış yetmiş seksen doksan
        }

        /* "-ından / -inden …" after a number (%90'ından). */
        public static string TrFrom130(int n)
        {
            string of = TrOf130(n);
            string vowel = of.Substring(of.Length - 1);
            return (of.Length > 1 ? of.Substring(0, of.Length - 1) : "") + vowel + "n" + (vowel == "ı" || vowel == "u" ? "dan" : "den");
        }

        public static string TutorialCopy(string key) => key switch
        {
            "tap_scissors" => Lang.T("Tap the scissors", "Makası seç"),
            "tap_wand" => Lang.T("Tap the wand", "Değneği seç"),
            "tap_clock" => Lang.T("Tap the clock", "Saate dokun"),
            "tap_hammer" => Lang.T("Tap the hammer", "Çekici seç"),
            "target_scissors" => Lang.T("Tap the joint to cut it", "Parçaları ayırmak için eklemi kes"),
            "target_hammer" => Lang.T("Tap a piece to knock it out", "Parçayı çıkarmak için ona dokun"),
            // PM_127 §3: the lessons' lines v2: one short line a step, the subject in CAPITALS (**…**: royal blue in the box);
            // {0}: the lock's or the bomb's number now
            "nail_lesson" => Lang.T("A **LOCKED** piece: the number\ndrops by 1 each move.", "**KİLİTLİ** parça: her hamlede\nsayı 1 azalır."),
            "nail_after" => Lang.T("See? **{0}** moves to go.", "Gördün mü? **{0}** hamle kaldı."),
            // PM_130 §2: every lesson whole (show, then the player's own practice); the PM's lines, tap to go on
            "lock_intro" => Lang.T("This piece is **LOCKED**.\nIt can't move until it opens.", "Bu parça **KİLİTLİ**.\nKilit açılmadan çıkamaz."),
            "lock_try" => Lang.T("Try to push the **LOCKED** piece.", "**KİLİTLİ** parçayı itmeyi dene."),
            "lock_try_stuck" => Lang.T("Locked! It opens at **0**.", "Kilitli! Sayı **0** olunca açılır."),
            "lock_count" => Lang.T("The number drops by **1** each move.", "Her hamlede sayı **1 azalır**."),
            "lock_again" => Lang.T("One more move!", "Bir hamle daha!"),
            "lock_last" => Lang.T("Take **this** out and the lock opens!", "**Bunu** çıkarınca kilit açılacak!"),
            "lock_go" => Lang.T("Unlocked! Now **save** it!", "Kilit açıldı! Şimdi **kurtar**!"),
            "practice_lock" => Lang.T("Now open the other lock **yourself**!", "Şimdi diğer kilidi **sen** aç!"),
            "bomb_lesson" => Lang.T("These are **BOMBS**. They count\ndown by **1** each move.", "Bunlar **BOMBA**. Her hamlede\nsayıları **1 azalır**."),
            "bomb_rule" => Lang.T("Get the bomb piece out\nbefore it hits **0**!", "**0** olmadan bombalı parçayı\ntahtadan çıkarmalısın!"),
            "bomb_try" => Lang.T("Clear **this bomb's** way.", "Bu bombanın **yolunu aç**."),
            "bomb_both" => Lang.T("See? **Both** dropped.", "Gördün mü? **İkisi de** azaldı."),
            "bomb_go" => Lang.T("Its way is clear.\nTake the **BOMB** out!", "Yolu açık.\n**BOMBAYI** çıkar!"),
            "practice_bomb" => Lang.T("This bomb goes off in\n**{0} moves**. Get it out!", "Bu bomba **{0} hamle**\nsonra patlar. Çıkar!"),
            "chain_intro" => Lang.T("These two are **CHAINED**.\nThey move together.", "Bu ikisi **ZİNCİRLİ**.\nBirlikte hareket ederler."),
            // PM_138 §2.1: one line for a screen with no room over the board (390 x 664)
            "chain_intro_short" => Lang.T("**CHAINED**: they move together.", "**ZİNCİRLİ**: birlikte kayarlar."),
            "chain_try" => Lang.T("Try sliding this **{dir}**.", "Bunu **{dir}** kaydırmayı dene."),
            "chain_try_short" => Lang.T("Try sliding this **{dir}**.", "Bunu **{dir}** kaydırmayı dene."),   // PM_138 (Codex sonuc1 #7): one line over the board at 664
            "chain_try_stuck" => Lang.T("Stuck! The other end is **blocked**.", "Takıldı! Öbür ucu **sıkışık**."),
            "chain_open" => Lang.T("First clear **this** one's way.", "Önce **bunun** yolunu aç."),
            "chain_go" => Lang.T("Now they leave **TOGETHER**!", "Şimdi ikisi **BİRLİKTE** çıkar!"),
            "practice_chain" => Lang.T("Now take out the other pair **yourself**!", "Şimdi diğer çifti **sen** çıkar!"),
            "wall_try" => Lang.T("Slide this one toward\nthe **WALL**.", "Bu parçayı **DUVARA**\ndoğru kaydır."),
            "wall_why" => Lang.T("The **WALL** stopped it!\nNo exit through a walled edge.", "**DUVAR** durdurdu!\nDuvarlı kenardan çıkış yok."),
            "wall_go" => Lang.T("Take it out where\nthere's **no wall**.", "**Duvarsız** yönden çıkar."),
            "practice_wall" => Lang.T("Now take this one out **yourself**!", "Şimdi bunu **sen** çıkar!"),
            "lesson_scissors" => Lang.T("Tap the **SCISSORS**!", "**MAKASI** seç!"),
            "lesson_scissors_target" => Lang.T("Cut **this** link!", "**Bu** bağı kes!"),   // PM_133 §3.2
            "lesson_freed" => Lang.T("Now slide **this** one!", "Şimdi **bunu** kaydır!"),   // PM_133 §3.4
            // PM_140 tur 1 (blind viewer on 25 twice: "the wand takes pieces away"; PM_138 §5: it must say the wand
            // straightens the region's tabs): the wand's freed step says what the gold edges show
            "lesson_wand_freed" => Lang.T("The wand **flattened** the tabs!\nNow slide **this**.", "Değnek çıkıntıları **düzeltti**!\nŞimdi **bunu** kaydır."),
            "lesson_wand_freed_short" => Lang.T("Tabs **flattened**! Slide **this**.", "Çıkıntılar **düzeldi**! **Bunu** kaydır."),   // 390 x 664's one line
            "lesson_hammer_bomb_stuck" => Lang.T("The hammer can't break **bombs**.", "Çekiç **bombayı** kıramaz."),   // PM_133 §3
            "lesson_scissors_what" => Lang.T("The scissors **cut the link**\nbetween two pieces.", "Makas iki parçanın\n**bağlantısını keser**."),
            "lesson_scissors_when" => Lang.T("Use the **scissors** to free\npieces that are caught.", "Takılan parçaları açmak\niçin **makası** kullan."),   // PM_133 §3.5
            "lesson_hammer" => Lang.T("Tap the **HAMMER**!", "**ÇEKİCİ** seç!"),
            "lesson_hammer_target" => Lang.T("Break the one **in its way**!", "**Yolunu kapatanı** kır!"),
            // PM_132 §3.1
            "lesson_hammer_intro" => Lang.T("This bomb's way is **closed**;\nopening it takes long.", "Bu bombanın yolu **kapalı**,\naçması uzun sürer."),
            "lesson_hammer_bomb" => Lang.T("Hit the bomb.", "Bombaya vur."),
            "lesson_hammer_go" => Lang.T("Now take the **bomb** out!", "Şimdi **bombayı** çıkar!"),
            "practice_hammer" => Lang.T("Now use it **yourself**!", "Şimdi **sen** kullan!"),
            "practice_wand" => Lang.T("Now use it **yourself**!", "Şimdi **sen** kullan!"),
            "practice_scissors" => Lang.T("Now cut **yourself**!", "Şimdi **sen** kes!"),
            "practice_clock" => Lang.T("When time runs low, use it **yourself**!", "Süren azalınca **sen** kullan!"),
            // PM_132 §3.2
            "lesson_clock_intro" => Lang.T("Time is **running out**!\nYou can't finish this board.", "Süre **azalıyor**! Bu\ntahtayı bitiremezsin."),
            "lesson_hammer_what" => Lang.T("The hammer breaks a piece\nin **one hit**.", "Çekiç bir parçayı\n**tek vuruşta kırar**."),
            "lesson_hammer_when" => Lang.T("Use the **hammer** to break\na piece in the way.", "Yolu kapatan parçayı\nkırmak için **çekici** kullan."),
            "lesson_clock" => P21BoosterArt ? Lang.T("Tap the **CLOCK**!", "**SAATİ** seç!") : Lang.T("The **CLOCK** adds 20 seconds!", "**SAAT** 20 saniye ekler!"),
            "lesson_clock_free" => Lang.T("Be quick, time has **stopped**!", "Hızlı ol, süre **durdu**!"),
            "lesson_clock_again" => Lang.T("Time is **running** again.", "Süre yeniden **akıyor**."),
            "lesson_clock_when" => Lang.T("Use the **clock** when\ntime runs low.", "Süre azalınca **saati** kullan."),
            "lesson_wand" => P21BoosterArt ? Lang.T("Tap the **WAND**!", "**DEĞNEĞİ** seç!") : Lang.T("The **WAND** reshuffles the tabs!", "**DEĞNEK** çıkıntıları yeniden dizer!"),
            // PM_133_EK §1: try it, it sticks; after the wand the same piece gets out
            "lesson_wand_try" => Lang.T("Try sliding **this**.", "**Bunu** kaydırmayı dene."),
            "lesson_wand_try_stuck" => Lang.T("This area is **jammed**!", "Bu bölge **sıkışık**!"),
            "lesson_wand_try_short" => Lang.T("Try sliding **this**.", "**Bunu** kaydırmayı dene."),   // PM_138 §2.1
            "bomb_try_tiny" => Lang.T("Clear **its way**.", "**Yolunu** aç."),   // PM_139 §5 (664, 11: the way up splits the strip over the board)
            "bomb_go_tiny" => Lang.T("Take the **BOMB** out!", "**BOMBAYI** çıkar!"),
            "lesson_wand_try_tiny" => Lang.T("Slide **this**.", "**Bunu** kaydır."),   // PM_138 §2.1 (664: short enough to sit beside its way)
            // PM_138 §2.5: the jam's line and the wand's choice in one box (no stuck line and 2.4 s wait before it)
            "lesson_wand_jam" => Lang.T("This area is **jammed**!\nTap the **WAND**!", "Bu bölge **sıkışık**!\n**DEĞNEĞİ** seç!"),
            "lesson_wand_jam_short" => Lang.T("**Jammed**! Tap the **WAND**!", "**Sıkışık**! **DEĞNEĞİ** seç!"),   // PM_138 §2.1: 664, over the board
            "lesson_wand_out" => Lang.T("Now it **got out**!", "Şimdi **çıktı**!"),
            "lesson_wand_target" => Lang.T("Pick **this** area.", "**Bu** bölgeyi seç."),
            "lesson_wand_confirm" => Lang.T("Now **confirm**.", "Şimdi **onayla**."),
            "lesson_wand_what" => Lang.T("The wand **flips the tabs** in that\narea: stuck pieces slip free.", "Değnek bölgedeki çıkıntıların\n**yönünü çevirir**: sıkışan kurtulur."),
            "lesson_wand_what_flat" => Lang.T("The wand **flattens the tabs** in that\narea: stuck pieces slip free.", "Değnek bölgedeki çıkıntıları\n**düzleştirir**: sıkışan kurtulur."),
            "lesson_wand_when" => Lang.T("Use the **wand** when\nan area is jammed.", "Bir bölge sıkışınca\n**değneği** kullan."),
            /* PM_139 §5 (5)(6): 390 x 664, no room over the board for the box: the step's one line (its subject and its
               pointer word kept). A step with none says its own words on one line when they fit (GameRoot.Lesson127). */
            "lock_intro_line" => Lang.T("**LOCKED**: it can't move till it opens.", "**KİLİTLİ**: açılmadan çıkamaz."),
            "bomb_lesson_line" => Lang.T("**BOMBS** drop by **1** each move.", "**BOMBA**: her hamlede **1 azalır**."),
            "bomb_rule_line" => Lang.T("Get the **bomb** out before **0**!", "**0** olmadan **bombayı** çıkar!"),
            "bomb_go_line" => Lang.T("Way clear! Take the **BOMB** out!", "Yolu açık! **BOMBAYI** çıkar!"),
            "wall_try_line" => Lang.T("Slide this toward the **WALL**.", "Bunu **DUVARA** doğru kaydır."),
            "wall_why_line" => Lang.T("The **WALL** stopped it! No exit.", "**DUVAR** durdurdu! Çıkış yok."),
            "wall_go_line" => Lang.T("Take it out where there's **no wall**.", "**Duvarsız** yönden çıkar."),
            "lesson_scissors_when_line" => Lang.T("Free caught pieces with **scissors**.", "Takılanı **makasla** aç."),
            "lesson_wand_when_line" => Lang.T("Jammed area? Use the **wand**.", "Bir bölge sıkışınca **değneği** kullan."),
            "lesson_clock_intro_line" => Lang.T("Time is **running out**! Can't finish.", "Süre **azalıyor**! Bitiremezsin."),
            "lesson_clock_when_line" => Lang.T("Time running low? Use the **clock**.", "Süre azalınca **saati** kullan."),
            "lesson_hammer_intro_line" => Lang.T("This bomb's way is **closed**.", "Bu bombanın yolu **kapalı**."),
            "lesson_hammer_when_line" => Lang.T("Break a blocker with the **hammer**.", "Yolu kapatanı **çekiçle** kır."),
            "retry" => Lang.T("Try again!", "Tekrar dene!"),
            "lock_open" => Lang.T("Unlocked!", "Kilit açıldı!"),
            "bomb_clear" => Lang.T("Bomb cleared!", "Bomba söndü!"),
            "rule" => Lang.T("Pull every piece out\nwithout hitting other pieces!", "Tüm parçaları diğer parçalara\nçarpmadan dışarı çek!"),
            "stuck" => Lang.T("Stuck! Pull pieces out without hitting other pieces.", "Takıldı! Parçaları başka parçalara çarpmadan dışarı çekmelisin."),
            "nail" => NailBody,
            "bomb" => Lang.T("Free the bomb before its fuse runs out!", "Fitili bitmeden bombayı çıkar!"),
            "chain" => Lang.T("Chained pieces leave together. Clear both paths.", "Zincirli parçalar birlikte çıkar. İkisinin de yolunu aç."),
            "wall" => Lang.T("Pieces can't pass through red-white walls.", "Parçalar kırmızı-beyaz duvardan geçemez."),
            "scissors" => TutorialCopy("tap_scissors") + "\n" + ScissorsHint,
            "hammer" => TutorialCopy("tap_hammer") + "\n" + HammerHint,
            "wand" => P21BoosterArt ? Lang.T("Choose a region, then confirm.\nOnly its connections change.", "Bir bölge seç, sonra onayla.\nYalnız o bölgenin bağlantıları değişir.") : Lang.T("Shuffle the tabs.\nSame picture, new connections.", "Çıkıntıları yeniden dizer.\nResim aynı kalır, kilitler değişir."),
            "clock" => TutorialCopy("tap_clock") + "\n" + (P21BoosterArt ? ClockFreeze : ClockDone),
            _ => ""
        };
        public static string MyAvatar => Lang.T("My avatar", "Avatarım");
        public static string ProfileTitle => Lang.T("Profile", "Profil");
        public static string ChangeAvatar => Lang.T("Change avatar", "Avatarı değiştir");
        public static string Count(int n) => n.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo(Lang.Tr ? "tr-TR" : "en-US"));
        public static string SavedTotal(int n) => Lang.T($"{Count(n)} Jiggles saved", $"{Count(n)} Jiggle kurtarıldı");
        public static string Milestone(int i) => Lang.T(new[] { "Frame", "Badge", "Portrait" }[i], new[] { "Çerçeve", "Rozet", "Portre" }[i]);
        public static string Minutes(int n) => Lang.T($"{n} min", $"{n} dk");
        /* PM_126 §4: under a minute in seconds, then minutes (an hour and more: h and min). */
        public static string PlayTime(int seconds) => seconds < 60 ? Seconds(System.Math.Max(0, seconds))
            : seconds < 3600 ? Minutes(seconds / 60)
            : Lang.T($"{seconds / 3600} h {seconds / 60 % 60} min", $"{seconds / 3600} sa {seconds / 60 % 60} dk");
        public static string Seconds(int n) => Lang.T($"{n} sec", $"{n} sn");
        public static string ProfileStat(int i) => Lang.T(
            new[] { "Level", "Saved Jiggles", "Total time", "First try", "Achievements", "Average time left" }[i],
            new[] { "Bölüm", "Kurtarılan Jiggle", "Toplam süre", "İlk denemede", "Başarı", "Ortalama kalan süre" }[i]);
        public static string AchievementName(int i) => Lang.T(
            new[] { "First Painting", "Collector", "Museum Owner", "Bomb Expert", "Cool Head", "Flawless", "Fast Fingers", "Chain Breaker", "Defy the Count" }[i],
            new[] { "İlk Tablo", "Koleksiyoncu", "Müze Sahibi", "Bomba İmha Uzmanı", "Soğukkanlı", "Hatasız", "Hızlı Parmaklar", "Zincir Kıran", "Kont'a Kafa Tut" }[i]);
        public static string AchievementCondition(int i) => Lang.T(
            new[] { "Win 1 level", "Win 10 levels", "Win 40 levels", "Win 10 bomb levels on your first try", "Win with less than 3 seconds left", "Win with no jams", "Win 10 levels with at least half the time left", "Save 25 chained pieces in won levels", "Win all 7 hard levels" }[i],
            new[] { "1 bölüm kazan", "10 bölüm kazan", "40 bölüm kazan", "Bombalı 10 bölümü ilk denemede kazan", "Kalan süre 3 sn altında kazan", "Hiç sıkışmadan kazan", "10 bölümü en az yarı süre kalırken kazan", "Kazanılan bölümlerde 25 zincirli parça kurtar", "7 zor bölümün hepsini kazan" }[i]);
        public static string Tab(int index) => index == 0 ? Lang.T("Home", "Ev") : index == 1 ? Lang.T("Collection", "Koleksiyon") : index == 2 ? "Jiggles" : Lang.T("Achievements", "Başarılar");
        public static string CollectionNext => Lang.T("Next", "Sıradaki");
        public static string CollectionLevel => Lang.T("Level {0}", "Bölüm {0}");
        public static string CollectionEarned => Lang.T("Earned in Level {0}", "Bölüm {0}'de kazanıldı");
        public static string CollectionReplay => Lang.T("Play again", "Tekrar oyna");
        public static string CollectionDetail => Lang.T("Painting details", "Tablo detayı");
        public static string SettingsRow(int index) => index == 0 ? Lang.T("Sound", "Ses") : index == 1 ? Lang.T("Music", "Müzik") : Lang.T("Vibration", "Titreşim");
        public static string SettingsLanguage => Lang.T("Language", "Dil");
        public static string IntroWake => Lang.T("Tap to wake!", "Uyandır!");
        public static string IntroSkip => Lang.T("Skip", "Atla");
        public static string IntroEnding => Lang.T("Save the Jiggles!", "Jiggles'ı kurtar!");
        public static string ReplayStory => Lang.T("Watch the story again", "Hikâyeyi tekrar izle");
        public static string SettingsPrivacy => Lang.T("Privacy", "Gizlilik");
        public static string SettingsContact => Lang.T("Contact us", "Bize yaz");
        public static string TutorialFirst => Lang.T("Push this piece to save it", "Bu parçayı it ve kurtar");
        public static string TutorialNext => Lang.T("Now save this one", "Şimdi bunu kurtar");
        public static string HardTitle => Lang.T("Hard level", "Zor bölüm");
        public static string VeryHardTitle => Lang.T("Very hard level", "Çok zor bölüm");   // PM_82
        public static string HardBody => Lang.T("This one is a bit harder. Take your time, look first.", "Bu bölüm biraz daha zorlu. Acele etme, önce bak.");
        public static string HardStart => Lang.T("Start", "Başla");
        public static string Saved => Lang.T("Jiggles saved: {0}", "Kurtarılan Jiggles: {0}");
        public static string Settings => Lang.T("Settings", "Ayarlar");
        public static string SoundOn => Lang.T("Sound: On", "Ses: Açık");
        public static string SoundOff => Lang.T("Sound: Off", "Ses: Kapalı");
        public static string Close => Lang.T("Close", "Kapat");
        public static string MusicOn => Lang.T("Music: On", "Müzik: Açık");
        public static string MusicOff => Lang.T("Music: Off", "Müzik: Kapalı");
        public static string HapticsOn => Lang.T("Vibration: On", "Titreşim: Açık");
        public static string HapticsOff => Lang.T("Vibration: Off", "Titreşim: Kapalı");
        public static string Language => Lang.T("Language: English", "Dil: Türkçe");
        public static string Level => Lang.T("Level {0}", "Bölüm {0}");
        public static string Play => Lang.T("Play", "Oyna");
        public static string NailBody => Lang.T("Each move lowers the lock counter.\nAt zero, the piece is free.", "Her hamlede kilit sayacı azalır.\nSıfır olunca parça serbest kalır.");
        public static string Goal => Lang.T("Save the Jiggles!", "Jiggle'ları kurtar!");
        public static string Avatar => Lang.T("Choose your Jiggle", "Jiggle'ını seç");
        public static string Paused => Lang.T("Paused", "Durduruldu");
        public static string Resume => Lang.T("Continue", "Devam");
        public static string Restart => Lang.T("Restart", "Yeniden başla");
        public static string MainMenu => Lang.T("Main menu", "Ana menü");
        public static string MenuHint => Lang.T("Drag each piece the right way to clear the board.", "Her parçayı doğru yönde sürükleyip tahtayı boşalt.");
        public static string PlayLevel => Lang.T("Level {0}", "Bölüm {0}");   // PM_75: "Play ·" gone
        public static string Levels => Lang.T("Levels", "Bölümler");
        public static string Player => Lang.T("Player", "Oyuncu");
        public static string NamePrompt => Lang.T("Your name", "Adın");
        public static string TestLevels => Lang.T("Pick any level to test.", "Test için istediğin bölüme atla.");
        public static string UnlockHint => Lang.T("Beat a level to unlock the next one.", "Bir bölümü geçince sonraki açılır.");
        public static string SetComplete => Lang.T("Well done! All {0} levels cleared", "Tebrikler, {0} bölüm bitti");
        public static string PictureComplete => Lang.T("Picture complete!", "Resmi tamamladın");
        public static string BoardCleared => Lang.T("Board cleared!", "Tahta boşaldı!");
        public static string BombExploded => Lang.T("The bomb exploded", "Bomba patladı");
        public static string TimeUp => Lang.T("Time's up", "Süre doldu");
        public static string WinStats => Lang.T("{0} seconds left, {1} jams.", "{0} saniye kaldı, {1} kez takıldın.");
        public static string BombHint => Lang.T("Clear the bomb's path before the fuse runs out. The hammer breaks what blocks it.", "Fitil bitmeden bombanın yolunu açman gerekiyordu. Çekiç yolunu kapatanı kırar.");
        public static string TimeHint => P21BoosterArt ? Lang.T("{0} pieces left. ", "{0} parça kaldı. ") + ClockFreeze : Lang.T("{0} pieces left. The clock booster adds 20 seconds.", "{0} parça kaldı. Saat booster'ı 20 saniye ekler.");
        public static string NextLevel => Lang.T("Next level", "Sonraki bölüm");
        public static string Retry => Lang.T("Try again", "Tekrar dene");
        public static string Congratulations => Lang.T("Well done!", "Tebrikler!");
        public static string AskFun => Lang.T("Did you like this level?", "Bu bölümü beğendin mi?");
        public static string Liked => Lang.T("Liked", "Beğendim");
        public static string Disliked => Lang.T("Disliked", "Beğenmedim");
        public static string Thanks => Lang.T("Thanks!", "Teşekkürler!");
        public static string AskHard => Lang.T("How hard was it? 1 very easy · 10 very hard", "Ne kadar zordu? 1 çok kolay · 10 çok zor");
        public static string AskHardLost => Lang.T("Your rating still counts! How hard was it? (1–10)", "Kaybettin ama puanın önemli: ne kadar zordu? (1–10)");
        public static string RatingSaved => Lang.T("Saved, thanks!", "Kaydedildi, teşekkürler!");
        public static string SkipRating => Lang.T("Skip", "Geç");
        // PM_MESAJ_25: one question per cohort, after the name
        public static string AskProfileTitle => Lang.T("One question", "Tek bir soru");
        public static string AskProfile => Lang.T("Do you play puzzle games on your phone? (like Candy Crush or Royal Match)", "Telefonda bulmaca oyunları oynar mısın? (Candy Crush, Royal Match gibi)");
        public static string ProfileNever => Lang.T("Never", "Hiç");
        public static string ProfileSometimes => Lang.T("Sometimes", "Ara sıra");
        public static string ProfileOften => Lang.T("Often", "Sık");
        public static string Menu => Lang.T("Menu", "Menü");
        public static string Demo => Lang.T("This is a demo level.", "Bu bir demo bölüm.");
        public static string PlayAgain => Lang.T("Play again", "Tekrar oyna");
        public static string NewBooster => Lang.T("New booster: {0}", "Yeni booster: {0}");
        /* PM_121: the booster's own name in the card title (the level file's bintro title is Turkish only). */
        public static string BoosterName(string id, string fallback) => id switch
        {
            "scissors" => Lang.T("Scissors", "Makas"), "hammer" => Lang.T("Hammer", "Çekiç"),
            "wand" => Lang.T("Wand", "Değnek"), "clock" => Lang.T("Clock", "Saat"), _ => fallback,
        };
        public static string GotIt => Lang.T("Got it", "Anladım");
        public static string Use => Lang.T("Use", "Kullan");
        public static string Cancel => Lang.T("Cancel", "Vazgeç");
        public static string NailReleased => Lang.T("The lock opened", "Kilit kendiliğinden açıldı");
        public static string BackToEditor => Lang.T("Back to editor", "Editöre dön");
        public static string Scissors => Lang.T("SCISSORS", "MAKAS");
        public static string Wand => Lang.T("WAND", "DEĞNEK");
        public static string Hammer => Lang.T("HAMMER", "ÇEKİÇ");
        public static string Clock => Lang.T("CLOCK", "SAAT");
        public static string LockedLevel => Lang.T("LEVEL {0}", "{0}. BÖLÜM");
        public static string UnlocksAt => Lang.T("Unlocks at level {0}", "{0}. bölümde açılıyor");
        public static string ScissorsHint => Lang.T("Tap the joint you want to cut", "Kesmek istediğin birleşim noktasına dokun");
        public static string HammerHint => Lang.T("Tap the piece you want to break", "Kırmak istediğin parçaya dokun");
        public static string WandFailed => Lang.T("No new layout found. Your wand wasn't used.", "Değnek yeni bir dizilim bulamadı, hakkın harcanmadı");
        public static string ClockDone => Lang.T("+20 seconds", "+20 saniye");
        public static string AskWand => Lang.T("Use a wand?", "Değnek kullanılsın mı?");
        public static string WandBody => Lang.T("Shuffle all the tabs without changing the picture. Which pieces are locked together will change completely. You have {0} left.", "Tahtadaki tüm çıkıntılar yeniden dizilir. Resim değişmez ama hangi parçaların birbirine kilitli olduğu tamamen değişir. Elinde {0} tane kaldı.");
        public static string AskClock => Lang.T("Use a clock?", "Saat kullanılsın mı?");
        public static string ClockBody => Lang.T("Add 20 seconds to the timer. You have {0} left.", "Geri sayıma 20 saniye eklenir. Elinde {0} tane kaldı.");

        public static string BoosterName(Booster b) => b == Booster.Scissors ? Scissors : b == Booster.Wand ? Wand : b == Booster.Hammer ? Hammer : Clock;

        public static (string title, string body) BoosterQuestion(BoosterControls bar, Booster b)
        {
            var question = bar.Question(b);
            if (Lang.Tr) return question;
            // Core owns the stock; its question ends with the remaining count.
            var count = System.Text.RegularExpressions.Regex.Match(question.body, @"(\d+) tane kaldı\.$");
            return (b == Booster.Wand ? AskWand : AskClock,
                    count.Success ? string.Format(b == Booster.Wand ? WandBody : ClockBody, count.Groups[1].Value) : question.body);
        }

        /* Core keeps its original messages; translate them only at the drawing boundary. */
        public static string BoosterPrompt(BoosterControls bar)
        {
            string prompt = bar.Prompt;
            if (prompt == BoosterControls.ScissorsHint) return ScissorsHint;
            if (prompt == BoosterControls.HammerHint) return HammerHint;
            if (prompt == BoosterControls.WandFailed) return WandFailed;
            if (prompt == BoosterControls.ClockDone) return ClockDone;
            foreach (var b in BoosterExt.All)
                if (prompt == string.Format("{0}. bölümde açılıyor", bar.UnlockLevel(b)))
                    return string.Format(UnlocksAt, bar.UnlockLevel(b));
            return prompt;
        }
    }
}
