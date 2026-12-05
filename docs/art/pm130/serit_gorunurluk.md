# Şerit görünürlüğü (PM_130 §1)

Şerit, tahtadaki resmin üstüne beyaz α saydamlıkla çizilir; ortalama parlaklığı L olan bir hücrede şeridin getirdiği parlaklık farkı α·(1−L). Her hücre bir parçanın yolunda olduğundan en kötü hücre tahtanın en açık hücresidir. Ölçüt: en kötü hücrede ≥ %12.

| Bölüm | Ders | Resim | Tahta | En açık hücre L | %35: en kötü | %35: ortalama | %45: en kötü | %45: ortalama | Siyah %15 kenarın farkı (en açık hücrede) | %35 ile |
|---|---|---|---|---|---|---|---|---|---|---|
| 2 |  | painting-02 | 4×4 | 0.66 | %11.8 | %19.6 | %15.2 | %25.2 | %12.2 | TUTMUYOR |
| 3 | kilit | painting-03 | 4×4 | 0.73 | %9.4 | %17.8 | %12.1 | %22.9 | %12.8 | TUTMUYOR |
| 6 | makas | painting-06 | 5×5 | 0.66 | %11.9 | %19.2 | %15.3 | %24.7 | %12.2 | TUTMUYOR |
| 7 | zincir | painting-07 | 4×5 | 0.64 | %12.5 | %18.3 | %16.1 | %23.5 | %12.0 | tutuyor |
| 8 |  | painting-08 | 6×6 | 0.80 | %7.2 | %16.6 | %9.2 | %21.4 | %13.3 | TUTMUYOR |
| 11 | bomba | painting-11 | 5×5 | 0.64 | %12.8 | %19.5 | %16.4 | %25.1 | %12.0 | tutuyor |
| 13 | çekiç | painting-13 | 4×4 | 0.61 | %13.7 | %17.6 | %17.6 | %22.6 | %11.8 | tutuyor |
| 15 |  | painting-15 | 5×5 | 0.79 | %7.4 | %16.3 | %9.5 | %21.0 | %13.3 | TUTMUYOR |
| 18 | saat | painting-18 | 3×4 | 0.78 | %7.9 | %13.6 | %10.1 | %17.5 | %13.1 | TUTMUYOR |
| 21 | duvar | painting-21 | 4×5 | 0.72 | %9.9 | %14.3 | %12.7 | %18.4 | %12.7 | TUTMUYOR |
| 25 | değnek | painting-25 | 4×4 | 0.63 | %12.8 | %17.3 | %16.5 | %22.2 | %12.0 | tutuyor |

**Sonuç:** 7/11 bölümde (2, 3, 6, 8, 15, 18, 21) en kötü hücre %35 ile %12'nin altında. PM'in kuralıyla şerit %45 opaklık + 1 pt siyah %15 kenarla çizilir (`PathStrip127.Strong`, her bölümde). %45'te de %12'yi tutmayan çok açık hücrelerde şeridi kenar çizgisi ayırır.
