# 🐴 At Çiftliği Yönetim Sistemi (Horse Farm Management)

## Proje Hakkında
Bir binicilik çiftliğinin günlük işlerini yöneten bir C# konsol uygulaması.
Çiftlikte iki tür at bulunur: derslerde kullanılan **okul atları** ve sahibi başkası olan, çiftlikte bakılan **pansiyon atları**.
Sistem atları, binicileri, ahır bölmelerini (boksları), yem hesabını, veteriner kontrollerini ve yarışma uygunluğunu takip eder.

## Modüller
- At yönetimi (ekleme, listeleme, arama, silme)
- Binici yönetimi
- Binici-at uygunluk kontrolü
- Günlük yem hesabı
- Boks (ahır bölmesi) yönetimi
- Veteriner kontrolü ve sağlık kayıtları
- Yarışma uygunluğu (atlı dayanıklılık - nabız kontrolü, engel atlama - yükseklik takibi)
- Pansiyon ücreti hesaplama
- Ders / antrenman kaydı
- Raporlar

## Kullanılan Konular
- Class (sınıf) ve nesne yönelimli programlama (OOP)
- Inheritance (kalıtım) ve abstract (soyut) sınıflar
- Polymorphism (çok biçimlilik) - virtual / override
- Interface (arayüz)
- Generic (jenerik) yapılar - Repository<T>
- Static (statik) yardımcı sınıflar
- Enum
- Exception handling (hata yönetimi) ve özel exception sınıfları
- List<T> koleksiyonları
- Constructor ile bağımlılık verme (menülere deponun verilmesi)
- readonly field'lar
- Method overloading (ReadInt / ReadInt(min, max))
- Katmanlı yapı: Menü (kullanıcıyla konuşur) → Servis (karar verir) → Depo (saklar)

## Yol Haritası
1. 🚧 Konsol uygulaması (geliştiriliyor)
2. ⏳ SQL Server + Entity Framework Core ile veritabanı bağlantısı
3. ⏳ ASP.NET Core Web API
4. ⏳ Frontend arayüzü

## Durum
🚧 Geliştirme aşamasında. Proje her gün düzenli olarak geliştirilip commit'leniyor.

- ✅ At yönetimi (ekleme, listeleme, arama, silme)
- ✅ Binici yönetimi (ekleme, listeleme, arama, silme)
- ✅ Binici-at uygunluk kontrolü (MatchingService)
- 🔜 Sıradaki adım: kalan modüller

## Nasıl Çalıştırılır
**Gereksinim:** .NET 10 SDK

1. Repoyu klonla: `git clone https://github.com/kubrayapicii/HorseFarmManagement.git`
2. Proje klasörüne gir: `cd HorseFarmManagement`
3. Çalıştır: `dotnet run`

## Geliştirme Notları
Projeyi geliştirirken her gün ne yaptığımı, ne öğrendiğimi ve nerede takıldığımı not alıyorum:
📒 [Geliştirme notlarım](NOTLAR.md)

## Geliştirici
**Kübra Yapıcı** — Backend Developer (C# / .NET), Acun Medya Akademi Backend Eğitimi

- LinkedIn: [linkedin.com/in/kubrayapici-dev](https://www.linkedin.com/in/kubrayapici-dev/)
- E-posta: hfzkubra1207@gmail.com
