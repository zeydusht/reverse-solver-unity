# PM_140 §1a: ders denetimi (önce / sonra)

**Nasıl ölçüldü:** oyunun kendi ölçeri (`GameRoot.Tempo140`, yalnız `&qa=1`). Her karede ders adımının durumunu yazar ve süreleri toplar. Yeni oyuncu testçisi bu sayıları okur (390×844, düz tarz; sabırsız tarzın denemeleri ayrı tabloda).
- **Önce:** p139 kodu + ölçer (build A, TestFlight 14 ile aynı ders davranışı).
- **Sonra:** PM_140 kodu (son build).

**Durumlar:**

| Durum | Anlamı | Ölü mü? |
|---|---|---|
| `anim` | Hamle animasyonu: kayma, çarpıp geri sekme, çıkış uçuşu, booster etkisi. Kilit kırılması, kesilme ve patlama da hamlenin sonucu olarak buraya sayılır. | Hayır (PM: sayılmaz) |
| `zorunlu` | Adım yalnız kendi parçasını oynatıyor. Başka parça itilirse olmaz. | Hayır, ama zorunlu adım olarak sayılır |
| `open` | Tahta serbest: her parça oynar. | Hayır |
| `tap` | Açıklama ya da "takıldı" yazısı her dokunuşla geçiyor. | Hayır |
| `kapi_tahta` | Açıklama ilk 0,3 sn'sinde. Dokunuş henüz geçmez, ama bir parçayı sürüklemek yazıyı kapatır ve hamleyi yaptırır. | Hayır (yalnız "sonra"da var) |
| `kapi` | Açıklamanın okuma kapısı: dokunuş da, parça da işe yaramıyor. | **Evet** |
| `kurulus` | Bölüm açılışı, ilk yazıdan önce. | **Evet** |
| `sonuc` | Engelin cevabı: kilidin kırılması, kesilme/patlama, çekicin reddi, takılmanın sekmesi. Parça durdu ama engel hâlâ "konuşuyor" (en çok 0,35 sn). "Tepki" sütununda ayrı sayılır. | Hayır, ayrı sayılır (Claude Code yorumu: hamle animasyonunun parçası; planda Codex #2 KABUL) |
| `bekle` | Hiçbir şey oynamıyor, yazı gelmedi; dokunuş yutuluyor (eski "≥ 1 sn yazısız"). | **Evet** |
| `takildi` | Takılmanın kırmızısı ile "takıldı" yazısı arası; dokunuş yutuluyor. | **Evet** |
| `ovgu` | "Harika!" kutuda (0,8 sn); dokunuş yutuluyor. | **Evet** |
| `geri` | Uygulamada kaybedince "tekrar dene" geri sarması. | **Evet** |
| `donma` | Bir kare 0,25 sn'den uzun sürdü (yalnız son build'in ölçerinde). Testte tek bir tane var: bölüm açıldıktan ~0,6 sn sonra 1,2–1,4 sn. Ders kapalıyken (`&ders=0`) de aynı ve oyunun kendi işi 15 ms; taze sayfada doğrudan bağlantıyla açılan ilk bölümün ilk çizimi. Gerçek oyunda bölüme menüden girilir ve menü o bölümü önceden çiziyor. | Ayrı gösterilir, ders ölüsüne katılmaz |

"Aralık": hamle animasyonunun bittiği andan sıradaki yazının çıktığı ana kadar geçen süre.
