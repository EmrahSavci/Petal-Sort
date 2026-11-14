# Petal Sort: 100 Level Kampanyası

Her saksı için aynı renkten tam dört çiçek vardır. Gri çiçeklerin gerçek renkleri de toplama dahildir.
Her dal en fazla dört çiçek taşır. Gri çiçeklerin üzerinde en az bir görünür çiçek vardır.

- 1–4: 7 dal, yoğun gri çiçekler; bazı levellarda boş dal yok.
- 5–10: 8 dal; 5, 7 ve 10. levellarda bir veya iki brush.
- 11–15: 9 dal; 12 ve 14. levellarda brush, azalan boş dal kullanımı.
- 16–25: 10 dal, yoğun gri renkler ve hiç tam boş dal yok; 16, 18 ve 20 dahil seçili levellarda brush.
- İlk 25 levelin her birinde hem iki hem üç çiçekli dallar vardır; 3–25 arasında en az bir tam dal üç gri ve bir açık çiçek taşır.
- 26–40: 9–10 dal; bir veya iki brush, önce ulaşılabilen saksılardan açılır.
- 41–50: 13 dal; daha çok gri ve iki brush.
- 51–60: 13–14 dal; tam boş dal yok, 2–3 çiçekli dallar çalışma alanıdır.
- 61–80: 18–19 dal; üç brush ve yoğun gizli renkler.
- 81–100: 20 dal, 16 saksı, 64 çiçek; son on levelde dört brush.
- 45 ve sonrasında en az bir dört çiçekli dalda üç gri çiçek bulunur.

## Çözüm doğrulaması

CampaignSolutions.json her levelin başlangıcını ve boostersız çözümünü içerir. from/to sıfır tabanlı dal indeksleridir; count taşınan çiçek sayısıdır.
Çözüm, kapasiteye kadar otomatik grup taşıma, açık uçtaki grinin açılması, iki aktif saksı, dalın toplandıktan sonra kaldırılması ve brush koşullarını denetler.
Brush gereksinimleri renk başına tamamlanan dörtlü/saksı sayısıdır; aynı rengin listede tekrarı hedef sayıyı artırır.
Tablodaki hamle sayısı doğrulanmış yolun uzunluğudur; en kısa çözüm iddiası değildir. Elle asset düzenlenirse kayıtlı çözüm yeniden doğrulanmalıdır.

GameScene içindeki PetalLevelLoader listesi Level_1–Level_100 sırasındadır; test level zorlaması kapalıdır. Tutorial ayrı PetalTutorial.asset olarak kalır.
Eski kullanıcı örneği Reference/OriginalLevel_1.asset içinde korunmuştur.

## Level tablosu

