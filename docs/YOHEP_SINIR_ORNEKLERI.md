# YOHEP sınır örnekleri

Canlı YOHEP formuna sentetik girdiler gönderildi. Yerel C# motorları aynı tarife girdileriyle çalıştırıldı. 2026, derece 1, 3600 altı ek gösterge ve 860 TL baz gündelik kullanıldı. Sürekli görev toplamlarında bir günlük seyahat gündeliği, eşit kişi başı bilet ve sıfır avans kullanıldı.

## Geçici görev

Saatli yerel motorda çıkış 08.00 ve görev mahalliyet dışı. YOHEP formunda saat girilmediği için tabloda elle seçilen oranların gündelik çıktısı gösterilir. 0 oranlı web denemesi formun sonuç üretmesi için 100 TL taşıt gideriyle gönderildi. Aşağıda sadece gündelik karşılaştırılır.

| Dönüş | Yerel saatli motor | YOHEP oran denemesi |
| --- | --- | --- |
| 12.59 | 0,00 TL | 0 → 0,00 TL |
| 13.00 | İnceleme gerekli | 0 → 0,00 TL veya ⅓ → 286,67 TL |
| 13.01 | 286,67 TL | ⅓ → 286,67 TL |
| 18.59 | 286,67 TL | ⅓ → 286,67 TL |
| 19.00 | İnceleme gerekli | ⅓ → 286,67 TL veya ⅔ → 573,33 TL |
| 19.01 | 573,33 TL | ⅔ → 573,33 TL |

Yeni geçici görev formu, YOHEP gibi gidiş ve dönüş gündelik oranlarını alır. Saatli motor çıktıları, eski hesap davranışını açıklamak için ayrıca çalıştırıldı.

| Örnek | YOHEP brüt | Yerel brüt | Fark |
| --- | ---: | ---: | ---: |
| 90 gün | 77.400,00 | 77.400,00 | 0,00 |
| 91 gün | 77.973,33 | 77.973,33 | 0,00 |
| 180 gün | 128.999,70 | 129.000,00 | +0,30 |
| 181 gün | 128.999,70 | Girdi reddedildi | — |
| 11 gün / 11 gece, gecelik 2.000 TL | 23.650,00 | 23.650,00 | 0,00 |
| 91 gün / 91 gece, gecelik 2.000 TL | 126.477,33 | 126.362,66 | −114,67 |

180 gün farkı, YOHEP’in son 90 gün için günlük 573,33 TL’yi kullanmasıyla aritmetik olarak açıklanıyor. Yerel motor bu dilimi tam hassasiyetle hesaplayıp sonunda yuvarlıyor. 91 gecede gündelikler eşleşti. Konaklama YOHEP’te 48.504,00 TL, yerelde 48.389,33 TL. Son gecenin farkı tam gündeliğin %40’ı ile ⅔ gündeliğin %40’ı arasındaki 114,67 TL’ye karşılık geliyor.

## Sürekli görev

| Örnek | YOHEP brüt | Yerel brüt | Fark |
| --- | ---: | ---: | ---: |
| Yarım unsur, 104 km, 0 aile ferdi, bilet 1.020 TL | 21.316,00 | 21.316,00 | 0,00 |
| 65 km, 4 aile ferdi, kişi başı bilet 250 TL | 59.945,00 | 59.945,00 | 0,00 |
| 65 km, 5 aile ferdi, kişi başı bilet 250 TL | 59.945,00 (4 / 4+) | 61.055,00 | +1.110,00 |

Yarım unsurda iki hesap da mesafe bileşenini 4.472 TL’den 2.236 TL’ye indirdi. Beş aile ferdi için yerel sabit aile unsuru 34.400 TL’de kaldı. Yerel toplam beşinci fert için 860 TL seyahat gündeliği ve 250 TL bilet içeriyor. YOHEP’in 4 / 4+ girdisi bu iki kalemde de dört ferdi esas aldı.

Farklar gözlenen hesap davranışlarıdır. Resmî uygulamaya ilişkin karar ve bordro mutabakatı bu denemelerin kapsamı dışındadır.
