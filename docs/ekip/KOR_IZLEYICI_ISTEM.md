# Kör izleyici: çağırma metni (PM_130 §A1.3b)

Ana Claude her ders bölümü için **ayrı** bir alt ajan açar (taze bağlam, `model: sonnet`), aşağıdaki metni `<...>` yerlerini doldurarak verir. Alt ajan yalnız `.claude/agents/yeni-oyuncu.md`'yi ve verilen kare klasörünü okur; PM dosyası, ZEYDIN_GOZU ve rapor görmez. Cevabı `docs/qa/ekip/PM_N/<koşu>/kor_izleyici.md`'ye olduğu gibi yazılır.

```
Rolün ve kuralların şu dosyada: <kök>/.claude/agents/yeni-oyuncu.md — önce onu oku ve tam uygula (üstteki tools/model satırları seni ilgilendirmez).
Sonra YALNIZ şu klasörü oku: <kök>/docs/qa/ekip/PM_N/<koşu>/<bölüm>/ozet/
  1. KARELER.md (karelerde SENİN ne yaptığın ve dokunma kaydın; oyunun ne yaptığını karelerden çıkar)
  2. k01.jpg, k02.jpg, … sırayla, hepsini.
Başka hiçbir dosyayı açma, klasörün dışına çıkma.
Bölümün amacı (tek cümle): "<ör. Bu bölüm bombayı öğretiyor.>"
Cevabını yeni-oyuncu.md'deki biçimde, Türkçe yaz; son satır "KURAL: …".
```

**Geçme ölçütü:** 1. cevap (ve son satır) engelin/aracın kuralını doğru söylüyorsa **geçti**; "anlamadım", yanlış ya da yalnız ekrandaki yazının tekrarı (neden-sonuç yok) ise **kaldı**.
