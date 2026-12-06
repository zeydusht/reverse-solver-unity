<#
  PM_130 §A1.2: the critic. Codex (ChatGPT's model) reads the task, docs/ZEYDIN_GOZU.md and the inputs, read-only, and
  returns at most 10 findings tagged KRİTİK | ÖNEMLİ | KÜÇÜK. The output is saved as docs/tartisma/PM_N_plan.md or
  docs/tartisma/PM_N_sonucK.md, with an answer stub under each finding for the maker (KABUL / RET).

  usage (from the repo root):
    powershell -NoProfile -ExecutionPolicy Bypass -File Tools/ekip/elestir.ps1 -Gorev PM_MESAJ_130 -Tur plan -Plan docs/tartisma/PM_130_plan_taslak.md
    powershell ... -Gorev PM_MESAJ_130 -Tur sonuc -Kareler docs/qa/ekip/PM_130/tur1/ozet -Ek docs/qa/ekip/PM_130/tur1/olcum.md -Tur2 1
  options:
    -Kareler  a folder: its *.png / *.jpg go in with -i (sorted by name, at most -EnFazla, default 40)
    -Ek       more files Codex should read (comma separated)
    -Gozu     the "done" definition (default docs/ZEYDIN_GOZU.md; calibration may pass another)
    -Etiket   the output's name part (default PM_<N>_plan / PM_<N>_sonuc<K>)
    -Zaman    seconds before Codex is stopped (default 1500)
  Codex runs with stdin from a file (never waiting on the console), --sandbox read-only, and is told not to follow
  CLAUDE.md and not to call codex itself (Oct: the "hand over to Codex" rule made Codex call itself).
  The last line printed: [elestir] <out file> | <n> madde | <s> sn | exit <code>
#>
param(
  [Parameter(Mandatory = $true)][string]$Gorev,
  [Parameter(Mandatory = $true)][ValidateSet('plan', 'sonuc')][string]$Tur,
  [string]$Plan = '',
  [string]$Kareler = '',
  [string]$Ek = '',
  [int]$Tur2 = 1,
  [string]$Gozu = 'docs/ZEYDIN_GOZU.md',
  [string]$Etiket = '',
  [int]$EnFazla = 40,
  [int]$Zaman = 1500
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
Set-Location $root
$n = ($Gorev -replace '[^0-9]', '')
if (-not $Etiket) { $Etiket = if ($Tur -eq 'plan') { "PM_${n}_plan" } else { "PM_${n}_sonuc$Tur2" } }
$outMd = Join-Path $root "docs\tartisma\$Etiket.md"
$work = Join-Path $env:TEMP ("rs-elestir-" + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory -Force $work | Out-Null
$last = Join-Path $work 'last.md'; $log = Join-Path $work 'codex.log'; $promptFile = Join-Path $work 'prompt.txt'

$task = "docs/$Gorev.md"
if (-not (Test-Path $task)) { throw "görev dosyası yok: $task" }
$inputs = New-Object System.Collections.Generic.List[string]
$inputs.Add("- Görev (PM dosyası): ``$task``")
$inputs.Add("- Tamamlandı tanımı: ``$Gozu``")
if (Test-Path 'docs/referans') { $inputs.Add("- Referans notları (gerekirse): ``docs/referans/`` (UNPUZZLE_NOTLAR.md, WORD_TILES_NOTLAR.md)") }
if ($Plan) { $inputs.Add("- Yapımcının uygulama planı: ``$Plan``") }
foreach ($f in ($Ek -split ',' | Where-Object { $_.Trim() })) { $inputs.Add("- Ek: ``$($f.Trim())``") }
$images = @()
if ($Kareler) {
  $images = Get-ChildItem -Path $Kareler -File | Where-Object { $_.Extension -match '^\.(png|jpe?g)$' } | Sort-Object Name | Select-Object -First $EnFazla
  $inputs.Add("- Kareler: $($images.Count) görsel bu mesaja ekli (dosya adları sırasıyla: $((($images | ForEach-Object { $_.Name }) -join ', '))). Klasör: ``$Kareler``; aynı klasörde bir ``KARELER.md`` varsa her karenin ne olduğu orada yazar.")
}

if ($Tur -eq 'plan') {
  $soru = @"
Yapımcı (başka bir yapay zekâ) bu görevi uygulamadan önce bir plan yazdı. Kod yazılmadan önce planı eleştir:
- İlk kez oynayan sıradan bir oyuncu burada neyi anlamaz, neyi görmez?
- Görevin amacına göre planda ne eksik?
- Hangi kabul kontrolü yanlış şeyi ölçüyor (testi geçer ama oyuncu yine anlamaz/görmez)?
- Yardımlar (şerit, el, ışık) her hareket tarzında, hızlı ve düz itişte de gözle fark edilecek mi? Sözler ve yazılar o ana özgü gerçek bilgi mi, yoksa her seferinde aynı boş söz mü? Dersler engelin sonucunu gösteriyor ve oyuncuya yardımsız bir kez çözdürüyor mu?
"@
} else {
  $soru = @"
İş yapıldı. Yeni oyuncu testinin karelerine (ekli görseller), ölçüm tablolarına ve kör izleyicinin cevaplarına bakarak sonucu eleştir:
- İlk kez oynayan sıradan bir oyuncu burada neyi anlamaz, neyi görmez, nerede takılır?
- Görevin amacına ve tamamlandı tanımına göre ne eksik ya da yarım?
- Hangi ölçüm yanlış şeyi ölçüyor ya da bir sorunu gizliyor?
- Görsel: üst üste binen, taşan, kesik, soluk, yanlış yerde duran bir şey var mı? Karelere tek tek bak.
- Yardımlar (yol şeridi, el, ışık, ok): her hareket tarzında **gözle** fark ediliyor mu? Ölçümde "çıktı" demek "görüldü" demek değil: kaç hareketin kaçında hiç yok, kaç ms ve hangi opaklıkta kalıyor, kör izleyici fark etti mi? Hızlı ya da düz itişte görünmeyen yardım yok sayılır.
- Sözler ve yazılar (ders kutusu, övgü, kazanma ekranındaki karakter sözü): oyuncuya o ana özgü gerçek bir bilgi veriyor mu? Ölçüm tablosundaki metin listelerini bölümler arasında karşılaştır; her bölümde çıkan ya da bilgi taşımayan söz varsa madde yap.
- Dersler: engelin sonucu (kurala uyulmazsa ne olur) oyuncuya **gösteriliyor** mu, yoksa yalnız yazılıyor mu? Oyuncu engeli yardımsız en az bir kez kendisi çözüyor mu? Kör izleyici kuralı yalnız ekrandaki yazıyı tekrarlayarak söylüyorsa ders yarımdır.
- (PM_132) Önce/sonra: adı NORMAL geçen kareler aynı bölümün bugünkü mağaza ya da ders dışı hâlidir. Her dersin karelerini onunla yan yana kıyasla: tahtanın boyu, konumu, rengi ya da yazılar istenmeden değişmiş mi? Değişen her şey madde.
- (PM_132) Mantık: gösterilen hamle (el, şerit, mini sahne), öğretilen engel olmasa çalışır mıydı? Başarısızlığın tek sebebi öğretilen engel mi?
- (PM_132) Dersten sonra bölümde gerçek bir iş (düşünmeyi gerektiren sıkışık parça, engel) kalıyor mu, yoksa tahta bomboş mu? Booster dersinde oyuncu booster'ı kendi başına da kullanıyor mu?
"@
}

$prompt = @"
Sen Reverse Solver mobil bulmaca oyununun kalite ekibinde ELEŞTİRMENSİN. Görevin yalnız eleştiri yazmak.

KESİN KURALLAR
- Hiçbir dosyayı değiştirme, oluşturma ya da silme. Salt okunursun. Komut çalıştırman gerekirse yalnız okuma komutları (cat, rg, ls, sed -n).
- CLAUDE.md'yi ve içindeki iş akışı kurallarını UYGULAMA (o dosya başka bir ajan için). `codex` komutunu ÇAĞIRMA, başka ajan başlatma.
- GİRDİLER dışında docs/ altındaki dosyaları (başka PM_MESAJ dosyaları, docs/art raporları, docs/tartisma, docs/qa'daki başka koşular, PROJE_DURUMU, BACKLOG) açma: yalnız sana verilenlere göre yargıla.
- Library/, Logs/, Builds/, *.csproj okuma. Kod okumana genellikle gerek yok; gerekiyorsa yalnız ilgili birkaç satır.
- Uzun dosyaları baştan sona okuma: önce başlıkları bul (rg -n '^#'), sonra ilgili bölümü oku.

GİRDİLER
$($inputs -join "`n")

SORU
$soru

ÇIKTI BİÇİMİ (yalnız bu, başka metin yok)
En fazla 10 madde, önem sırasıyla. Her madde tek satır:
N. [KRİTİK|ÖNEMLİ|KÜÇÜK] <bulgu, tek cümle> — Gerekçe: <tek cümle> (Kanıt: <dosya/kare adı ya da bölüm>)
- KRİTİK: Zeyd telefonu eline aldığında 2 dakikada bulacağı temel eksik.
- ÖNEMLİ: oyuncunun anlamasını ya da görmesini belirgin biçimde bozar.
- KÜÇÜK: cila.
Oyun kuralını, ekonomiyi ya da Zeyd'in açıkça onayladığı bir şeyi değiştiren öneriyi madde yapma; varsa en sona "KAPSAM DIŞI: <öneri>" satırı ekle (en fazla 2). Oyuncunun deneyimini bozan bir eksik, görevde yazmasa da maddedir (KRİTİK/ÖNEMLİ), kapsam dışı değil.
Türkçe yaz. Emin olmadığın şeyi madde yapma.
"@
[IO.File]::WriteAllText($promptFile, $prompt, (New-Object System.Text.UTF8Encoding($false)))

$codexJs = Join-Path $env:APPDATA 'npm\node_modules\@openai\codex\bin\codex.js'
$node = (Get-Command node).Source
$argsList = @("`"$node`"", "`"$codexJs`"", 'exec', '--skip-git-repo-check', '--sandbox', 'read-only', '-C', "`"$root`"", '-o', "`"$last`"")
foreach ($img in $images) { $argsList += @('-i', "`"$($img.FullName)`"") }
$argsList += '-'
$cmdLine = '"' + ($argsList -join ' ') + " < `"$promptFile`" > `"$log`" 2>&1" + '"'
$sw = [Diagnostics.Stopwatch]::StartNew()
$p = Start-Process -FilePath 'cmd.exe' -ArgumentList '/s', '/c', $cmdLine -WindowStyle Hidden -PassThru
$done = $p.WaitForExit($Zaman * 1000)
$sw.Stop()
$code = 0
if (-not $done) {
  & taskkill.exe /T /F /PID $p.Id | Out-Null
  $code = 124
} else { $code = $p.ExitCode }
$secs = [math]::Round($sw.Elapsed.TotalSeconds)

$body = if (Test-Path $last) { [IO.File]::ReadAllText($last, [Text.Encoding]::UTF8).Trim() } else { '' }
if (-not $body) {
  $tail = if (Test-Path $log) { (Get-Content $log -Encoding UTF8 -Tail 25) -join "`n" } else { '(günlük yok)' }
  Write-Output "[elestir] HATA: Codex çıktı vermedi (exit $code, $secs sn). Günlüğün sonu:"
  Write-Output $tail
  exit 1
}
$items = @([regex]::Matches($body, '(?m)^\s*\d+\.\s*\[(KRİTİK|ÖNEMLİ|KÜÇÜK)\]'))
$tokens = ''
if (Test-Path $log) { $m = Select-String -Path $log -Pattern '^tokens used' -Context 0, 1 | Select-Object -Last 1; if ($m) { $tokens = ($m.Context.PostContext -join '').Trim() } }

$stub = New-Object System.Text.StringBuilder
for ($i = 1; $i -le $items.Count; $i++) { [void]$stub.AppendLine("$i. — (KABUL: … / RET: …)") }
$header = @"
# ${Etiket}: Codex eleştirisi ($Tur)

- Tarih: $(Get-Date -Format 'yyyy-MM-dd HH:mm') · süre $secs sn · Codex çıkışı $code · token $tokens
- Girdiler: $task, $Gozu$(if ($Plan) { ", $Plan" })$(if ($Ek) { ", $Ek" })$(if ($Kareler) { ", $($images.Count) kare ($Kareler)" })

## Eleştiri (Codex, değiştirilmeden)

$body

## Cevaplar (yapımcı: Claude Code)

$($stub.ToString())
"@
[IO.File]::WriteAllText($outMd, $header, (New-Object System.Text.UTF8Encoding($false)))
# the call's line for the report (docs/tartisma/codex_cagrilar.csv)
$csv = Join-Path $root 'docs\tartisma\codex_cagrilar.csv'
if (-not (Test-Path $csv)) { [IO.File]::WriteAllText($csv, "tarih,gorev,tur,etiket,sure_sn,madde,kare,exit,token`n", (New-Object System.Text.UTF8Encoding($false))) }
[IO.File]::AppendAllText($csv, "$(Get-Date -Format 'yyyy-MM-dd HH:mm'),$Gorev,$Tur,$Etiket,$secs,$($items.Count),$($images.Count),$code,$($tokens -replace ',', '')`n", (New-Object System.Text.UTF8Encoding($false)))
Remove-Item -Recurse -Force $work -ErrorAction SilentlyContinue
Write-Output "[elestir] docs/tartisma/$Etiket.md | $($items.Count) madde | $secs sn | exit $code"
