# OZKANSOFT YOHEP karşılaştırması

[YOHEP v0.2a](https://www.ozkansoft.com/yohep.php) canlı formuna dört sentetik örnek gönderildi. Yerel tarafta geçici ve sürekli görev çekirdekleri ile 2026 ödeme özeti çalıştırıldı. Bütçe dönemi 2026, kadro derecesi 1, YOHEP ek gösterge seçimi 3600 altı ve yerel ek gösterge 0. İki hesaplayıcı da 860 TL gündelik seçti. Avans ve diğer masraflar sıfır.

| Senaryo | Ortak girdiler ve eşleşen kalemler | Brüt | Damga vergisi | Net |
| --- | --- | ---: | ---: | ---: |
| G1 · Geçici, aynı gün | 470 + 470 TL bilet, 286,67 TL yol gündeliği | 1.226,67 TL | 9,31 TL | 1.217,36 TL |
| G2 · Geçici, üç gün | 250 + 250 TL bilet, üç görev günü için 2.580 TL gündelik, bir gece 1.500 TL faturadan 1.376 TL konaklama | 4.456,00 TL | 33,82 TL | 4.422,18 TL |
| S1 · Sürekli, 104 km | Aile ferdi yok, 1.020 TL bilet, 860 TL seyahat gündeliği, 17.200 TL kişi sabit unsuru ve 4.472 TL mesafe unsuru | 23.552,00 TL | 178,76 TL | 23.373,24 TL |
| S2 · Sürekli, 65 km | Personel ve bir aile ferdi, kişi başı 250 TL bilet, 1.720 TL seyahat gündeliği, 17.200 TL kişi sabit unsuru, 8.600 TL aile sabit unsuru ve 2.795 TL mesafe unsuru | 30.815,00 TL | 233,89 TL | 30.581,11 TL |

Tablodaki tutarlar iki uygulamada da aynı çıktı. Brüt, damga vergisi ve net farkı her satırda 0,00 TL.

- G1 için yerel aynı gün motoruna 06.30–14.30 saatleri verildi. Üretilen üçte bir oranı, saat alanı bulunmayan YOHEP formuna bir gidiş yol günü olarak girildi. Dönüş yol gündeliği ve tam görev günü sıfır. Yerel kısa hesap aynı oranla doğrulandı.
- G2’de gidiş ve dönüş yol gündelikleri sıfır. Üç tam görev günü ve tek konaklama gecesi kullanıldı.
- S1 ve S2’de YOHEP’te tam değişken unsur seçildi. Yerel çekirdeğin yer değiştirme tutarına, uygulamanın sonuç ekranındaki gibi bir günlük kişi başı seyahat gündeliği ve kişi başı bilet eklendi. Ödeme özeti yerel uygulama koduyla hesaplandı.

Bu dört örnek seçilen girdilerde kuruş düzeyinde aritmetik eşleşmeyi gösterir. Özel durumlar ve resmî bordro mutabakatı kapsam dışındadır.
