Ödevlendirme Sistemi

1.1. Yönetici
Yönetici sistemde genel yönetim işlemlerini gerçekleştirecek.
- Öğretmen ekleme
- Öğrenci ekleme
- Kullanıcı düzenleme
- Kullanıcı silme veya pasif hale getirme
- Ders oluşturma
- Dersleri öğretmenlere atama
- Sınıf oluşturma
- Öğrencileri sınıflara atama
- Sistemdeki ödevleri görüntüleme
1.2. Öğretmen
Öğretmen kendi dersleri üzerinden ödevlendirme yapacak.
- Sisteme giriş yapma
- Kendisine atanmış dersleri görüntüleme
- Ödev oluşturma
- Ödevin verileceği sınıfı seçme
- Ödev başlığı ve açıklaması girme
- Ödev başlangıç ve bitiş tarihini belirleme
- Verdiği ödevleri görüntüleme
- Ödev durumlarını takip etme
- Öğrencilerin açıklamalarını görüntüleme
1.3. Öğrenci
Öğrenci kendisine verilen ödevleri görüntüleyecek.
- Sisteme giriş yapma
- Kendisine verilen ödevleri görüntüleme
- Ödev detaylarını görüntüleme
- Ödev durumunu işaretleme
- Ödev hakkında açıklama yazma
- Tamamlanan ve tamamlanmayan ödevlerini görüntüleme
- Süresi dolmuş ödevleri görüntüleme

2. Uygulamanın çalışma senaryosu
Sistemin temel çalışma mantığı şu şekilde olacak:

Örnek kullanım
Bir öğretmen, 7-A sınıfına Matematik dersinden bir ödev verir.
- Ödev: Rasyonel Sayılar – 20 soru
- Veriliş tarihi: 26 Kasım 2026
- Son teslim tarihi: 30 Kasım 2026
7-A sınıfındaki bütün öğrenciler bu ödevi kendi panellerinde görebilir.

Öğrenci ödevini yaptığında:
- Durum: Yaptı
- Açıklama: İsteğe bağlı olarak "Soruların 5 tanesini tekrar çözdüm." gibi bir açıklama
Öğrenci ödevini yapmadığında:
- Durum: Yapmadı
- Açıklama: İsteğe bağlı
Önemli tasarım kararı: Ödev verildiği anda her öğrenci için ayrı bir ödev kayıt durumu oluşturacağız. Böylece öğretmen tek bir ödev oluşturacak, fakat sistem o sınıftaki her öğrenci için ayrı takip kaydı tutacak.

3. Proje geliştirme aşamaları
Projeyi aşağıdaki sırayla geliştirelim. Her aşama bir öncekinin üzerine kurulacak.
AŞAMA 1 — Proje altyapısı
- ASP.NET Core MVC projesi oluşturma
- .NET sürümünü belirleme
- MVC klasör yapısını tanıma
- SQL Server bağlantısı
- Entity Framework Core kurulumu
- DbContext oluşturma
- Migration işlemleri
  
  AŞAMA 2 — Veritabanı tasarımı
- Tabloların belirlenmesi
- Entity sınıflarının oluşturulması
- İlişkilerin kurulması
- Foreign Key yapıları
- MSSQL veritabanının oluşturulması
  
  AŞAMA 3 — Kullanıcı ve Identity sistemi
- ASP.NET Core Identity kurulumu
- Kullanıcı kayıt yapısı
- Login ve Logout
- Yönetici, Öğretmen ve Öğrenci rolleri
- Yetkilendirme
- Kullanıcı yönetimi
  
  AŞAMA 4 — Yönetici paneli
- Yönetici dashboard
- Öğretmen CRUD
- Öğrenci CRUD
- Sınıf CRUD
- Ders CRUD
- Öğretmen-Ders eşleştirme
- Öğrenci-Sınıf eşleştirme
  
  AŞAMA 5 — Öğretmen paneli
- Öğretmen dashboard
- Öğretmenin derslerini görüntüleme
- Sınıflarını görüntüleme
- Ödev oluşturma
- Ödev düzenleme
- Ödev silme
- Ödev listesi
  
  AŞAMA 6 — Ödev dağıtım sistemi
- Ödev oluşturulduğunda sınıf seçimi
- Sınıftaki öğrencileri bulma
- Her öğrenciye ödev takip kaydı oluşturma
- Ödevlerin öğrenci paneline aktarılması
  
  AŞAMA 7 — Öğrenci paneli
- Öğrenci dashboard
- Ödev listesi
- Ödev detayları
- Yaptı / Yapmadı işlemi
- Açıklama alanı
- Ödev geçmişi
  
  AŞAMA 8 — Ödev takip ve raporlama
