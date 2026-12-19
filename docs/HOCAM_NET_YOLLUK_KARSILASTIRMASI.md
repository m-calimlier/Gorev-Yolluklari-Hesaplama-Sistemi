# Hocam.net yolluk karşılaştırması

Dört sentetik örnekte [Hocam.net hesaplayıcısının](https://hocam.net/hesaplama/yolluk) sayfadan alınan JavaScript kodu çalıştırıldı ve ürettiği sonuç satırları kaydedildi. Yerelde projenin C# hesap motorları çalıştırıldı. Sürekli görev ekranı toplamları, ekranda kullanılan bir günlük seyahat gündeliği ve eşit kişi başı bilet varsayımıyla motor çıktılarından yeniden oluşturuldu.

Tüm örneklerde web dönem seçimi 2026/1, yerel personel statüsü genel memur, derece 1 ve ek gösterge 0. Web formunda derece, ek gösterge ve saat alanları bulunmadığından bu girdiler yerel senaryoyu tamamlamak için seçildi. Avans, diğer gider ve elle girilen eşya taşıma bedeli sıfır.

| Örnek ve ortak girdiler | Hocam.net brüt / net | Yerel kalemler ve kesinti öncesi toplam | Brüt farkı (yerel − web) |
| --- | ---: | --- | ---: |
| G1 · 15 Haziran, 940 TL toplam bilet. Yerelde 06.30–14.30, mahalliyet dışı | 1.620,00 / 1.607,70 TL | 286,67 TL gündelik + 940 TL bilet = **1.226,67 TL** | −393,33 TL |
| G2 · 15–17 Haziran, 500 TL toplam bilet, 1.500 TL fatura. Yerelde 3 tam görev günü, 1 gece, ayrıca yol gündeliği yok | 4.040,00 / 4.009,34 TL | 2.580 TL gündelik + 1.376 TL konaklama + 500 TL bilet = **4.456,00 TL** | +416,00 TL |
| S1 · 15 Haziran, 104 km, aile ferdi yok, 1.020 TL toplam bilet | 1.700,00 / 1.687,10 TL | 21.672 TL yer değiştirme + 860 TL seyahat gündeliği + 1.020 TL bilet = **23.552,00 TL** | +21.852,00 TL |
| S2 · 15 Haziran, 65 km, 1 aile ferdi, 500 TL toplam bilet. Yerelde iki kişi için kişi başı 250 TL | 1.520,00 / 1.508,46 TL | 28.595 TL yer değiştirme + 1.720 TL seyahat gündeliği + 500 TL bilet = **30.815,00 TL** | +29.295,00 TL |

- G1’de web aracı 680 TL tam gündelik hesapladı. Yerel aynı gün motoru 860 TL’nin üçte birini hesapladı.
- G2’de web aracı 2.040 TL gündelik ve 1.500 TL konaklama verdi. Yerel kısa hesapta gündelik 540 TL yüksek, konaklama 124 TL düşük çıktı.
- S1 ve S2’de web aracı otomatik yer değiştirme satırı üretmedi. Yerel yer değiştirme tutarları sırasıyla 17.200 + 4.472 TL ve 17.200 + 8.600 + 2.795 TL. S2’de web aracı 340 TL aile masrafı gösterdi.
- Web çıktılarındaki damga vergisi sırasıyla 12,30 TL, 30,66 TL, 12,90 TL ve 11,54 TL. Tablodaki yerel tutarlar kesinti öncesi ön hesaplardır.

Denemeler hesaplama davranışını karşılaştırır. Kurumun kanıt ve bordro mutabakatı ayrı bir aşamadır.
