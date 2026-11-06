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

**Ne öğrendim:**
- Enum, sabit seçeneklerden oluşan bir listedir. Sadece tanımlanan değerler kullanılabilir.
- String yerine enum kullanınca yazım hataları program çalışmadan, derleme anında yakalanır.
- Enum değerleri arka planda sayıdır (0, 1, 2...). Bu yüzden karşılaştırılabilirler ve sıraları önemlidir.