- Öğretmenin ödev durumlarını görüntülemesi
- Yapan ve yapmayan öğrenciler
- Sınıf bazlı ödev raporu
- Ders bazlı rapor
- Öğrenci bazlı geçmiş
  
  AŞAMA 9 — Arayüz tasarımı
- Bootstrap
- Layout
- Dashboard tasarımları
- Menü yapıları
- Tablo tasarımları
- Formlar
- Responsive tasarım
  
  AŞAMA 10 — Kontroller ve son düzenlemeler
- Validasyon
- Yetki kontrolleri
- Tarih kontrolleri
- Hata mesajları
- Testler
- Uygulamanın yayınlanması

4. Veritabanı tasarımı
Başlangıçta gereksiz tablolar oluşturmayacağız. Basit ama ileride geliştirilebilir bir veritabanı kuracağız.
4.1. Oluşturacağımız tablolar
Tablo	Görevi
ApplicationUser	Sistemdeki kullanıcı bilgileri
Classroom	Sınıf bilgileri
Course	Ders bilgileri
TeacherCourse	Öğretmen ile ders ilişkisi
Homework	Öğretmen tarafından oluşturulan ödev
HomeworkAssignment	Ödevin her öğrenci için takip kaydı

ASP.NET Core Identity kullandığımızda ayrıca Identity'nin kendi tabloları da oluşacak. Örneğin AspNetUsers, AspNetRoles, AspNetUserRoles gibi tablolar.
4.2. ApplicationUser
Bu sınıf öğrenci, öğretmen ve yönetici kullanıcılarını temsil edecek.
Alan	Tür	Açıklama
Id	string	Identity kullanıcı ID
FirstName	string	Ad
LastName	string	Soyad
UserName	string	Kullanıcı adı
Email	string	E-posta
ClassroomId	int?	Öğrencinin sınıfı

Rol bilgisi ApplicationUser içine ayrıca Role alanı olarak eklenmek zorunda değil. Identity Role sistemi ile yönetilecek.
4.3. Classroom
Alan	Tür
Id	int
Name	string
IsActive	bool

Örnek kayıtlar:
- 5-A
- 5-B
- 6-A
- 7-A
- 8-B
4.4. Course
Alan	Tür
Id	int
Name	string
IsActive	bool

Örnek dersler:
- Matematik
- Türkçe
- Fen Bilimleri
- İngilizce
- Bilişim Teknolojileri
4.5. TeacherCourse
Öğretmenin hangi dersi verdiğini belirleyen ilişki tablosu.
Alan	Tür
Id	int
TeacherId	string
CourseId	int

Bu yapı sayesinde bir öğretmen birden fazla ders verebilir, bir ders birden fazla öğretmen tarafından verilebilir.
4.6. Homework
Öğretmenin oluşturduğu ana ödev kaydı.
Alan	Tür
Id	int
Title	string
Description	string
CreatedDate	DateTime
DueDate	DateTime
TeacherId	string
CourseId	int
ClassroomId	int

Örnek:
Alan	Değer
Title	Rasyonel Sayılar
Description	20 soru çözülecek
CreatedDate	26.11.2026
DueDate	30.11.2026
Course	Matematik
Classroom	7-A

4.7. HomeworkAssignment
Projenin en önemli tablosu bu olacak.

Her ödev için her öğrenciye ayrı bir takip kaydı oluşturulacak.
Alan	Tür	Açıklama
Id	int	Kayıt ID
HomeworkId	int	Ödev ID
StudentId	string	Öğrenci ID
IsCompleted	bool?	Yaptı / Yapmadı / Henüz bildirmedi
StudentComment	string?	Öğrenci açıklaması
StatusDate	DateTime?	Durum bildirimi tarihi

IsCompleted alanını bool yerine bool? yapmamızın nedeni:
- null → Öğrenci henüz durum bildirmedi.
- true → Öğrenci ödevini yaptı olarak işaretledi.
- false → Öğrenci ödevini yapmadı olarak işaretledi.
Bu şekilde öğretmen, ödevin henüz bildirilmeyen durumlarını da görebilir.

5. Veritabanı ilişkileri

Bu ilişkilerle sistemin ana omurgası oluşacak.
6. Uygulamanın ekranları
Yönetici paneli
Dashboard
Öğretmen12


Öğrenci240


Sınıf16


Ders18



Bu sayılar yalnızca örnek bir panel taslağını temsil eder.
Menüler:
- Dashboard
- Öğretmenler
- Öğrenciler
- Sınıflar
- Dersler
- Öğretmen Dersleri
- Ödevler
- Çıkış
Öğretmen paneli
- Dashboard
- Derslerim
- Sınıflarım
- Ödev Oluştur
- Ödevlerim
- Ödev Takibi
- Çıkış
Öğrenci paneli
- Dashboard
- Ödevlerim
- Yapılan Ödevler
- Yapılmayan Ödevler
- Ödev Geçmişim
- Çıkış

