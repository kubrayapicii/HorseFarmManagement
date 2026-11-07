# 📒 Geliştirme Notları

Bu dosyada projeyi geliştirirken her gün ne yaptığımı, ne öğrendiğimi ve nerede takıldığımı not alıyorum.

---

## Gün 0 - 05.11.2026

**Ne yaptım:**
- Projeyi `dotnet new console --use-program-main` komutuyla oluşturdum.
- `dotnet new gitignore` ile .gitignore dosyasını ekledim.
- README.md ve NOTLAR.md dosyalarını oluşturdum.
- Projeyi private olarak GitHub'a yükledim.

**Ne öğrendim:**
- `--use-program-main` ile Program sınıfı ve static Main metodu açıkça görünüyor. Main static çünkü program başlarken henüz hiçbir nesne yok.
- .gitignore, bin ve obj klasörlerini bilgisayarımdan silmez; sadece Git'in onları takip etmemesini sağlar.
- .gitignore ilk commit'ten önce eklenmeli. Sonradan eklenirse daha önce gönderilen dosyalar GitHub'da kalır.

**Nerede takıldım:**
- README.md'yi yanlışlıkla klasör olarak oluşturdum. Yanındaki ok işaretinden klasör olduğunu anladım, silip "New File" ile tekrar oluşturdum. Push sırasında ‘Invalid username or token’ hatası aldım; Keychain’deki eski GitHub token’ını silip VS Code’un GitHub girişiyle tekrar gönderdim.

**Plan:**
- Projeyi iki haftaya böldüm: 1. hafta temel sürüm, 2. hafta genişletme.
- Ara hedef: 15.11.2026, final hedefi: 22.11.2026.

## 💡💡 Gelecek Fikirler 
- At cinsiyeti (Gender enum: kısrak / aygır / iğdiş)
- Hamile kısrak takibi (veteriner modülüyle bağlantılı)

## Gün 1 - 06.11.2026

**Ne yaptım:**
- Enums klasörünü oluşturdum.
- ExperienceLevel (Beginner, Intermediate, Advanced) ve HorseBreedType (Horse, Pony) enumlarını yazdım.
- Horse'a virtual GetInfo metodu yazdım, SchoolHorse ve BoardingHorse'ta override ettim.
- Program.cs'de iki at oluşturup bilgilerini ekrana yazdırdım, miras ve polymorphism'in çalıştığını gördüm.


