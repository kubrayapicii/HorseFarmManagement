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
- ReadInt'e min/max sınırı eklenecek (negatif yaş ya da menüde olmayan seçenek girilmesin).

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
- Helpers klasörünü oluşturdum.
- InputHelper (static) yazdım: ReadInt ve ReadString metotları. Kullanıcı doğru değer girene kadar tekrar soruyor.
- ConsoleHelper (static) yazdım: WriteTitle (camgöbeği başlık), WriteError (kırmızı), WriteSuccess (yeşil).
- Program.cs'de InputHelper'ı test ettim: "abc", "8,5", boş giriş ve sadece boşluk denedim, hepsi doğru şekilde reddedildi.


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
- static: Kopyası (new) üretilmeyen, doğrudan sınıf adıyla kullanılan yapı. Console.WriteLine de static. Static sınıfın bütün metotları da static olmalı.
- Property bir değer saklar ({ get; set; }), metot bir iş yapar (parantez + gövde). Çalışan kodlar (while, if, return) her zaman bir metodun içine yazılır.
- Parametre (prompt): Metot hangi soruyu soracağını bilmez, soruyu çağıran yer verir. Tek metotla proje boyunca farklı sorular sorulabilir.
- Değişkenin adı ile değeri farklıdır: Tırnak içinde yazılırsa düz metin, tırnaksız yazılırsa değişkenin içindeki değer kullanılır.
- while(true): Kendi kendine durmayan döngü. Çıkışı içerideki return sağlar, return bütün metottan çıkar.
- int.TryParse iki cevap verir: Başarılı mı (true/false, return ile) ve sayının kendisi (out ile).
- ! (değil) tek bir bool'u tersine çevirir ve en başa yazılır. != ise iki değeri karşılaştırır.
- string.IsNullOrWhiteSpace: Boş, null ya da sadece boşluk mu kontrol eder. C# bu metodu tanıdığı için sonrasında null uyarısı vermez.
- Console.Write alt satıra geçmez, Console.WriteLine geçer.
- void: Hiçbir şey döndürmeyen metodun dönüş tipi.
- Renkler: Console.ForegroundColor ile yazı rengi değiştirilir. Renkler hazır bir enum olan ConsoleColor'dan gelir (Red, Green, Cyan = camgöbeği). İşten sonra Console.ResetColor() ile renk sıfırlanmalı.
- .ToUpper() metni büyük harfe çevirir.
- Static metot çağırıp sonucunu kaydetmek: tip + değişken adı = SınıfAdı.MetotAdı("soru");
- Genel amaçlı araçlar nerede kullanılacağını bilmemeli: "Geçersiz seçim" yerine "Geçersiz giriş" gibi genel mesajlar.
- Tek metot = tek iş.

**Nerede takıldım:**
- Rider'ın GetInfo'sunda {Level} yerine {ExperienceLevel.Beginner} yazmıştım. Program hata vermedi ama bütün biniciler Beginner görünecekti. Level'in "0 references" göstermesinden fark ettim, düzelttim ve seviyeyi Advanced yapıp test ettim.
- return'ün sadece if bloğundan çıktığını sanıp metodun sonuna gereksiz bir return yazdım, ulaşılamayan kod uyarısı aldım.
- Süslü parantezin içine {IsOccupied} ve {CurrentHorse} yazdım. True ve sınıf adı yazacağını fark edip "Dolu" kelimesini düz metin yaptım, ata .Name ile ulaştım.
- Metot yerine property yazdım ({ get; set; }). Farkı öğrenip metoda çevirdim.
- prompt'u "promt" yazdım. TryParse'ın sonucunu prompt'a atamaya çalıştım; sonucu doğrudan if'in koşulunda kullanmayı öğrendim.
- != ile !'yi karıştırdım.

## Gün 3 - 09.11.2026

