# Petal Sort

`Assets/Scenes/GameScene.unity` sahnesini açıp Play'e basın. Yeni oyun `Canvas/PetalRuntime` üzerindeki `PetalGame` bileşeninden yönetilir. Eski Flower Sort scriptleri değiştirilmedi; GameScene içinde pasif durumdalar.

## Level düzenleme

`Levels/PetalStage_1.asset` ilk level ayarıdır: 5 renk, 10 saksı, 40 çiçek ve 2 ek çalışma dalı. Diğer iki asset 12 ve 14 saksılı örneklerdir. Level numarası arttığında bu ayarlar sırayla kullanılır; seed ve level numarası düzeni belirler. Kayıt anahtarı `Petal.Level` olur.

- `Color Count`: üretimde kullanılacak renk sayısı.
- `Pot Count`: toplam saksı; her biri için dört çiçek üretilir. Aynı renk tekrar kullanılabilir.
- `Spare Branches`: başlangıçtaki ek kapasite.
- `Hidden Chance`: açık uçtaki çiçek hariç gizli renk oranı.
- `Rows` boşsa düzen otomatik üretilir. Doluysa kendi dal düzeninizi yazabilirsiniz. Her satırda en fazla dört çiçek bulunmalı; son çiçek görünür olmalı.
- Satır sırası dönüşümlü sol/sağdır. Çiçekler dalın gövde ucundan açık ucuna doğru sıralanır. Sağ dallarda bu sıra görselde ters çevrilir.
- `Pot Queue`: isteğe bağlı saksı sırası. Örneğin Red, Yellow, Red üç saksı ve toplam 8 kırmızı + 4 sarı çiçek demektir. Özel Rows kullanıyorsanız bu sırayı renk toplamlarıyla eşleştirin; hatalı veri yüklemede reddedilir.

Yeni asset için Create > Petal Sort > Stage menüsünü kullanın ve `PetalGame.stages` listesine ekleyin.

## Oyun ve boosterlar

Açık uçtaki aynı renkli grup, aynı renkli açık uca veya boş dala taşınır. Dört aynı renk çiçek eşleşen aktif saksıya uçar; saksı yoksa grup kilitli bekler. Saksı değişince bekleyen gruplar yeniden kontrol edilir. Toplanan dalın yeri boş kalır. Hamle limiti yoktur.

Geri Al son toplanmamış hamleyi ve açılan gizli rengi geri getirir. Mix seçilen dalın yatay sırasını eğri animasyonla değiştirir. Kes seçilen görünür renk grubunu boş dala taşır. Dal Ekle level başına en fazla iki boş dal ekler. Boosterlar başlangıçta üçer adettir; ayrı `Petal.*` kayıtlarında saklanır. Bittiklerinde mevcut panel üzerinden 100 oyun parasıyla üç adet alınır. Başlangıç bakiyesi 500, level ödülü 100'dür.

Overlay Canvas üzerinde renkli iz `PetalRibbon` UI mesh'iyle çizilir; kamera/dünya Canvas'ında `TrailRenderer` kullanılır. Böylece iz arka planın arkasında kalmaz. Gizli çiçeğin izi de gri kalır.

## Kontroller

Play Mode'da Petal Sort > Run Play Checks, 300 üretilmiş düzenin toplamlarını ve temel oyun akışlarını kontrol eder. Test, geçici levelları ve booster/para kayıtlarını sonunda geri yükler. Sonucu Console'da `PASS` olarak raporlar.

Petal Sort > Configure GameScene, sahne bağlantılarını ve yeni prefabları tekrar kuran geliştirme aracıdır; sahne düzenini varsayılan hale getirir. Kendi sahne yerleşiminizi korumak istiyorsanız yeniden çalıştırmayın.