**Ne öğrendim:**
- Enum, sabit seçeneklerden oluşan bir listedir. Sadece tanımlanan değerler kullanılabilir.
- String yerine enum kullanınca yazım hataları program çalışmadan, derleme anında yakalanır.
- Enum değerleri arka planda sayıdır (0, 1, 2...). Bu yüzden karşılaştırılabilirler ve sıraları önemlidir.
- Miras alınan özellikler (Id gibi) alt sınıfa tekrar yazılmaz.
- string null olabildiği için string.Empty ile başlatılır. int, double ve enum'lar varsayılan değer alır (0, 0.0, ilk enum değeri).
- Para için decimal kullanılır, değerin sonuna m eklenir.
- Parametreli constructor yazılmadıysa nesneye object initializer ile (Özellik = değer) değer verilir.
- virtual: alt sınıf bu metodu değiştirebilir. 
override: üst sınıftaki metodun yerine benimki çalışsın. base: üst sınıfın metodunu çağırır.
- base.GetInfo() kullanınca ortak kısım tek yerde durur (DRY - Don't Repeat Yourself). Horse'ta yaptığım değişiklik iki at türünde de göründü.
- String interpolation'da süslü parantezin içine sadece değerler girer, açıklama metinleri dışarıda kalır. :N2 ile sayı formatlanır.
- Metot metni üretip return eder, ekrana yazdırma işi Program.cs'nindir.


**Nerede Takıldım:**
- Object initializer yerine parantez içinde sıralı değer verdim. Constructor olmadığı için hata aldım, süslü parantez ve "Özellik = değer" yapısına geçtim.
- Önceki denemeden kalan bir kapanış parantezi hataya sebep oldu, kırmızı çizgiyi takip ederek buldum.
- Süslü parantezin içine neyin yazılacağını karıştırdım. Değerin nesnenin içinden geldiğini, GetInfo'ya elle yazılmadığını anladım.



## Gün 2 - 07.11.2026

**Ne yaptım:**
- Person (abstract) sınıfını yazdım: FullName, Age, PhoneNumber ve virtual GetInfo.
- Person'dan türeyen Rider sınıfını yazdım: WeightKg, Level ve override GetInfo.
- Program.cs'de bir binici oluşturup bilgilerini ekrana yazdırdım.
- Bu adımın büyük kısmını ipucu almadan, Gün 1'deki Horse yapısını örnek alarak kendim yazdım.
- Stall (boks) sınıfını yazdım: StallNumber, CurrentHorse (Horse?) ve hesaplanan IsOccupied property'si.
- Program.cs'de bir dolu bir boş boks oluşturup GetInfo ile test ettim.


**Ne öğrendim:**
- Aynı miras yapısı farklı yerlerde tekrar kullanılabilir: BaseEntity → Person → Rider, tıpkı BaseEntity → Horse → SchoolHorse gibi.
- ExperienceLevel enum'unu hem atta hem binicide kullandım. Uygunluk kontrolünde bu iki değer karşılaştırılacak.
- Telefon numarası string tutulur: üzerinde hesap yapılmaz, 0 ile başlar ve +90 gibi karakterler içerebilir. Kural: hesap yapılmayacaksa string.
- Üst sınıf alt sınıfların kim olduğunu bilmemeli. Person'da "Binici:" yerine genel bir etiket ("Ad Soyad:") kullanılmalı, yoksa ileride eklenecek bir çalışan da "Binici" görünür.
- "0 references" uyarısı, bir property'nin hiçbir yerde kullanılmadığını gösterir. Kullandığımı düşündüğüm bir yerde bunu görürsem bir hata var demektir.
- return'den sonra yazılan kod hiçbir zaman çalışmaz.
- Her sınıfın Id sırası ayrıdır: 1 numaralı at ile 1 numaralı binici farklı kayıtlardır.
- Bir sınıf başka bir sınıfı property olarak tutabilir (has-a = "sahip olma" ilişkisi). Miras ise is-a ("bir ...dır") ilişkisidir.
- Horse? (soru işareti): Bu değer null olabilir ve bu bilerek yapılmış bir tercihtir. Boks boş olabilir.
- get'in içine süslü parantez açıp return yazılabilir. Böylece property değer saklamaz, her okunduğunda hesaplar (IsOccupied).
- Set'i olmayan bir property'ye dışarıdan değer verilemez.
- return sadece if'ten değil, bütün metottan çıkar. if ve else'in ikisinde de return varsa sonrasına return yazmaya gerek yoktur.
- Süslü parantez içine bool koyulursa True/False yazılır, bir nesne koyulursa sınıfın adı yazılır. Nesnenin içindeki bir değere nokta ile ulaşılır.
- C# IsOccupied'ın içine bakmadığı için null uyarısı verdi. Doğrudan null kontrolü yapınca uyarı kayboldu.
- Ata boks atarken yeni at oluşturulmaz, var olan nesne verilir. Boks atın kopyasını değil, kendisini tutar.
- Horse bekleyen yere SchoolHorse ya da BoardingHorse da verilebilir (miras).


**Nerede takıldım:**
- Rider'ın GetInfo'sunda {Level} yerine {ExperienceLevel.Beginner} yazmıştım. Program hata vermedi ama bütün biniciler Beginner görünecekti. Level'in "0 references" göstermesinden fark ettim, düzelttim ve seviyeyi Advanced yapıp test ettim.
- return'ün sadece if bloğundan çıktığını sanıp metodun sonuna gereksiz bir return yazdım, ulaşılamayan kod uyarısı aldım.
- Süslü parantezin içine {IsOccupied} ve {CurrentHorse} yazdım. True ve sınıf adı yazacağını fark edip "Dolu" kelimesini düz metin yaptım, ata .Name ile ulaştım.