**Ne yaptım:**
- InputHelper'daki hata mesajlarını ConsoleHelper.WriteError ile kırmızı yaptım. Program.cs'de üç rengi test ettim. Böylece Gün 2 tamamlandı.
- Interfaces klasörünü oluşturup ilk interface'imi yazdım: IRepository<T> (Add, GetAll, GetById, Remove).
- Repositories klasörünü oluşturup Repository<T> sınıfını yazdım ve IRepository<T>'yi uyguladım.

**Ne öğrendim:**
- Interface bir sözleşmedir: Metotların sadece adını, parametrelerini ve dönüş tipini söyler, içini yazmaz. Sözleşmeyi imzalayan sınıf bu metotları yazmak zorundadır. Eksik metot varsa proje derlenmez.
- Interface isimleri I harfiyle başlar. Interface'teki metotlar gövdesizdir ve noktalı virgülle biter, public yazmaya gerek yoktur.
- Generic (<T>): T bir yer tutucudur, tip kullanılırken belirlenir. Tek bir Repository sınıfı atlar, biniciler ve bokslar için kullanılabilir.
- where T : BaseEntity kısıtı sayesinde T ne olursa olsun bir Id'si olduğu garanti edilir. Bu yüzden entity.Id ve item.Id yazabiliyorum.
- Field (alan): Sınıfın içinde saklı, get/set'i olmayan değişken. private olursa dışarıdan erişilemez; kayıtlar ancak metotlar üzerinden değiştirilebilir. Private field isimleri alt çizgiyle başlar (_items, _nextId).
- Liste kullanılmadan önce new ile oluşturulmalı, yoksa null olur.
- Add, kayda Id'yi otomatik veriyor ve sayacı artırıyor (_nextId++).
- foreach (Tip isim in liste): Listedeki her eleman için döner. Bulunca return etmek döngüyü ve metodu bitirir; döngü biterse bulunamamış demektir.
- Eşitlik kontrolü == ile yapılır, tek = değer atar.
- Bir metot, aynı sınıftaki başka bir metodu çağırabilir: Remove, kaydı bulmak için GetById'yi kullanıyor (DRY).
- Bir değişkenin değeri kodda tanımlandığı satırdan sonra kullanılabilir.
- Türkçe klavyede büyük I yazarken dikkat: Lİst (noktalı İ) ile List farklı kelimelerdir.

**Nerede takıldım:**
- Parametre yazarken tip ile isim arasına virgül koydum (T, entity). Virgül farklı parametreleri ayırır, tip ile isim arasında boşluk olur.
- GetAll'a hem void hem List<T> yazdım. Bir metodun tek bir dönüş tipi olur.

---

## Gün 3 (devam) - 10.11.2026

**Ne yaptım:**
- Program.cs'de at ve binici için iki ayrı depo oluşturdum: Repository<Horse> ve Repository<Rider>.
- Elle verdiğim Id'leri silip atları ve biniciyi depolara ekledim; Id'ler otomatik verildi.
- GetAll + foreach ile listeledim, GetById ile Queen'i buldum, Remove ile Fırtına'yı silip listeyi tekrar yazdırdım. Dört metodun da çalıştığını gördüm.

**Ne öğrendim:**
- Aynı generic sınıftan farklı tiplerde depolar oluşturulabilir. Her deponun kendi listesi ve kendi Id sayacı vardır.
- Repository<Horse>'a SchoolHorse ve BoardingHorse eklenebilir (miras), ama Rider eklenemez. Generic tip güvenliği sağlar.
- Private listeye (_items) Program.cs'den erişilemez; liste GetAll ile istenir.
- is not null, != null ile aynı işi yapar.
- Bool döndüren bir metot doğrudan if'in koşuluna yazılabilir: if (horseRepository.Remove(2)).
- Bir satırın if/else'in içine mi dışına mı yazılacağına karar verirken: "Bu satır sadece bu durumda mı, yoksa her durumda mı çalışmalı?"
- Silinen bir kaydın Id'si tekrar kullanılmaz, sayaç geri gitmez.

