-- 021: model v3.1 on-kaydi (soft launch'in 100 bolumu, set sl100) + PM_82 hedefleri + zorluk olcer.
-- PM, 28 Kasim 2026. ZEYD ONAYIYLA uygulanir. 019, 020 ve 020b'den SONRA.
-- GERI ALINAMAZ: run dondurulunca (frozen_at) tahminler degistirilemez ve silinemez (009: block_frozen_predictions).
-- Neden: soft launch verisi gelmeden once tahmini kilitlemek modelin TEK durust sinavi. pt1'de eski kayitlar boyle sinandi
-- (v0.1 20,1 puan yanildi, v1 15,0; araliklar bolumlerin yalniz %26-32'sini kapsadi). v3.1'in araliklari sinavda %87,5 / %97,5.
-- Uretici: Tools/model/onkayit_021.py (tahminler out/v4/sl100_tahmin.csv). Yerelde sinandi: Tools/model/oyuncu/tahmin/sqltest/test_021.py.
-- Dosya ikinci kez uygulanirsa hicbir sey degismez (kosu donmussa tahmin eklenmez, hedef ve kosu varsa atlanir).

insert into public.model_runs (run_id, model, set_name, git_commit, description, assumptions, backtest)
values ('v3.1-2026-11-28',
        'v3.1: pt1 hamlelerinden ogrenilmis insan botlari (29.989 karar) + Monte Carlo + kalibrasyon + kayma duzeltmesi + durust aralik',
        'sl100', null,
        'Tools/model: sl100_v4.py (tahmin), belirsizlik.py (mu, tau), v4_oyuncu_bot.py + v4_keskinlik.py (v4 adaylari), sinav.py. Belge: docs/model/EGITIM_GUNLUGU.md bolum 9.',
        '{"nufus": "pt1 oyunculari (54 kisi, cogu arkadas). Magaza oyuncusu daha zayif olabilir: tahminler kolay tarafta yanilabilir.", "deneme": "ilk deneme, booster yok, cikis (quit) sayilmaz; devamla kazanma kazanma sayilmaz", "kayma_duzeltmesi": "mu = 0.214 (logit), sinav tahminlerinden", "hata": "tau = 0.754 (logit), 40. bolumden sonra x1.25 (pt1 verisinin disi)", "aralik": "p_win1_lo / hi = gercek oranin %80 araligi; %90 araligi detail.lo90 / hi90", "onsel_m": "zorluk olcerde tahminin kac deneme degerinde sayilacagi: 1/(tau^2 p(1-p)) - 1", "deneyim": "secim beyninin deneyim terimi 40. bolumde sabitlenir (disdegerleme yok)", "hedefler": "PM_82 zorluk egrisi (rsmodel/hedef.py)"}'::jsonb,
        '{"sinav": "5 kat, 8 bolum disarida, secim beyni ve kalibrasyon yalniz egitim bolumlerinden (sim_cv.py)", "mae_puan": 14.9087, "logloss_deneme": 0.4344, "brier_deneme": 0.1386, "korelasyon": 0.843, "spearman": 0.849, "sans_tabani_mae": 7.86, "hep_ortalama_mae": 30.6, "aralik_kapsama_80": 0.875, "aralik_kapsama_90": 0.975, "eski_onkayitlar_pt1": {"v0.1_mae": 20.1, "v1_mae": 15.0, "aralik_kapsama": "%26-32"}, "v4_adaylari": "oyuncuya gore bot / keskinlik / istif: hicbiri v3ten anlamli iyi degil (out/v4b/ozet.json)"}'::jsonb)
on conflict (run_id) do nothing;

-- satir: level_id|surum|slot|rol|p|alt80|ust80|alt90|ust90|bomba|sure|kalan_sure|sim_ham|kalibre|onsel_m|tau|p_ust|p_alt|durum|hedef_alt|hedef_ust|oyun
with v as (
  select string_to_array(btrim(x, E' \n'), '|') as a
  from unnest(string_to_array('S41|1|1|guide|0.9557|0.8914|0.9827|0.8619|0.9868|0.0|0.0|0.917|1.0|0.9457|40.5|0.754|0.0|0.123|b|0.9|1.0|400;
S42|2|2|learn|0.9557|0.8914|0.9827|0.8619|0.9868|0.0|0.0|0.76|1.0|0.9457|40.5|0.754|0.0|0.123|b|0.9|1.0|400;
S43|2|3|lesson|0.9557|0.8914|0.9827|0.8619|0.9868|0.0|0.0|0.751|1.0|0.9457|40.5|0.754|0.0|0.123|b|0.9|1.0|400;
SL004|1|4|learn|0.9487|0.8756|0.9798|0.8425|0.9846|0.0|0.0513|0.629|0.995|0.9372|35.1|0.754|0.0|0.17|b|0.9|1.0|400;
SL005|1|5|learn|0.9521|0.8833|0.9812|0.8519|0.9857|0.0|0.0479|0.609|0.9975|0.9414|37.6|0.754|0.0|0.146|b|0.9|1.0|400;
SL006|1|6|learn|0.9557|0.8914|0.9827|0.8619|0.9868|0.0|0.0|0.591|1.0|0.9457|40.5|0.754|0.0|0.123|b|0.9|1.0|400;
Z24|4|7|lesson|0.9454|0.8682|0.9785|0.8336|0.9836|0.0|0.0546|0.473|0.9925|0.9332|33.1|0.754|0.0|0.193|b|0.9|1.0|400;
SL008|1|8|learn|0.9557|0.8914|0.9827|0.8619|0.9868|0.0|0.0|0.597|1.0|0.9457|40.5|0.754|0.0|0.123|b|0.9|1.0|400;
SL009|1|9|learn|0.9557|0.8914|0.9827|0.8619|0.9868|0.0|0.0|0.561|1.0|0.9457|40.5|0.754|0.0|0.123|b|0.9|1.0|400;
SL010|1|10|learn|0.922|0.818|0.9688|0.7737|0.9761|0.0|0.078|0.436|0.9725|0.9051|23.4|0.754|0.0|0.359|b|0.9|1.0|400;
S46|3|11|lesson|0.9557|0.8914|0.9827|0.8619|0.9868|0.0|0.0|0.869|1.0|0.9457|40.5|0.754|0.0|0.123|b|0.9|1.0|400;
SL012|1|12|learn|0.8294|0.6491|0.9274|0.5845|0.9438|0.1706|0.0|0.643|0.8625|0.797|11.4|0.754|0.0|0.793|z|0.9|1.0|400;
S47|4|13|learn|0.9557|0.8914|0.9827|0.8619|0.9868|0.0|0.0|0.622|1.0|0.9457|40.5|0.754|0.0|0.123|b|0.9|1.0|400;
SL014|1|14|hard|0.4866|0.2651|0.7136|0.2152|0.7662|0.5038|0.0095|0.355|0.325|0.4335|6.0|0.754|0.472|0.227|b|0.35|0.5|400;
SL015|1|15|normal|0.7788|0.5726|0.9025|0.5047|0.9241|0.2212|0.0|0.57|0.7875|0.7398|9.2|0.754|0.264|0.416|b|0.75|0.85|400;
SL016|1|16|normal|0.8692|0.7166|0.9458|0.6579|0.9583|0.1308|0.0|0.615|0.915|0.8429|14.5|0.754|0.584|0.146|k|0.75|0.85|400;
SL017|1|17|normal|0.7886|0.5866|0.9074|0.519|0.928|0.2061|0.0054|0.572|0.8025|0.7507|9.5|0.754|0.29|0.386|b|0.75|0.85|400;
SL018|1|18|normal|0.9116|0.7969|0.9644|0.749|0.9727|0.0884|0.0|0.572|0.9625|0.8928|20.8|0.754|0.787|0.051|k|0.75|0.85|400;
SL019|1|19|veryhard|0.1585|0.0669|0.3311|0.0517|0.3943|0.8415|0.0|0.572|0.025|0.132|12.2|0.754|0.138|0.646|z|0.2|0.3|400;
SL020|1|20|breather|0.9274|0.8294|0.9711|0.7871|0.9779|0.0726|0.0|0.684|0.9775|0.9116|25.1|0.754|0.0|0.14|b|0.85|1.0|400;
Z21|4|21|lesson|0.9487|0.8756|0.9798|0.8425|0.9846|0.0|0.0513|0.453|0.995|0.9372|35.1|0.754|0.0|0.17|b|0.9|1.0|400;
S08|5|22|normal|0.8972|0.7686|0.9582|0.7164|0.9679|0.093|0.0098|0.474|0.9475|0.8758|18.1|0.754|0.724|0.076|k|0.748|0.848|400;
Z04|4|23|normal|0.774|0.5658|0.9|0.4977|0.9221|0.226|0.0|0.565|0.78|0.7344|9.1|0.754|0.265|0.419|b|0.746|0.846|400;
S40|3|24|hard|0.4202|0.2161|0.6557|0.1733|0.7147|0.5169|0.0629|0.213|0.24|0.3691|6.2|0.754|0.335|0.347|b|0.35|0.5|400;
S13|4|25|normal|0.7047|0.4758|0.8625|0.4084|0.8919|0.2953|0.0|0.569|0.6675|0.6583|7.5|0.754|0.139|0.603|z|0.744|0.844|400;
S22|3|26|normal|0.886|0.7473|0.9533|0.6922|0.9641|0.1052|0.0088|0.495|0.935|0.8626|16.4|0.754|0.688|0.095|k|0.743|0.843|400;
SL027|1|27|normal|0.922|0.818|0.9688|0.7737|0.9761|0.0426|0.0355|0.459|0.9725|0.9051|23.4|0.754|0.857|0.03|K|0.741|0.841|400;
S38|4|28|normal|0.7613|0.5483|0.8934|0.48|0.9169|0.2312|0.0075|0.499|0.76|0.7203|8.7|0.754|0.254|0.44|b|0.74|0.84|400;
S10|5|29|veryhard|0.5255|0.2964|0.7443|0.2426|0.7929|0.4363|0.0383|0.33|0.38|0.472|6.1|0.754|0.896|0.024|K|0.2|0.3|400;
SL030|1|30|breather|0.9391|0.8543|0.9759|0.8169|0.9816|0.0|0.0609|0.461|0.9875|0.9256|29.7|0.754|0.0|0.092|b|0.85|1.0|400;
SL031|1|31|combo|0.9361|0.8478|0.9747|0.809|0.9806|0.0|0.0639|0.46|0.985|0.922|28.4|0.754|0.919|0.014|K|0.736|0.836|400;
SL032|1|32|normal|0.9116|0.7969|0.9644|0.749|0.9727|0.0825|0.0059|0.486|0.9625|0.8928|20.8|0.754|0.828|0.041|K|0.735|0.835|400;
SL033|1|33|normal|0.9521|0.8833|0.9812|0.8519|0.9857|0.0|0.0479|0.451|0.9975|0.9414|37.6|0.754|0.966|0.004|K|0.734|0.834|400;
Z25|4|34|hard|0.4903|0.2679|0.7166|0.2177|0.7688|0.4241|0.0856|0.257|0.33|0.4371|6.0|0.754|0.479|0.221|b|0.35|0.5|400;
SL035|1|35|normal|0.9454|0.8682|0.9785|0.8336|0.9836|0.0182|0.0364|0.45|0.9925|0.9332|33.1|0.754|0.952|0.007|K|0.731|0.831|400;
SL036|1|36|normal|0.7551|0.5398|0.8901|0.4715|0.9142|0.2449|0.0|0.58|0.75|0.7134|8.5|0.754|0.271|0.431|b|0.73|0.83|400;
SL037|1|37|normal|0.9141|0.802|0.9655|0.7549|0.9735|0.0245|0.0613|0.387|0.965|0.8958|21.4|0.754|0.852|0.034|K|0.729|0.829|400;
SL038|1|38|normal|0.9487|0.8756|0.9798|0.8425|0.9846|0.0|0.0513|0.497|0.995|0.9372|35.1|0.754|0.963|0.005|K|0.728|0.828|400;
S29|3|39|veryhard|0.233|0.1036|0.444|0.0808|0.5122|0.7485|0.0185|0.245|0.0675|0.197|8.8|0.754|0.324|0.398|b|0.2|0.3|400;
SL040|1|40|breather|0.9302|0.8353|0.9723|0.7941|0.9788|0.0|0.0698|0.435|0.98|0.915|26.1|0.754|0.0|0.128|b|0.85|1.0|400;
SL041|1|41|combo|0.9557|0.8657|0.9863|0.8207|0.9903|0.0|0.0|0.599|1.0|0.9457|25.6|0.943|0.947|0.013|K|0.724|0.824|400;
SL042|1|42|normal|0.9422|0.8297|0.982|0.7757|0.9871|0.0145|0.0434|0.483|0.99|0.9294|19.7|0.943|0.908|0.026|K|0.723|0.823|400;
SL043|1|43|normal|0.8949|0.718|0.9661|0.6438|0.9757|0.1003|0.0048|0.543|0.945|0.8731|11.0|0.943|0.744|0.103|k|0.721|0.821|400;
S39|4|44|hard|0.6731|0.3809|0.8733|0.3041|0.9066|0.312|0.0149|0.385|0.615|0.6244|4.1|0.943|0.778|0.077|k|0.35|0.5|400;
SL045|1|45|normal|0.9521|0.856|0.9852|0.8084|0.9894|0.0479|0.0|0.516|0.9975|0.9414|23.7|0.943|0.942|0.015|K|0.719|0.819|400;
SL046|1|46|normal|0.9557|0.8657|0.9863|0.8207|0.9903|0.0|0.0|0.525|1.0|0.9457|25.6|0.943|0.952|0.012|K|0.718|0.818|400;
SL047|1|47|normal|0.9521|0.856|0.9852|0.8084|0.9894|0.0479|0.0|0.548|0.9975|0.9414|23.7|0.943|0.944|0.014|K|0.716|0.816|400;
SL048|1|48|normal|0.9302|0.7994|0.9781|0.7389|0.9843|0.0698|0.0|0.569|0.98|0.915|16.3|0.943|0.88|0.038|K|0.715|0.815|400;
S33|3|49|veryhard|0.341|0.1339|0.6339|0.0989|0.7092|0.6395|0.0195|0.314|0.155|0.2947|4.0|0.943|0.579|0.22|k|0.2|0.3|400;
S44|2|50|breather|0.9391|0.8216|0.981|0.7659|0.9864|0.0|0.0609|0.489|0.9875|0.9256|18.7|0.943|0.0|0.144|b|0.85|1.0|400;
SL051|1|51|combo|0.9454|0.838|0.983|0.786|0.9879|0.0|0.0546|0.467|0.9925|0.9332|20.8|0.943|0.931|0.019|K|0.711|0.811|400;
S18|5|52|normal|0.6701|0.3777|0.8718|0.3012|0.9054|0.3299|0.0|0.545|0.61|0.6212|4.1|0.943|0.216|0.578|z|0.71|0.81|400;
SL053|1|53|normal|0.8459|0.6212|0.9484|0.538|0.9628|0.1541|0.0|0.637|0.885|0.8158|7.6|0.943|0.608|0.194|k|0.709|0.809|400;
S27|3|54|hard|0.2615|0.0957|0.5423|0.0699|0.6253|0.7345|0.004|0.384|0.0875|0.2223|4.8|0.943|0.135|0.672|z|0.35|0.5|400;
SL055|1|55|normal|0.8996|0.728|0.9677|0.6552|0.9769|0.1004|0.0|0.511|0.95|0.8785|11.5|0.943|0.792|0.081|k|0.706|0.806|400;
SL056|1|56|normal|0.9043|0.7384|0.9693|0.6672|0.978|0.0957|0.0|0.623|0.955|0.8841|12.0|0.943|0.81|0.072|K|0.705|0.805|400;
SL057|1|57|normal|0.844|0.6178|0.9477|0.5344|0.9623|0.156|0.0|0.628|0.8825|0.8137|7.5|0.943|0.615|0.192|k|0.704|0.804|400;
SL058|1|58|normal|0.9091|0.7494|0.971|0.6798|0.9792|0.0909|0.0|0.627|0.96|0.8898|12.6|0.943|0.831|0.063|K|0.703|0.802|400;
S32|4|59|veryhard|0.7396|0.4591|0.9048|0.376|0.9305|0.187|0.0734|0.311|0.725|0.6963|4.8|0.943|0.978|0.005|K|0.2|0.3|400;
SL060|1|60|breather|0.9521|0.856|0.9852|0.8084|0.9894|0.0|0.0479|0.525|0.9975|0.9414|23.7|0.943|0.0|0.091|b|0.85|1.0|400;
SL061|1|61|combo|0.8996|0.728|0.9677|0.6552|0.9769|0.0|0.1004|0.373|0.95|0.8785|11.5|0.943|0.806|0.076|K|0.699|0.799|400;
S28|4|62|normal|0.5064|0.2346|0.7744|0.1788|0.8286|0.4707|0.0229|0.323|0.3525|0.453|3.5|0.943|0.077|0.806|Z|0.698|0.797|400;
SL063|1|63|normal|0.7137|0.4269|0.893|0.346|0.9216|0.2818|0.0045|0.458|0.6825|0.6681|4.5|0.943|0.317|0.464|b|0.696|0.796|400;
S35|3|64|hard|0.8515|0.6315|0.9505|0.5489|0.9643|0.0|0.1485|0.312|0.8925|0.8224|7.9|0.943|0.968|0.006|K|0.35|0.5|400;
SL065|1|65|normal|0.7821|0.5174|0.9231|0.4323|0.9442|0.2153|0.0026|0.556|0.7925|0.7434|5.6|0.943|0.47|0.313|b|0.694|0.794|400;
S31|3|66|normal|0.9193|0.773|0.9744|0.7074|0.9817|0.0202|0.0605|0.415|0.97|0.9019|14.2|0.943|0.878|0.043|K|0.693|0.792|400;
SL067|1|67|normal|0.6896|0.399|0.8815|0.3204|0.9128|0.2973|0.013|0.468|0.6425|0.6421|4.3|0.943|0.286|0.503|z|0.691|0.791|400;
S34|3|68|normal|0.8259|0.5863|0.9407|0.5016|0.9572|0.1741|0.0|0.564|0.8575|0.7929|6.8|0.943|0.597|0.211|k|0.69|0.79|400;
Z23|3|69|veryhard|0.5876|0.2986|0.8266|0.2321|0.8704|0.1512|0.2612|0.199|0.475|0.535|3.6|0.943|0.899|0.032|K|0.2|0.3|400;
SL070|1|70|breather|0.9361|0.8139|0.98|0.7565|0.9857|0.0|0.0639|0.49|0.985|0.922|17.8|0.943|0.0|0.157|b|0.85|1.0|400;
SL071|1|71|combo|0.9487|0.8468|0.9841|0.7969|0.9887|0.0|0.0513|0.544|0.995|0.9372|22.1|0.943|0.957|0.012|K|0.686|0.786|400;
S21|4|72|normal|0.9019|0.7331|0.9685|0.6611|0.9774|0.062|0.0361|0.397|0.9525|0.8813|11.7|0.943|0.836|0.063|K|0.685|0.785|400;
SL073|1|73|normal|0.9274|0.7925|0.9771|0.7306|0.9837|0.0|0.0726|0.405|0.9775|0.9116|15.7|0.943|0.909|0.03|K|0.684|0.784|400;
SL074|1|74|hard|0.8137|0.5661|0.936|0.4809|0.9537|0.163|0.0233|0.412|0.84|0.779|6.4|0.943|0.941|0.013|K|0.35|0.5|400;
SL075|1|75|normal|0.9274|0.7925|0.9771|0.7306|0.9837|0.0726|0.0|0.599|0.9775|0.9116|15.7|0.943|0.912|0.029|K|0.681|0.781|400;
SL076|1|76|normal|0.8052|0.5525|0.9326|0.4672|0.9512|0.1948|0.0|0.533|0.8275|0.7694|6.2|0.943|0.565|0.24|k|0.68|0.78|400;
SL077|1|77|normal|0.9302|0.7994|0.9781|0.7389|0.9843|0.061|0.0087|0.534|0.98|0.915|16.3|0.943|0.921|0.025|K|0.679|0.779|400;
SL078|1|78|normal|0.7645|0.4924|0.9157|0.4079|0.9386|0.233|0.0025|0.588|0.765|0.7238|5.3|0.943|0.47|0.321|b|0.677|0.777|400;
SL079|1|79|veryhard|0.1304|0.0429|0.3341|0.0308|0.4141|0.8674|0.0022|0.197|0.0125|0.108|8.9|0.943|0.133|0.706|z|0.2|0.3|400;
S14|3|80|breather|0.9019|0.7331|0.9685|0.6611|0.9774|0.0|0.0981|0.396|0.9525|0.8813|11.7|0.943|0.0|0.304|b|0.85|1.0|400;
SL081|1|81|combo|0.9247|0.7858|0.9762|0.7226|0.983|0.0|0.0753|0.382|0.975|0.9083|15.2|0.943|0.912|0.029|K|0.674|0.774|400;
SL082|1|82|normal|0.844|0.6178|0.9477|0.5344|0.9623|0.1461|0.01|0.491|0.8825|0.8137|7.5|0.943|0.69|0.151|k|0.672|0.772|400;
SL083|1|83|normal|0.9043|0.7384|0.9693|0.6672|0.978|0.0638|0.0319|0.436|0.955|0.8841|12.0|0.943|0.863|0.052|K|0.671|0.771|400;
SL084|1|84|hard|0.7772|0.5104|0.9211|0.4254|0.9427|0.1787|0.044|0.352|0.785|0.738|5.5|0.943|0.908|0.024|K|0.35|0.5|400;
SL085|1|85|normal|0.844|0.6178|0.9477|0.5344|0.9623|0.156|0.0|0.601|0.8825|0.8137|7.5|0.943|0.697|0.148|k|0.669|0.769|400;
S37|3|86|normal|0.7582|0.4838|0.913|0.3995|0.9366|0.2369|0.0049|0.512|0.755|0.7169|5.1|0.943|0.479|0.317|b|0.667|0.767|400;
SL087|1|87|normal|0.8839|0.6946|0.9622|0.6176|0.9729|0.0516|0.0645|0.359|0.9325|0.86|10.0|0.943|0.815|0.078|K|0.666|0.766|400;
SL088|1|88|normal|0.9422|0.8297|0.982|0.7757|0.9871|0.0434|0.0145|0.486|0.99|0.9294|19.7|0.943|0.956|0.013|K|0.665|0.765|400;
SL089|1|89|veryhard|0.3637|0.1459|0.6566|0.1081|0.7292|0.6189|0.0174|0.253|0.1775|0.3157|3.9|0.943|0.62|0.19|k|0.2|0.3|400;
SL090|1|90|breather|0.9454|0.838|0.983|0.786|0.9879|0.0|0.0546|0.527|0.9925|0.9332|20.8|0.943|0.0|0.118|b|0.85|1.0|400;
SL091|1|91|combo|0.9274|0.7925|0.9771|0.7306|0.9837|0.0726|0.0|0.607|0.9775|0.9116|15.7|0.943|0.93|0.023|K|0.661|0.761|400;
SL092|1|92|normal|0.9193|0.773|0.9744|0.7074|0.9817|0.0807|0.0|0.549|0.97|0.9019|14.2|0.943|0.913|0.03|K|0.66|0.76|400;
SL093|1|93|normal|0.9141|0.7609|0.9727|0.6932|0.9805|0.0859|0.0|0.532|0.965|0.8958|13.3|0.943|0.902|0.035|K|0.659|0.759|400;
SL094|1|94|hard|0.6187|0.3265|0.8445|0.2561|0.8843|0.3793|0.002|0.441|0.525|0.5671|3.8|0.943|0.696|0.121|k|0.35|0.5|400;
SL095|1|95|normal|0.8692|0.6651|0.957|0.5851|0.9691|0.0962|0.0346|0.385|0.915|0.8429|8.9|0.943|0.791|0.093|k|0.656|0.756|400;
SL096|1|96|normal|0.9391|0.8216|0.981|0.7659|0.9864|0.0609|0.0|0.492|0.9875|0.9256|18.7|0.943|0.956|0.013|K|0.655|0.755|400;
SL097|1|97|normal|0.9247|0.7858|0.9762|0.7226|0.983|0.0527|0.0226|0.46|0.975|0.9083|15.2|0.943|0.93|0.024|K|0.654|0.754|400;
SL098|1|98|normal|0.9454|0.838|0.983|0.786|0.9879|0.0182|0.0364|0.511|0.9925|0.9332|20.8|0.943|0.968|0.009|K|0.652|0.752|400;
SL099|1|99|veryhard|0.1364|0.0451|0.3457|0.0324|0.4267|0.8636|0.0|0.517|0.015|0.1131|8.6|0.943|0.145|0.687|z|0.2|0.3|400;
SL100|1|100|breather|0.9557|0.8657|0.9863|0.8207|0.9903|0.0|0.0|0.619|1.0|0.9457|25.6|0.943|0.0|0.078|b|0.85|1.0|400', ';')) as x
)
insert into public.level_predictions (run_id, level_id, level_version, slot, n_sims, p_win1, p_win1_lo, p_win1_hi,
                                      p_fail_bomb, p_fail_time, mean_left_frac, detail)
select 'v3.1-2026-11-28', a[1], a[2]::int, a[3]::int, a[22]::int, a[5]::numeric, a[6]::numeric, a[7]::numeric,
       a[10]::numeric, a[11]::numeric, a[12]::numeric,
       jsonb_build_object('rol', a[4], 'lo90', a[8]::numeric, 'hi90', a[9]::numeric, 'sim_ham', a[13]::numeric,
                          'kalibre', a[14]::numeric, 'onsel_m', a[15]::numeric, 'tau', a[16]::numeric,
                          'p_bant_ustu', a[17]::numeric, 'p_bant_alti', a[18]::numeric,
                          'durum', case a[19] when 'K' then 'kesin kolay' when 'k' then 'olasi kolay' when 'b' then 'bantta ya da belirsiz'
                                              when 'z' then 'olasi zor' else 'kesin zor' end,
                          'hedef_alt', a[20]::numeric, 'hedef_ust', a[21]::numeric)
from v
where exists (select 1 from public.model_runs r where r.run_id = 'v3.1-2026-11-28' and r.frozen_at is null)
on conflict (run_id, level_id, level_version) do nothing;

update public.model_runs set frozen_at = now() where run_id = 'v3.1-2026-11-28' and frozen_at is null;

-- PM_82 hedefleri (rsmodel/hedef.py ile ayni). main_fail: zor / cok zor bombadan, nefes kaybettirmez, digerleri serbest.
insert into public.level_targets (set_name, slot, level_id, level_version, target_win1_lo, target_win1_hi, main_fail, role, note)
select 'sl100', p.slot, p.level_id, p.level_version, (p.detail->>'hedef_alt')::numeric, (p.detail->>'hedef_ust')::numeric,
       case when p.detail->>'rol' in ('hard', 'veryhard') then 'bomba' when p.detail->>'rol' = 'breather' then 'yok' end,
       p.detail->>'rol', 'PM_82 zorluk egrisi (ortalama oyuncu, ilk deneme)'
from public.level_predictions p
where p.run_id = 'v3.1-2026-11-28'
on conflict (set_name, slot) do nothing;

-- Zorluk olcer: kilitli tahmin (onsel) + soft launch oyunculari (veri) -> bolumun birlesik zorlugu.
-- Beta birlesimi: birlesik = (kazanan + m * tahmin) / (deneme + m); m = tahminin kac deneme degerinde oldugu (onsel_m).
-- Az oyunculu bolumde tahmin agir basar, oyuncu geldikce veri. Karar: %80 belirsizlik bandi tamamen hedefin disindaysa "ayarla".
create or replace view public.v_sl_zorluk_olcer with (security_invoker = true) as
with kosu as (
  select run_id from public.model_runs where set_name = 'sl100' and frozen_at is not null order by frozen_at desc limit 1),
tahmin as (
  select p.level_id, p.level_version, p.slot, p.p_win1, p.p_win1_lo, p.p_win1_hi,
         coalesce((p.detail->>'onsel_m')::numeric, 6) as m, p.detail->>'durum' as tahmin_durumu
  from public.level_predictions p join kosu using (run_id)),
gozlem as (
  select level_id, level_version,
         count(*) filter (where not used_booster) as n,
         count(*) filter (where not used_booster and result = 'win') as k,
         count(*) filter (where result = 'won_after_continue') as devamla,
         count(*) filter (where used_booster) as boosterli,
         count(*) as tum_ilk_deneme
  from public.v_sl_attempts where attempt = 1 and result <> 'quit'
  group by 1, 2),
b as (
  select t.*, h.role, h.target_win1_lo as hedef_alt, h.target_win1_hi as hedef_ust,
         coalesce(g.n, 0) as n, coalesce(g.k, 0) as k, coalesce(g.devamla, 0) as devamla,
         coalesce(g.boosterli, 0) as boosterli, coalesce(g.tum_ilk_deneme, 0) as tum_ilk_deneme,
         (coalesce(g.k, 0) + t.m * t.p_win1) / (coalesce(g.n, 0) + t.m) as bir
  from tahmin t
  left join gozlem g using (level_id, level_version)
  left join public.level_targets h on h.set_name = 'sl100' and h.slot = t.slot)
select slot, level_id, level_version, role, hedef_alt, hedef_ust,
       round(p_win1, 3) as tahmin, round(p_win1_lo, 3) as tahmin_alt, round(p_win1_hi, 3) as tahmin_ust, tahmin_durumu,
       n as ilk_deneme, k as kazanan, round(k::numeric / nullif(n, 0), 3) as gozlenen,
       devamla as devamla_kazanan, round(boosterli::numeric / nullif(tum_ilk_deneme, 0), 3) as booster_payi,
       round(bir, 3) as birlesik,
       round(bir - 1.2816 * sqrt(bir * (1 - bir) / (n + m + 1)), 3) as birlesik_alt,
       round(bir + 1.2816 * sqrt(bir * (1 - bir) / (n + m + 1)), 3) as birlesik_ust,
       round(n / (n + m), 2) as veri_payi,
       case when n = 0 then 'veri yok (tahmin: ' || coalesce(tahmin_durumu, '-') || ')'
            when bir - 1.2816 * sqrt(bir * (1 - bir) / (n + m + 1)) > hedef_ust then 'KOLAY: ayarla'
            when bir + 1.2816 * sqrt(bir * (1 - bir) / (n + m + 1)) < hedef_alt then 'ZOR: ayarla'
            when bir between hedef_alt and hedef_ust and n >= 30 then 'hedefte'
            else 'belirsiz: veri bekle' end as karar
from b;

revoke all on public.v_sl_zorluk_olcer from anon, authenticated;