7. Ödev durumunun çalışma mantığı
Öğretmen ödev oluşturduğunda sistem şu işlemleri yapacak:


Örneğin 7-A sınıfında 25 öğrenci varsa:
- 1 adet Homework kaydı
- 25 adet HomeworkAssignment kaydı
oluşacak.

Bu yöntem sayesinde öğretmen ödevin genel bilgilerini tek bir yerden yönetirken, öğrenci durumları birbirinden bağımsız tutulacak.

8. Ödev durumlarının kuralları
İlk sürüm için aşağıdaki kuralları uygulayabiliriz:
Durum	Kural
Ödev görüntüleme	Öğrenci ödev detaylarını görüntüleyebilir.
Durum bildirimi	Öğrenci yaptı veya yapmadı şeklinde işaretleyebilir.
Açıklama	İsteğe bağlı açıklama yazabilir.
Durum güncelleme	Son teslim tarihine kadar durumunu değiştirebilir.
Süre bitimi	Son teslim tarihi geçince öğrenci durum değiştiremez.
Öğretmen görüntüleme	Öğretmen tüm öğrencilerin durumlarını görebilir.
Bildirim yapılmamış	Öğrencinin durumu boş/null olarak görünür.

Bir sonraki sürümde öğretmenin son teslim tarihi geçtikten sonra da öğrencinin durumunu düzenleyebilmesini sağlayabiliriz.

9. Projede kullanacağımız teknolojiler
Teknoloji	Kullanım
ASP.NET Core MVC	Uygulama mimarisi
C#	Programlama dili
Entity Framework Core	ORM
MSSQL	Veritabanı
ASP.NET Core Identity	Kullanıcı ve rol yönetimi
Bootstrap 5	Arayüz tasarımı
LINQ	Veri sorgulama
Razor	MVC View yapısı
Validation	Form doğrulama


10. Projenin klasör yapısı
Projeyi ilerleyen aşamalarda aşağıdaki yapıya dönüştüreceğiz:
OdevlendirmeUygulamasi
│
├── Controllers
│   ├── HomeController.cs
│   ├── AdminController.cs
│   ├── TeacherController.cs
│   ├── StudentController.cs
│   ├── ClassroomController.cs
│   ├── CourseController.cs
│   └── HomeworkController.cs
│
├── Models
│   ├── ApplicationUser.cs
│   ├── Classroom.cs
│   ├── Course.cs
│   ├── TeacherCourse.cs
│   ├── Homework.cs
│   └── HomeworkAssignment.cs
│
├── Data
│   └── ApplicationDbContext.cs
│
├── ViewModels
│   ├── HomeworkCreateViewModel.cs
│   ├── HomeworkListViewModel.cs
│   └── StudentHomeworkViewModel.cs
│
├── Views
│   ├── Admin
│   ├── Teacher
│   ├── Student
│   ├── Classroom
│   ├── Course
│   ├── Homework
│   └── Shared
│
├── wwwroot
│   ├── css
│   ├── js
│   └── lib
│
└── Program.cs


Bu yapıyı başlangıçta birebir oluşturmak zorunda değiliz. Proje ilerledikçe klasörleri ve dosyaları oluşturacağız.

11. Eğitim ve proje geliştirme sıramız
Bunu bir ders serisi gibi ilerletebiliriz.
Ders	Konu	Sonuç
1	MVC projesi oluşturma	Proje hazır
2	SQL bağlantısı	MSSQL bağlantısı
3	Entity sınıfları	Modeller hazır
4	DbContext	Veritabanı yapısı
5	Migration	Veritabanı oluşur
6	Identity kurulumu	Kullanıcı sistemi
7	Login / Logout	Giriş sistemi
8	Roller	Admin, Teacher, Student
9	Yönetici paneli	Dashboard
10	Öğretmen CRUD	Öğretmen yönetimi
11	Öğrenci CRUD	Öğrenci yönetimi
12	Sınıf CRUD	Sınıf yönetimi
13	Ders CRUD	Ders yönetimi
14	Öğretmen-Ders ilişkisi	Ders ataması
15	Öğrenci-Sınıf ilişkisi	Sınıf ataması
16	Ödev oluşturma	Teacher paneli
17	Ödev dağıtımı	Öğrenci kayıtları
18	Öğrenci ödev ekranı	Student paneli
19	Ödev durum bildirimi	Yaptı / Yapmadı
20	Ödev açıklaması	Açıklama sistemi
21	Ödev raporları	Teacher raporu
22	Dashboard	İstatistikler
23	Validasyon	Hata kontrolleri
24	Arayüz düzenleme	Bootstrap
25	Test ve yayınlama	Tamamlanan uygulama