**Nerede takıldım:**
- Depoya eklenen nesnelerin, nesneler oluşturulduktan sonra eklenmesi gerektiğini öğrendim.
- Silme sonrası listeyi yazdıran foreach'i else'in içine koydum; liste sadece silme başarısız olursa yazılacaktı. Dışarı taşıdım.

---

## Gün 4 - 12-19.11.2026

**Ne yaptım:**
- Program.cs'deki test kodlarını temizledim; sadece depolar ve başlangıç verileri (Queen, Fırtına, Melike Orak) kaldı.
- while(true) + switch ile ana menüyü yazdım: At İşlemleri, Binici İşlemleri, Çıkış.
- At işlemleri alt menüsünü yazdım: Listele, Ekle (Ara ve Sil sonraya kaldı).
- InputHelper'a ReadDouble, ReadDecimal ve sınırlı ReadInt (min, max) ekledim.
- At eklerken okul atı / pansiyon atı seçimine göre farklı bilgiler sordum ve atı depoya ekledim.

**Ne öğrendim:**
- break sadece switch'ten çıkar, döngü devam eder. return ise içinde bulunduğu metottan çıkar: Main'de programı bitirir, alt menü metodunda ana menüye geri döndürür.
- C#'ta her case break ya da return ile bitmek zorundadır.
- Bir metoda nesne parametre olarak gönderilebilir: alt menüye depoyu gönderdim.
- Overloading: Aynı isimde, farklı parametreli iki metot olabilir. ReadInt(prompt) ve ReadInt(prompt, min, max). Sınırlı olan, içeride sınırsız olanı çağırıyor (DRY).
- Parametre ile değer farklıdır: Metodu tanımlarken min/max birer isimdir; çağırırken onların yerine gerçek sayıları (1, 2) yazarım.
- Tırnağın içindeki virgül metnin parçasıdır, tırnağın dışındaki virgül parametreleri ayırır.
- Soru metnine "1 ile 10 arası" yazmak bir şeyi kontrol etmez; sınırı parametreler koyar.
- Cast: Sayıyı enum'a çevirmek için önüne parantez içinde enum adı yazılır. Kullanıcı 1'den, enum 0'dan başladığı için 1 çıkarılır: (ExperienceLevel)(levelChoice - 1).
- Generic depoda T = Horse ise GetAll'un dönüş tipi List<Horse> olur.
- Listenin eleman sayısı Count ile öğrenilir (parantezsiz, çünkü property).
- dotnet watch: Kaydettiğim anda programı yeniden derleyip başlatır.
- Değişken isimleri camelCase (ownerName), property isimleri PascalCase (OwnerName). C# büyük-küçük harfe duyarlıdır.

**Nerede takıldım:**
- default'ta return kullandım; geçersiz seçimde program kapanıyordu. break yaptım.
- ReadInt'e soru yerine Console.ReadLine() verdim.
- ReadInt'e min ve max kelimelerini yazdım, gerçek sayıları vermem gerekiyordu.
- Sorunun cevabını ("Lorenzo") soru metnine yazdım; parantezin içi her zaman kullanıcıya sorulacak sorudur.
- Aynı isimde iki değişken tanımladım (levelChoice); yeni değişkene level adını verdim.
- ReadDecimal'ı kopyalarken dönüş tipini double bıraktım.

---

## Gün 5 - 20.11.2026 / 04.12.2026

**Ne yaptım:**
- At menüsüne Ara ve Sil seçeneklerini ekledim; at menüsü tamamlandı.
- At menüsünü Program.cs'den Menus klasöründeki HorseMenu sınıfına taşıdım (refactoring).
- HorseMenu'ye constructor ile depoyu verdim; Program.cs'de new HorseMenu(horseRepository) ile oluşturup horseMenu.Show() ile çağırdım.

