# Petal Sort: 100 Level Kampanyası

Her saksı için aynı renkten tam dört çiçek vardır. Gri çiçeklerin gerçek renkleri de toplama dahildir.
Her dal en fazla dört çiçek taşır. Gri çiçeklerin üzerinde en az bir görünür çiçek vardır.

Aşağıdaki dal aralıkları ana oyun alanıdır; her levele ayrıca 1–2 ödüllü reklam dalı eklenmiştir. Bu dallar açılana kadar kullanılamaz ve boş alan sayılmaz.
Secret brush herhangi bir renkte tamamlanan saksıyla ilerler; hedef simgesi Grey Flower sprite'ıdır.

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
flowerCollectionCount tamamlanması gereken dörtlü/saksı sayısıdır. isSecretFlower açıkken tüm renkler; kapalıyken brushOpenColors rengi sayılır.
Bütün kayıtlı çözümler reklam dalları kilitli halde doğrulanmıştır; reklam izlemek tamamlamak için zorunlu değildir.
Tablodaki hamle sayısı doğrulanmış yolun uzunluğudur; en kısa çözüm iddiası değildir. Elle asset düzenlenirse kayıtlı çözüm yeniden doğrulanmalıdır.

GameScene içindeki PetalLevelLoader listesi Level_1–Level_100 sırasındadır; test level zorlaması kapalıdır. Tutorial ayrı PetalTutorial.asset olarak kalır.
Eski kullanıcı örneği Reference/OriginalLevel_1.asset içinde korunmuştur.

## Level tablosu