| Level | Dal | Saksı | Renk | Gri | Brush | Boş dal | Çözüm hamlesi |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 7 | 5 | 3 | 10 | 0 | 1 | 14 |
| 2 | 7 | 5 | 3 | 10 | 0 | 0 | 14 |
| 3 | 7 | 5 | 3 | 11 | 0 | 0 | 15 |
| 4 | 7 | 5 | 3 | 12 | 0 | 1 | 17 |
| 5 | 8 | 6 | 3 | 13 | 1 | 0 | 16 |
| 6 | 8 | 6 | 5 | 14 | 0 | 1 | 18 |
| 7 | 8 | 6 | 4 | 13 | 1 | 0 | 17 |
| 8 | 8 | 6 | 4 | 13 | 0 | 0 | 19 |
| 9 | 8 | 6 | 5 | 15 | 0 | 1 | 19 |
| 10 | 8 | 6 | 5 | 13 | 2 | 0 | 19 |
| 11 | 9 | 7 | 4 | 17 | 0 | 0 | 23 |
| 12 | 9 | 7 | 4 | 17 | 1 | 1 | 21 |
| 13 | 9 | 7 | 4 | 16 | 0 | 0 | 23 |
| 14 | 9 | 7 | 4 | 16 | 2 | 0 | 19 |
| 15 | 9 | 7 | 4 | 17 | 0 | 1 | 23 |
| 16 | 10 | 8 | 5 | 20 | 1 | 0 | 24 |
| 17 | 10 | 8 | 6 | 20 | 1 | 0 | 26 |
| 18 | 10 | 8 | 5 | 20 | 2 | 0 | 25 |
| 19 | 10 | 8 | 5 | 20 | 1 | 0 | 27 |
| 20 | 10 | 8 | 4 | 20 | 2 | 0 | 27 |
| 21 | 10 | 8 | 5 | 20 | 1 | 0 | 27 |
| 22 | 10 | 8 | 5 | 21 | 2 | 0 | 28 |
| 23 | 10 | 8 | 4 | 21 | 1 | 0 | 28 |
| 24 | 10 | 8 | 6 | 20 | 2 | 0 | 25 |
| 25 | 10 | 8 | 5 | 20 | 1 | 0 | 28 |
| 26 | 9 | 7 | 5 | 9 | 1 | 1 | 20 |
| 27 | 9 | 7 | 4 | 9 | 1 | 1 | 15 |
| 28 | 9 | 7 | 5 | 9 | 1 | 1 | 15 |
| 29 | 9 | 7 | 4 | 9 | 1 | 1 | 17 |
| 30 | 9 | 7 | 5 | 9 | 1 | 1 | 18 |
| 31 | 9 | 7 | 4 | 9 | 1 | 1 | 17 |
| 32 | 9 | 7 | 5 | 9 | 1 | 1 | 17 |
| 33 | 9 | 7 | 5 | 9 | 1 | 1 | 16 |
| 34 | 10 | 8 | 4 | 10 | 2 | 1 | 21 |
| 35 | 10 | 8 | 4 | 10 | 2 | 1 | 21 |
| 36 | 10 | 8 | 5 | 10 | 2 | 1 | 21 |
| 37 | 10 | 8 | 5 | 10 | 2 | 1 | 19 |
| 38 | 10 | 8 | 5 | 10 | 2 | 1 | 21 |
| 39 | 10 | 8 | 5 | 10 | 2 | 1 | 22 |
| 40 | 10 | 8 | 4 | 10 | 2 | 1 | 20 |
| 41 | 13 | 10 | 5 | 17 | 2 | 1 | 29 |
| 42 | 13 | 10 | 6 | 17 | 2 | 1 | 28 |
| 43 | 13 | 10 | 4 | 17 | 2 | 1 | 26 |
| 44 | 13 | 10 | 6 | 17 | 2 | 1 | 27 |
| 45 | 13 | 10 | 6 | 19 | 2 | 1 | 33 |
| 46 | 13 | 10 | 6 | 18 | 2 | 1 | 27 |
| 47 | 13 | 10 | 5 | 17 | 2 | 1 | 27 |
| 48 | 13 | 10 | 5 | 18 | 2 | 1 | 28 |
| 49 | 13 | 10 | 5 | 18 | 2 | 1 | 31 |
| 50 | 13 | 10 | 4 | 19 | 2 | 1 | 29 |
| 51 | 13 | 10 | 6 | 18 | 2 | 0 | 28 |
| 52 | 13 | 10 | 6 | 18 | 2 | 0 | 29 |
| 53 | 13 | 10 | 5 | 18 | 2 | 0 | 26 |
| 54 | 13 | 10 | 6 | 17 | 2 | 0 | 27 |
| 55 | 13 | 10 | 5 | 18 | 2 | 0 | 26 |
| 56 | 14 | 11 | 7 | 18 | 2 | 0 | 29 |
| 57 | 14 | 11 | 6 | 19 | 2 | 0 | 29 |
| 58 | 14 | 11 | 7 | 19 | 2 | 0 | 30 |
| 59 | 14 | 11 | 6 | 19 | 2 | 0 | 33 |
| 60 | 14 | 11 | 5 | 18 | 2 | 0 | 29 |
| 61 | 18 | 14 | 6 | 30 | 3 | 0 | 44 |
| 62 | 18 | 14 | 7 | 30 | 3 | 0 | 42 |
| 63 | 18 | 14 | 6 | 30 | 3 | 0 | 44 |
| 64 | 18 | 14 | 6 | 32 | 3 | 0 | 41 |
| 65 | 18 | 14 | 6 | 30 | 3 | 0 | 43 |
| 66 | 18 | 14 | 7 | 31 | 3 | 0 | 40 |
| 67 | 18 | 14 | 7 | 31 | 3 | 0 | 45 |
| 68 | 18 | 14 | 5 | 31 | 3 | 0 | 43 |
| 69 | 18 | 14 | 6 | 31 | 3 | 0 | 39 |
| 70 | 18 | 14 | 6 | 30 | 3 | 0 | 43 |
| 71 | 18 | 14 | 8 | 31 | 3 | 0 | 46 |
| 72 | 18 | 14 | 7 | 31 | 3 | 0 | 44 |
| 73 | 18 | 14 | 8 | 31 | 3 | 0 | 42 |
| 74 | 18 | 14 | 6 | 30 | 3 | 0 | 43 |
| 75 | 18 | 14 | 7 | 30 | 3 | 0 | 43 |
| 76 | 19 | 15 | 7 | 33 | 3 | 0 | 50 |
| 77 | 19 | 15 | 7 | 34 | 3 | 0 | 46 |
| 78 | 19 | 15 | 5 | 33 | 3 | 0 | 45 |
| 79 | 19 | 15 | 6 | 33 | 3 | 0 | 49 |
| 80 | 19 | 15 | 7 | 34 | 3 | 0 | 48 |
| 81 | 20 | 16 | 8 | 40 | 3 | 0 | 54 |
| 82 | 20 | 16 | 7 | 40 | 3 | 0 | 49 |
| 83 | 20 | 16 | 6 | 40 | 3 | 0 | 51 |
| 84 | 20 | 16 | 8 | 40 | 3 | 0 | 52 |
| 85 | 20 | 16 | 7 | 40 | 3 | 0 | 52 |
| 86 | 20 | 16 | 8 | 40 | 3 | 0 | 53 |
| 87 | 20 | 16 | 8 | 40 | 3 | 0 | 57 |
| 88 | 20 | 16 | 7 | 40 | 3 | 0 | 54 |
| 89 | 20 | 16 | 8 | 40 | 3 | 0 | 52 |
| 90 | 20 | 16 | 7 | 41 | 3 | 0 | 50 |
| 91 | 20 | 16 | 7 | 40 | 4 | 0 | 50 |
| 92 | 20 | 16 | 6 | 40 | 4 | 0 | 49 |
| 93 | 20 | 16 | 8 | 40 | 4 | 0 | 49 |
| 94 | 20 | 16 | 8 | 40 | 4 | 0 | 53 |
| 95 | 20 | 16 | 8 | 40 | 4 | 0 | 51 |
| 96 | 20 | 16 | 8 | 41 | 4 | 0 | 51 |
| 97 | 20 | 16 | 7 | 41 | 4 | 0 | 54 |
| 98 | 20 | 16 | 9 | 40 | 4 | 0 | 52 |
| 99 | 20 | 16 | 7 | 40 | 4 | 0 | 51 |
| 100 | 20 | 16 | 9 | 41 | 4 | 0 | 51 |