**Ne öğrendim:**
- foreach bir liste üzerinde çalışır; GetById tek bir at döndürdüğü için foreach'e gerek yoktur.
- Bir switch'in bütün case'leri aynı kapsamı paylaşır; case 3'teki id ile case 4'teki değişken aynı isimde olamaz (deleteId).
- Refactoring: Kodun yeri değişir, davranışı değişmez.
- Constructor: Nesne oluşturulurken çalışan, sınıfla aynı isimli, dönüş tipi olmayan özel metot. Dışarıdan gelen depoyu field'a kaydeder.
- Parametre sadece constructor çalışırken vardır; field ise nesne yaşadığı sürece kalır.
- readonly: Field'a sadece constructor'da değer verilebilir.
- Field kullanan metotlar static olamaz, çünkü field'lar nesneye aittir.
- Program.cs bir orkestra şefi gibidir: Nesneleri oluşturur, işi menülere ve depolara bırakır.

**Nerede takıldım:**
- Arama sonucunu foreach ile yazdırmaya çalıştım.
- Kodu taşırken eski metodun başlığını da yapıştırdım; Show'un içinde ikinci bir metot oluştu.

---

## Gün 6 - 06.12.2026

**Ne yaptım:**
- RiderMenu sınıfını doğrudan Menus klasöründe yazdım: field, constructor, Show.
- Binici menüsünü programa bağladım ve Listele, Ekle, Ara, Sil seçeneklerinin hepsini yazdım. Binici menüsü tamamlandı.

**Ne öğrendim:**
- HorseMenu.Show ile RiderMenu.Show aynı metot değil; isimleri aynı olan iki ayrı metottur. C# noktanın solundaki nesneye bakarak hangisinin çalışacağını bilir.
- Generic'te tek sınıf farklı tiplerle kullanılır (Repository<T>); menülerde ise iki ayrı sınıf, iki ayrı Show vardır.
- Bir metot değer döndürüyorsa (GetInfo) o değer ya bir değişkene alınmalı ya da kullanılmalı (Console.WriteLine), yoksa kaybolur.

**Nerede takıldım:**
- rider.GetInfo()'yu Console.WriteLine olmadan yazdım; metin hazırlandı ama ekrana yazılmadı.
- RiderMenu'de constructor'ı unuttum; readonly field'a hiç değer verilmiyordu.

---

## Gün 7 - 06-07.12.2026

**Ne yaptım:**
- SuitabilityMenu sınıfını Menus klasöründe yazdım: field'lar, constructor, Show.
- Uygunluk menüsünü ana menüye 3. seçenek olarak bağladım (1 - Binici ve atı kontrol et, 2 - Biniciye uygun atları listele, 0 - Ana menüye dön).
- Services klasörünü oluşturup MatchingService sınıfını yazdım: IsWeightSuitable ve IsLevelSuitable metotları.
- MatchingService'i SuitabilityMenu'ye constructor ile verdim; Program.cs'de servisi oluşturup menüye gönderdim.

**Ne öğrendim:**
- Menü konuşur, servis düşünür, depo saklar: Kullanıcıyla konuşma menünün, karar verme servisin, kayıtları tutma deponun işidir.
- Uygunluk kuralları: Binicinin kilosu atın kilosunun %20'sini geçmemeli (ponyler dahil). Binicinin seviyesi atın seviyesine eşit ya da yüksek olmalı.
- Enum'lar arka planda sayı olduğu için >= ile karşılaştırılabilir (Beginner < Intermediate < Advanced). Gün 1'de öğrendiğim "enum sırası önemlidir" kuralını burada kullandım.
- Bool döndüren metot bir soruya evet/hayır cevabı verir: "Bu binici bu ata uygun mu?"
- Bir constructor birden fazla bağımlılık alabilir: SuitabilityMenu hem iki depoyu hem servisi alıyor.
- Başka klasördeki bir sınıfı kullanmak için dosyanın başına o klasörün namespace'i using ile eklenir.
 

**Sıradaki adım:**
- Menüdeki 1 ve 2 numaralı seçeneklerin içini MatchingService ile doldurmak.
- Binici kilosu için 90 kg üst sınırını eklemek.