| Level | Toplam dal | Saksı | Renk | Gri | Brush | Herhangi renk brush | Reklam dalı | Boş dal | Çözüm hamlesi |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 8 | 5 | 3 | 10 | 1 | 1 | 1 | 1 | 15 |
| 2 | 8 | 5 | 3 | 10 | 0 | 0 | 1 | 0 | 14 |
| 3 | 8 | 5 | 3 | 11 | 0 | 0 | 1 | 0 | 15 |
| 4 | 8 | 5 | 3 | 12 | 0 | 0 | 1 | 1 | 17 |
| 5 | 9 | 6 | 3 | 13 | 1 | 1 | 1 | 0 | 16 |
| 6 | 9 | 6 | 5 | 14 | 0 | 0 | 1 | 1 | 18 |
| 7 | 9 | 6 | 4 | 13 | 1 | 1 | 1 | 0 | 17 |
| 8 | 9 | 6 | 4 | 13 | 0 | 0 | 1 | 0 | 19 |
| 9 | 9 | 6 | 5 | 15 | 0 | 0 | 1 | 1 | 19 |
| 10 | 9 | 6 | 5 | 13 | 2 | 1 | 1 | 0 | 19 |
| 11 | 10 | 7 | 4 | 17 | 0 | 0 | 1 | 0 | 23 |
| 12 | 10 | 7 | 4 | 17 | 1 | 0 | 1 | 1 | 21 |
| 13 | 10 | 7 | 4 | 16 | 0 | 0 | 1 | 0 | 23 |
| 14 | 10 | 7 | 4 | 16 | 2 | 1 | 1 | 0 | 19 |
| 15 | 10 | 7 | 4 | 17 | 0 | 0 | 1 | 1 | 23 |
| 16 | 11 | 8 | 5 | 20 | 1 | 1 | 1 | 0 | 24 |
| 17 | 11 | 8 | 6 | 20 | 1 | 1 | 1 | 0 | 26 |
| 18 | 11 | 8 | 5 | 20 | 2 | 1 | 1 | 0 | 25 |
| 19 | 11 | 8 | 5 | 20 | 1 | 1 | 1 | 0 | 27 |
| 20 | 12 | 8 | 4 | 20 | 2 | 1 | 2 | 0 | 27 |
| 21 | 11 | 8 | 5 | 20 | 1 | 0 | 1 | 0 | 27 |
| 22 | 12 | 8 | 5 | 21 | 2 | 1 | 2 | 0 | 28 |
| 23 | 11 | 8 | 4 | 21 | 1 | 1 | 1 | 0 | 28 |
| 24 | 12 | 8 | 6 | 20 | 2 | 1 | 2 | 0 | 25 |
| 25 | 11 | 8 | 5 | 20 | 1 | 1 | 1 | 0 | 28 |
| 26 | 11 | 7 | 5 | 9 | 1 | 1 | 2 | 1 | 20 |
| 27 | 10 | 7 | 4 | 9 | 1 | 0 | 1 | 1 | 15 |
| 28 | 11 | 7 | 5 | 9 | 1 | 1 | 2 | 1 | 15 |
| 29 | 10 | 7 | 4 | 9 | 1 | 1 | 1 | 1 | 17 |
| 30 | 11 | 7 | 5 | 9 | 1 | 0 | 2 | 1 | 18 |
| 31 | 10 | 7 | 4 | 9 | 1 | 1 | 1 | 1 | 17 |
| 32 | 11 | 7 | 5 | 9 | 1 | 1 | 2 | 1 | 17 |
| 33 | 10 | 7 | 5 | 9 | 1 | 0 | 1 | 1 | 16 |
| 34 | 12 | 8 | 4 | 10 | 2 | 1 | 2 | 1 | 21 |
| 35 | 11 | 8 | 4 | 10 | 2 | 1 | 1 | 1 | 21 |
| 36 | 12 | 8 | 5 | 10 | 2 | 1 | 2 | 1 | 21 |
| 37 | 11 | 8 | 5 | 10 | 2 | 1 | 1 | 1 | 19 |
| 38 | 12 | 8 | 5 | 10 | 2 | 1 | 2 | 1 | 21 |
| 39 | 11 | 8 | 5 | 10 | 2 | 1 | 1 | 1 | 22 |
| 40 | 12 | 8 | 4 | 10 | 2 | 1 | 2 | 1 | 20 |
| 41 | 14 | 10 | 5 | 17 | 2 | 1 | 1 | 1 | 29 |
| 42 | 15 | 10 | 6 | 17 | 2 | 1 | 2 | 1 | 28 |
| 43 | 14 | 10 | 4 | 17 | 2 | 1 | 1 | 1 | 26 |
| 44 | 15 | 10 | 6 | 17 | 2 | 1 | 2 | 1 | 27 |
| 45 | 14 | 10 | 6 | 19 | 2 | 1 | 1 | 1 | 33 |
| 46 | 15 | 10 | 6 | 18 | 2 | 1 | 2 | 1 | 27 |
| 47 | 14 | 10 | 5 | 17 | 2 | 1 | 1 | 1 | 27 |
| 48 | 15 | 10 | 5 | 18 | 2 | 1 | 2 | 1 | 28 |
| 49 | 14 | 10 | 5 | 18 | 2 | 1 | 1 | 1 | 31 |
| 50 | 15 | 10 | 4 | 19 | 2 | 1 | 2 | 1 | 29 |
| 51 | 14 | 10 | 6 | 18 | 2 | 1 | 1 | 0 | 28 |
| 52 | 15 | 10 | 6 | 18 | 2 | 1 | 2 | 0 | 29 |
| 53 | 14 | 10 | 5 | 18 | 2 | 1 | 1 | 0 | 26 |
| 54 | 15 | 10 | 6 | 17 | 2 | 1 | 2 | 0 | 27 |
| 55 | 14 | 10 | 5 | 18 | 2 | 1 | 1 | 0 | 26 |
| 56 | 16 | 11 | 7 | 18 | 2 | 1 | 2 | 0 | 29 |
| 57 | 15 | 11 | 6 | 19 | 2 | 1 | 1 | 0 | 29 |
| 58 | 16 | 11 | 7 | 19 | 2 | 1 | 2 | 0 | 30 |
| 59 | 15 | 11 | 6 | 19 | 2 | 1 | 1 | 0 | 33 |
| 60 | 16 | 11 | 5 | 18 | 2 | 1 | 2 | 0 | 29 |
| 61 | 19 | 14 | 6 | 30 | 3 | 2 | 1 | 0 | 44 |
| 62 | 20 | 14 | 7 | 30 | 3 | 2 | 2 | 0 | 42 |
| 63 | 19 | 14 | 6 | 30 | 3 | 2 | 1 | 0 | 44 |
| 64 | 20 | 14 | 6 | 32 | 3 | 2 | 2 | 0 | 41 |
| 65 | 19 | 14 | 6 | 30 | 3 | 2 | 1 | 0 | 43 |
| 66 | 20 | 14 | 7 | 31 | 3 | 2 | 2 | 0 | 40 |
| 67 | 19 | 14 | 7 | 31 | 3 | 2 | 1 | 0 | 45 |
| 68 | 20 | 14 | 5 | 31 | 3 | 2 | 2 | 0 | 43 |
| 69 | 19 | 14 | 6 | 31 | 3 | 2 | 1 | 0 | 39 |
| 70 | 20 | 14 | 6 | 30 | 3 | 2 | 2 | 0 | 43 |
| 71 | 19 | 14 | 8 | 31 | 3 | 2 | 1 | 0 | 46 |
| 72 | 20 | 14 | 7 | 31 | 3 | 2 | 2 | 0 | 44 |
| 73 | 19 | 14 | 8 | 31 | 3 | 2 | 1 | 0 | 42 |
| 74 | 20 | 14 | 6 | 30 | 3 | 2 | 2 | 0 | 43 |
| 75 | 19 | 14 | 7 | 30 | 3 | 2 | 1 | 0 | 43 |
| 76 | 21 | 15 | 7 | 33 | 3 | 2 | 2 | 0 | 50 |
| 77 | 20 | 15 | 7 | 34 | 3 | 2 | 1 | 0 | 46 |
| 78 | 21 | 15 | 5 | 33 | 3 | 2 | 2 | 0 | 45 |
| 79 | 20 | 15 | 6 | 33 | 3 | 2 | 1 | 0 | 49 |
| 80 | 21 | 15 | 7 | 34 | 3 | 2 | 2 | 0 | 48 |
| 81 | 21 | 16 | 8 | 40 | 3 | 2 | 1 | 0 | 54 |
| 82 | 22 | 16 | 7 | 40 | 3 | 2 | 2 | 0 | 49 |
| 83 | 21 | 16 | 6 | 40 | 3 | 2 | 1 | 0 | 51 |
| 84 | 22 | 16 | 8 | 40 | 3 | 2 | 2 | 0 | 52 |
| 85 | 21 | 16 | 7 | 40 | 3 | 2 | 1 | 0 | 52 |
| 86 | 22 | 16 | 8 | 40 | 3 | 2 | 2 | 0 | 53 |
| 87 | 21 | 16 | 8 | 40 | 3 | 2 | 1 | 0 | 57 |
| 88 | 22 | 16 | 7 | 40 | 3 | 2 | 2 | 0 | 54 |
| 89 | 21 | 16 | 8 | 40 | 3 | 2 | 1 | 0 | 52 |
| 90 | 22 | 16 | 7 | 41 | 3 | 2 | 2 | 0 | 50 |
| 91 | 21 | 16 | 7 | 40 | 4 | 2 | 1 | 0 | 50 |
| 92 | 22 | 16 | 6 | 40 | 4 | 2 | 2 | 0 | 49 |
| 93 | 21 | 16 | 8 | 40 | 4 | 2 | 1 | 0 | 49 |
| 94 | 22 | 16 | 8 | 40 | 4 | 2 | 2 | 0 | 53 |
| 95 | 21 | 16 | 8 | 40 | 4 | 2 | 1 | 0 | 51 |
| 96 | 22 | 16 | 8 | 41 | 4 | 2 | 2 | 0 | 51 |
| 97 | 21 | 16 | 7 | 41 | 4 | 2 | 1 | 0 | 54 |
| 98 | 22 | 16 | 9 | 40 | 4 | 2 | 2 | 0 | 52 |
| 99 | 21 | 16 | 7 | 40 | 4 | 2 | 1 | 0 | 51 |
| 100 | 22 | 16 | 9 | 41 | 4 | 2 | 2 | 0 | 51 |
