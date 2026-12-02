# Petal Sort: 150 Level Kampanyası

Her saksı için aynı renkten tam dört çiçek vardır. Gri çiçeklerin gerçek renkleri de toplama dahildir.
Her dal en fazla dört çiçek taşır. Gri çiçeklerin üzerinde en az bir görünür çiçek vardır.

Gizli çiçekler dalın arkasından başlayan kesintisiz bir gruptur; arkalarında açık çiçek bulunmaz.
11. levelden itibaren 1–2 ödüllü reklam dalı bulunur. Bu dallar açılana kadar kullanılamaz ve boş alan sayılmaz.
Secret brush herhangi bir renkte tamamlanan saksıyla ilerler; hedef simgesi Grey Flower sprite'ıdır.

Toplam dal sınırı reklam dalları dahil 22'dir: sol ve sağ alanlarda en fazla 11'er dal bulunur.
Reklam dalları sağ üst veya orta sıralardadır; en alt sıraya yerleştirilmez.
Gizli çiçeğin gerçek rengi komşularından farklıdır; özellikle ilk 50 bölümde aynı renk tekrar açılmaz.
101–150: her bölümde reklamla açılan dallardan ayrı 1–2 kullanılabilir boş dal bulunur.

- 1–2: 3 dal, 2 renk, bir boş dal; gizli çiçek, reklam dalı ve brush yok.
- 1–3: gerçek kampanya bölümünün üzerinde parmak yönlendirmesi vardır; tamamlanan öğreticiler tekrar gösterilmez.
- 3: 4 dal, 3 renk, bir boş dal ve iki gizli çiçek; sekiz yönlendirilmiş hamleyle çözülür.
- 4: 4 dal, 3 renk, bir boş dal; gizli çiçek, reklam dalı ve brush yok. Dört hamlede çözülebilir.
- 5: 6 dal, 3 renk, bir boş dal ve kısmen dolu dallar; gizli çiçek, reklam dalı ve brush yok.
- 6–8: 8 dal; 9–10: 9 dal. Bir boş dal ve en az 3–5 gizli çiçek; reklam dalı ve brush yok.
- 11–150: her levelde en az üç gizli çiçek vardır.
- 11–15: reklam dalları ve brush mekanikleri başlar; 11, 12 ve 14 dahil seçili levellarda brush bulunur.
- 16–25: 10 dal, yoğun gri renkler ve hiç tam boş dal yok; 16, 18 ve 20 dahil seçili levellarda brush.
- 6–25 arasında kısmen dolu dallar kullanılır; 16–25 arasında üç gri ve bir açık çiçekli dallar bulunabilir.
- 26–40: 9–10 dal; bir veya iki brush, önce ulaşılabilen saksılardan açılır.
- 41–50: 13 dal; daha çok gri ve iki brush.
- 51–60: 13–14 dal; tam boş dal yok, 2–3 çiçekli dallar çalışma alanıdır.
- 61–80: 18–19 dal; üç brush ve yoğun gizli renkler.
- 61–150: brush hedefleri 3–4 tamamlanmış dörtlüdür; renkli hedef veya herhangi renk hedefi kullanılabilir.
- 81–100: 20 dal, 16 saksı, 64 çiçek; son on levelde dört brush.
- 45 ve sonrasında en az bir dört çiçekli dalda üç gri çiçek bulunur.

## Çözüm doğrulaması

CampaignSolutions.json her levelin başlangıcını ve boostersız çözümünü içerir. from/to sıfır tabanlı dal indeksleridir; count taşınan çiçek sayısıdır.
Çözüm, kapasiteye kadar otomatik grup taşıma, açık uçtaki grinin açılması, iki aktif saksı, dalın toplandıktan sonra kaldırılması ve brush koşullarını denetler.
flowerCollectionCount tamamlanması gereken dörtlü/saksı sayısıdır. isSecretFlower açıkken tüm renkler; kapalıyken brushOpenColors rengi sayılır.
Bütün kayıtlı çözümler reklam dalları kilitli halde doğrulanmıştır; reklam izlemek tamamlamak için zorunlu değildir.
Tablodaki hamle sayısı doğrulanmış yolun uzunluğudur; en kısa çözüm iddiası değildir. Elle asset düzenlenirse kayıtlı çözüm yeniden doğrulanmalıdır.

