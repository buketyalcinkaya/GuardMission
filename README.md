GuardMission: Rol Tabanlı Erişim Kontrol (RBAC) Sistemi
GuardMission, kurumsal veri güvenliğini ve operasyonel görev yönetimini modernize etmek amacıyla geliştirilmiş, C# ve SQLite tabanlı bir erişim kontrol sistemidir. Bu proje; özellikle yüksek güvenlik gerektiren savunma sanayii ve teknoloji odaklı kurumlardaki "Yetki Hiyerarşisi" ve "Veri Güvenliği" ihtiyaçlarına profesyonel bir çözüm sunmak için tasarlanmıştır.

 **Öne Çıkan Özellikler & Kritik Noktalar
1. Rol Tabanlı Yetkilendirme (RBAC)
Sistem, kullanıcıları yalnızca bir "hesap" olarak değil, sahip oldukları kurumsal rollere göre tanımlar:

Yönetici (Admin): Personel yönetimi ve görev atama süreçlerinde tam yetki.

Mühendis / Denetçi: Sadece kendi yetki tanımları dahilindeki verileri görüntüleme ve sınırlı işlem yapabilme kabiliyeti.

2. İlişkisel Veritabanı Mimarisi
Proje, verileri birbirine bağlı (Relational) tablolar üzerinden yöneterek yüksek veri tutarlılığı sağlar:

Veri Bütünlüğü (Data Integrity): FOREIGN KEY (Yabancı Anahtar) kısıtlamaları sayesinde, veritabanı seviyesinde hatalı yetki atamaları veya sahipsiz veri girişi engellenmiştir.

Otomatik Kurulum (Seeding): Sistem ilk kez çalıştırıldığında, temel roller ve yönetici hesapları programatik olarak oluşturulur.

3. Siber Güvenlik Odaklı Geliştirme (SQL Injection Koruması)
Yazılım dünyasındaki en yaygın açıklarıdan biri olan SQL Injection'a karşı Parametreli Sorgu (Parameterized Queries) mimarisi kullanılmıştır:

Kullanıcıdan gelen girdiler doğrudan komut olarak işlenmez, sistem tarafından "güvenli veri" olarak ayrıştırılır.

Bu sayede yetkisiz erişim denemeleri (Örn: ' OR 1=1 --) tamamen etkisiz hale getirilmiştir.

**Teknik Mimari (Teknoloji Yığını)
Programlama Dili: C# (.NET Console)

Veritabanı: SQLite (Microsoft.Data.Sqlite)

Yönetim Yapısı: Oturum Tabanlı Kimlik Doğrulama ve Dinamik Menü Yönetimi

**Veritabanı Şeması
Sistem, ilişkisel yapıda 3 ana tablodan beslenmektedir:

Roles (Roller): Yetki seviyelerini tanımlar (Admin, Engineer, Auditor).

Users (Kullanıcılar): Kullanıcı bilgilerini ve rollerle olan bağlantıları saklar.

Missions (Görevler): Görev başlıklarını, operasyonel durumları ve sorumlu personel eşleşmelerini tutar.

**Kullanım Senaryosu (İş Akışı)
Kimlik Doğrulama: Kullanıcı adı ve şifre veritabanı üzerinden doğrulanır.

Yetki Tanımlama: Başarılı girişte kullanıcının rolü JOIN sorgusuyla anlık olarak tespit edilir.

Dinamik Arayüz: Kullanıcı paneli, kişinin rolüne göre şekillenir (Örn: Mühendis paneli ile Yönetici paneli farklı yetenekler sunar).

Kalıcı Kayıt: Yapılan tüm işlemler ve atanan görevler SQLite üzerinde kalıcı olarak saklanır.

**Kurulum ve Çalıştırma
Depoyu klonlayın: git clone https://github.com/kullaniciadi/GuardMission.git

Proje dizinine gidin: cd GuardMission

Bağımlılıkları geri yükleyin: dotnet restore

Projeyi çalıştırın: dotnet run

**Geliştirici Notu
Bu çalışma, bir yazılımın sadece "çalışması" değil; aynı zamanda güvenli, ölçeklenebilir ve kurumsal iş kurallarına uygun olması gerektiği felsefesiyle geliştirilmiştir. Veri yönetiminin, stratejik karar verme süreçlerindeki önemini teknik bir uygulama ile kanıtlamayı amaçlar.