Bu kampanya Level_1–Level_150 dosyalarını kapsar. Tutorial ayrı PetalTutorial.asset olarak kalır; sahnenin test level ayarı bu düzenlemeyle değiştirilmez.
Eski kullanıcı örneği Reference/OriginalLevel_1.asset içinde korunmuştur.

## Level tablosu

| Level | Toplam dal | Saksı | Renk | Gri | Brush | Herhangi renk brush | Reklam dalı | Boş dal | Çözüm hamlesi |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 3 | 2 | 2 | 0 | 0 | 0 | 0 | 1 | 3 |
| 2 | 3 | 2 | 2 | 0 | 0 | 0 | 0 | 1 | 4 |
| 3 | 4 | 3 | 3 | 2 | 0 | 0 | 0 | 1 | 8 |
| 4 | 4 | 3 | 3 | 0 | 0 | 0 | 0 | 1 | 4 |
| 5 | 6 | 4 | 3 | 0 | 0 | 0 | 0 | 1 | 6 |
| 6 | 8 | 6 | 4 | 3 | 0 | 0 | 0 | 1 | 9 |
| 7 | 8 | 6 | 4 | 3 | 0 | 0 | 0 | 1 | 11 |
| 8 | 8 | 6 | 4 | 4 | 0 | 0 | 0 | 1 | 11 |
| 9 | 9 | 7 | 4 | 5 | 0 | 0 | 0 | 1 | 14 |
| 10 | 9 | 7 | 4 | 5 | 0 | 0 | 0 | 1 | 13 |
| 11 | 10 | 7 | 4 | 5 | 1 | 0 | 1 | 0 | 12 |
| 12 | 10 | 7 | 4 | 4 | 1 | 0 | 1 | 1 | 10 |
| 13 | 10 | 7 | 5 | 6 | 0 | 0 | 1 | 0 | 12 |
| 14 | 10 | 7 | 4 | 4 | 2 | 1 | 1 | 0 | 10 |
| 15 | 10 | 7 | 4 | 4 | 0 | 0 | 1 | 1 | 14 |
| 16 | 11 | 8 | 6 | 5 | 1 | 1 | 1 | 0 | 14 |
| 17 | 11 | 8 | 6 | 6 | 1 | 1 | 1 | 0 | 14 |
| 18 | 11 | 8 | 6 | 6 | 2 | 1 | 1 | 0 | 13 |
| 19 | 11 | 8 | 5 | 8 | 1 | 1 | 1 | 0 | 16 |
| 20 | 12 | 8 | 6 | 5 | 2 | 1 | 2 | 0 | 15 |
| 21 | 11 | 8 | 4 | 6 | 1 | 0 | 1 | 0 | 15 |
| 22 | 12 | 8 | 6 | 4 | 2 | 1 | 2 | 0 | 13 |
| 23 | 11 | 8 | 6 | 8 | 1 | 1 | 1 | 0 | 16 |
| 24 | 12 | 8 | 5 | 5 | 2 | 1 | 2 | 0 | 15 |
| 25 | 11 | 8 | 5 | 9 | 1 | 1 | 1 | 0 | 18 |
| 26 | 11 | 7 | 4 | 4 | 1 | 1 | 2 | 1 | 13 |
| 27 | 10 | 7 | 5 | 4 | 1 | 0 | 1 | 1 | 12 |
| 28 | 11 | 7 | 4 | 7 | 1 | 1 | 2 | 1 | 14 |
| 29 | 10 | 7 | 5 | 3 | 1 | 1 | 1 | 1 | 15 |
| 30 | 11 | 7 | 5 | 3 | 1 | 0 | 2 | 1 | 11 |
| 31 | 10 | 7 | 5 | 3 | 1 | 1 | 1 | 1 | 12 |
| 32 | 11 | 7 | 5 | 5 | 1 | 1 | 2 | 1 | 13 |
| 33 | 10 | 7 | 4 | 3 | 1 | 0 | 1 | 1 | 13 |
| 34 | 12 | 8 | 5 | 4 | 2 | 1 | 2 | 1 | 14 |
| 35 | 11 | 8 | 5 | 5 | 2 | 1 | 1 | 1 | 15 |
| 36 | 12 | 8 | 6 | 6 | 2 | 1 | 2 | 1 | 16 |
| 37 | 11 | 8 | 6 | 3 | 2 | 1 | 1 | 1 | 13 |
| 38 | 12 | 8 | 5 | 4 | 2 | 1 | 2 | 1 | 17 |
| 39 | 11 | 8 | 5 | 3 | 2 | 1 | 1 | 1 | 18 |
| 40 | 12 | 8 | 5 | 8 | 2 | 1 | 2 | 1 | 17 |
| 41 | 14 | 10 | 6 | 6 | 2 | 1 | 1 | 1 | 21 |
| 42 | 15 | 10 | 5 | 4 | 2 | 1 | 2 | 1 | 17 |
| 43 | 14 | 10 | 5 | 6 | 2 | 1 | 1 | 1 | 18 |
| 44 | 15 | 10 | 6 | 5 | 2 | 1 | 2 | 1 | 18 |
| 45 | 14 | 10 | 5 | 8 | 2 | 1 | 1 | 1 | 16 |
| 46 | 15 | 10 | 6 | 6 | 2 | 1 | 2 | 1 | 16 |
| 47 | 14 | 10 | 5 | 9 | 2 | 1 | 1 | 1 | 19 |
| 48 | 15 | 10 | 6 | 6 | 2 | 1 | 2 | 1 | 20 |
| 49 | 14 | 10 | 5 | 7 | 2 | 1 | 1 | 1 | 19 |
| 50 | 15 | 10 | 4 | 5 | 2 | 1 | 2 | 1 | 17 |
| 51 | 14 | 10 | 6 | 7 | 2 | 1 | 1 | 0 | 17 |
| 52 | 15 | 10 | 6 | 9 | 2 | 1 | 2 | 0 | 20 |
| 53 | 14 | 10 | 5 | 6 | 2 | 1 | 1 | 0 | 17 |
| 54 | 15 | 10 | 6 | 8 | 2 | 1 | 2 | 0 | 21 |
| 55 | 14 | 10 | 5 | 10 | 2 | 1 | 1 | 0 | 17 |
| 56 | 16 | 11 | 6 | 13 | 2 | 1 | 2 | 0 | 23 |
| 57 | 15 | 11 | 6 | 6 | 2 | 1 | 1 | 0 | 18 |
| 58 | 16 | 11 | 7 | 8 | 2 | 1 | 2 | 0 | 21 |
| 59 | 15 | 11 | 6 | 8 | 2 | 1 | 1 | 0 | 19 |
| 60 | 16 | 11 | 6 | 7 | 2 | 1 | 2 | 0 | 20 |
| 61 | 19 | 14 | 5 | 11 | 3 | 3 | 1 | 0 | 25 |
| 62 | 20 | 14 | 7 | 13 | 3 | 2 | 2 | 0 | 29 |
| 63 | 19 | 14 | 5 | 7 | 3 | 3 | 1 | 0 | 23 |
| 64 | 20 | 14 | 5 | 18 | 3 | 2 | 2 | 0 | 30 |
| 65 | 19 | 14 | 5 | 12 | 3 | 3 | 1 | 0 | 24 |
| 66 | 20 | 14 | 5 | 8 | 3 | 3 | 2 | 0 | 28 |
| 67 | 19 | 14 | 7 | 12 | 3 | 3 | 1 | 0 | 29 |
| 68 | 20 | 14 | 5 | 8 | 3 | 2 | 2 | 0 | 23 |
| 69 | 19 | 14 | 7 | 10 | 3 | 2 | 1 | 0 | 23 |
| 70 | 20 | 14 | 7 | 7 | 3 | 3 | 2 | 0 | 25 |
| 71 | 19 | 14 | 7 | 9 | 3 | 3 | 1 | 0 | 30 |
| 72 | 20 | 14 | 7 | 8 | 3 | 2 | 2 | 0 | 24 |
| 73 | 19 | 14 | 7 | 10 | 3 | 2 | 1 | 0 | 28 |
| 74 | 20 | 14 | 6 | 10 | 3 | 2 | 2 | 0 | 26 |
| 75 | 19 | 14 | 8 | 9 | 3 | 3 | 1 | 0 | 21 |
| 76 | 21 | 15 | 7 | 11 | 3 | 3 | 2 | 0 | 24 |
| 77 | 20 | 15 | 8 | 4 | 3 | 3 | 1 | 0 | 23 |
| 78 | 21 | 15 | 7 | 12 | 3 | 3 | 2 | 0 | 29 |
| 79 | 20 | 15 | 8 | 8 | 3 | 2 | 1 | 0 | 28 |
| 80 | 21 | 15 | 8 | 14 | 3 | 2 | 2 | 0 | 28 |
| 81 | 21 | 16 | 8 | 11 | 3 | 2 | 1 | 0 | 29 |
| 82 | 22 | 16 | 8 | 14 | 3 | 2 | 2 | 0 | 29 |
| 83 | 21 | 16 | 6 | 13 | 3 | 2 | 1 | 0 | 30 |
| 84 | 22 | 16 | 7 | 16 | 3 | 2 | 2 | 1 | 33 |
| 85 | 21 | 16 | 7 | 13 | 3 | 2 | 1 | 0 | 31 |
| 86 | 22 | 16 | 7 | 10 | 3 | 2 | 2 | 0 | 28 |
| 87 | 21 | 16 | 6 | 14 | 3 | 2 | 1 | 0 | 30 |
| 88 | 22 | 16 | 8 | 20 | 3 | 2 | 2 | 0 | 31 |
| 89 | 21 | 16 | 8 | 11 | 3 | 2 | 1 | 0 | 29 |
| 90 | 22 | 16 | 8 | 13 | 3 | 2 | 2 | 0 | 29 |
| 91 | 21 | 16 | 8 | 9 | 4 | 2 | 1 | 1 | 26 |
| 92 | 22 | 16 | 6 | 6 | 4 | 2 | 2 | 0 | 29 |
| 93 | 21 | 16 | 6 | 15 | 4 | 2 | 1 | 0 | 32 |
| 94 | 22 | 16 | 8 | 13 | 4 | 2 | 2 | 0 | 30 |
| 95 | 21 | 16 | 8 | 7 | 4 | 2 | 1 | 0 | 24 |
| 96 | 22 | 16 | 7 | 11 | 4 | 2 | 2 | 0 | 29 |
| 97 | 21 | 16 | 8 | 10 | 4 | 2 | 1 | 0 | 28 |
| 98 | 22 | 16 | 6 | 7 | 4 | 2 | 2 | 1 | 27 |
| 99 | 21 | 16 | 7 | 10 | 4 | 2 | 1 | 0 | 29 |
| 100 | 22 | 16 | 8 | 5 | 4 | 2 | 2 | 0 | 26 |
| 101 | 21 | 16 | 7 | 11 | 4 | 2 | 1 | 1 | 29 |
| 102 | 22 | 16 | 8 | 10 | 4 | 2 | 2 | 2 | 34 |
| 103 | 21 | 16 | 7 | 16 | 4 | 2 | 1 | 1 | 33 |
| 104 | 22 | 16 | 6 | 7 | 4 | 2 | 2 | 1 | 27 |
| 105 | 21 | 16 | 7 | 10 | 4 | 2 | 1 | 2 | 30 |
| 106 | 22 | 16 | 8 | 7 | 4 | 2 | 2 | 1 | 28 |
| 107 | 21 | 16 | 7 | 12 | 4 | 2 | 1 | 1 | 28 |
| 108 | 22 | 16 | 8 | 10 | 4 | 2 | 2 | 2 | 28 |
| 109 | 21 | 16 | 8 | 12 | 4 | 2 | 1 | 1 | 29 |
| 110 | 22 | 16 | 9 | 6 | 4 | 2 | 2 | 1 | 26 |
| 111 | 21 | 16 | 7 | 5 | 4 | 2 | 1 | 2 | 26 |
| 112 | 22 | 16 | 7 | 11 | 4 | 2 | 2 | 1 | 27 |
| 113 | 21 | 16 | 8 | 15 | 4 | 2 | 1 | 1 | 31 |
| 114 | 22 | 16 | 7 | 8 | 4 | 2 | 2 | 2 | 31 |
| 115 | 21 | 16 | 7 | 10 | 4 | 2 | 1 | 1 | 29 |
| 116 | 22 | 16 | 6 | 17 | 4 | 2 | 2 | 1 | 35 |
| 117 | 21 | 16 | 9 | 12 | 4 | 2 | 1 | 2 | 32 |
| 118 | 22 | 16 | 9 | 7 | 4 | 2 | 2 | 1 | 31 |
| 119 | 21 | 16 | 6 | 8 | 4 | 2 | 1 | 1 | 27 |
| 120 | 22 | 16 | 9 | 12 | 4 | 2 | 2 | 2 | 31 |
| 121 | 21 | 16 | 7 | 8 | 4 | 2 | 1 | 1 | 28 |
| 122 | 22 | 16 | 9 | 8 | 4 | 2 | 2 | 1 | 31 |
| 123 | 21 | 16 | 7 | 10 | 4 | 2 | 1 | 2 | 32 |
| 124 | 22 | 16 | 7 | 10 | 4 | 2 | 2 | 1 | 34 |
| 125 | 21 | 16 | 8 | 13 | 4 | 2 | 1 | 1 | 33 |
| 126 | 22 | 16 | 9 | 9 | 4 | 2 | 2 | 2 | 28 |
| 127 | 21 | 16 | 7 | 15 | 4 | 2 | 1 | 1 | 33 |
| 128 | 22 | 16 | 8 | 9 | 4 | 2 | 2 | 1 | 27 |
| 129 | 21 | 16 | 7 | 12 | 4 | 2 | 1 | 2 | 28 |
| 130 | 22 | 16 | 8 | 7 | 4 | 2 | 2 | 1 | 29 |
| 131 | 21 | 16 | 7 | 13 | 4 | 2 | 1 | 1 | 33 |
| 132 | 22 | 16 | 7 | 18 | 4 | 2 | 2 | 2 | 34 |
| 133 | 21 | 16 | 8 | 7 | 4 | 2 | 1 | 1 | 31 |
| 134 | 22 | 16 | 8 | 13 | 4 | 2 | 2 | 1 | 30 |
| 135 | 21 | 16 | 6 | 9 | 4 | 2 | 1 | 2 | 31 |
| 136 | 22 | 16 | 8 | 8 | 4 | 2 | 2 | 1 | 29 |
| 137 | 21 | 16 | 7 | 11 | 4 | 2 | 1 | 1 | 28 |
| 138 | 22 | 16 | 7 | 8 | 4 | 2 | 2 | 2 | 33 |
| 139 | 21 | 16 | 8 | 16 | 4 | 2 | 1 | 1 | 31 |
| 140 | 22 | 16 | 7 | 14 | 4 | 2 | 2 | 1 | 32 |
| 141 | 21 | 16 | 9 | 16 | 4 | 2 | 1 | 2 | 35 |
| 142 | 22 | 16 | 8 | 15 | 4 | 2 | 2 | 1 | 29 |
| 143 | 21 | 16 | 8 | 13 | 4 | 2 | 1 | 1 | 28 |
| 144 | 22 | 16 | 9 | 11 | 4 | 2 | 2 | 2 | 28 |
| 145 | 21 | 16 | 8 | 8 | 4 | 2 | 1 | 1 | 26 |
| 146 | 22 | 16 | 9 | 10 | 4 | 2 | 2 | 1 | 32 |
| 147 | 21 | 16 | 9 | 4 | 4 | 2 | 1 | 2 | 30 |
| 148 | 22 | 16 | 6 | 10 | 4 | 2 | 2 | 1 | 30 |
| 149 | 21 | 16 | 8 | 17 | 4 | 2 | 1 | 1 | 33 |
| 150 | 22 | 16 | 9 | 11 | 4 | 2 | 2 | 2 | 31 |
