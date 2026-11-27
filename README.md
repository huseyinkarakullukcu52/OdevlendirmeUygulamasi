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
#chatgpt-mermaid-_r_126_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_126_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_126_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_126_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_126_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_126_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_126_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_126_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_126_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_126_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_126_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_126_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_126_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_126_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_126_ p{margin:0;}#chatgpt-mermaid-_r_126_ .label{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_126_ .cluster-label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_126_ .cluster-label span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_126_ .cluster-label span p{background-color:transparent;}#chatgpt-mermaid-_r_126_ .label text,#chatgpt-mermaid-_r_126_ span{fill:rgb(237, 237, 237);color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_126_ .node rect,#chatgpt-mermaid-_r_126_ .node circle,#chatgpt-mermaid-_r_126_ .node ellipse,#chatgpt-mermaid-_r_126_ .node polygon,#chatgpt-mermaid-_r_126_ .node path{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_126_ .rough-node .label text,#chatgpt-mermaid-_r_126_ .node .label text,#chatgpt-mermaid-_r_126_ .image-shape .label,#chatgpt-mermaid-_r_126_ .icon-shape .label{text-anchor:middle;}#chatgpt-mermaid-_r_126_ .node .katex path{fill:#000;stroke:#000;stroke-width:1px;}#chatgpt-mermaid-_r_126_ .rough-node .label,#chatgpt-mermaid-_r_126_ .node .label,#chatgpt-mermaid-_r_126_ .image-shape .label,#chatgpt-mermaid-_r_126_ .icon-shape .label{text-align:center;}#chatgpt-mermaid-_r_126_ .node.clickable{cursor:pointer;}#chatgpt-mermaid-_r_126_ .root .anchor path{fill:rgb(175, 175, 175)!important;stroke-width:0;stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_126_ .arrowheadPath{fill:rgb(175, 175, 175);}#chatgpt-mermaid-_r_126_ .edgePath .path{stroke:rgb(175, 175, 175);stroke-width:1px;}#chatgpt-mermaid-_r_126_ .flowchart-link{stroke:rgb(175, 175, 175);fill:none;}#chatgpt-mermaid-_r_126_ .edgeLabel{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_126_ .edgeLabel p{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_126_ .edgeLabel rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_126_ .labelBkg{background-color:rgba(0, 0, 0, 0.5);}#chatgpt-mermaid-_r_126_ .cluster rect{fill:rgb(48, 48, 48);stroke:rgba(255, 255, 255, 0.15);stroke-width:1px;}#chatgpt-mermaid-_r_126_ .cluster text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_126_ .cluster span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_126_ div.mermaidTooltip{position:absolute;text-align:center;max-width:200px;padding:2px;font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:12px;background:rgb(48, 48, 48);border:1px solid rgba(255, 255, 255, 0.15);border-radius:2px;pointer-events:none;z-index:100;}#chatgpt-mermaid-_r_126_ .flowchartTitleText{text-anchor:middle;font-size:18px;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_126_ rect.text{fill:none;stroke-width:0;}#chatgpt-mermaid-_r_126_ .icon-shape,#chatgpt-mermaid-_r_126_ .image-shape{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_126_ .icon-shape p,#chatgpt-mermaid-_r_126_ .image-shape p{background-color:rgb(0, 0, 0);padding:2px;}#chatgpt-mermaid-_r_126_ .icon-shape .label rect,#chatgpt-mermaid-_r_126_ .image-shape .label rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_126_ .label-icon{display:inline-block;height:1em;overflow:visible;vertical-align:-0.125em;}#chatgpt-mermaid-_r_126_ .node .label-icon path{fill:currentColor;stroke:revert;stroke-width:revert;}#chatgpt-mermaid-_r_126_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_126_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_126_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_126_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_126_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_126_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_126_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_126_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_126_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_126_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_126_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_126_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_126_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_126_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_126_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_126_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_126_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_126_ .node text{font-size:14px;font-weight:600;letter-spacing:normal;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_126_ .edgeLabels text{font-size:13px;font-weight:600;letter-spacing:-0.08px;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_126_ .node tspan[font-weight="normal"],#chatgpt-mermaid-_r_126_ .edgeLabels tspan[font-weight="normal"]{font-weight:600;}#chatgpt-mermaid-_r_126_ .edgeLabel .label rect{opacity:1;rx:13px;ry:13px;fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-width:1px;}#chatgpt-mermaid-_r_126_ .node rect,#chatgpt-mermaid-_r_126_ .node circle,#chatgpt-mermaid-_r_126_ .node ellipse,#chatgpt-mermaid-_r_126_ .node polygon,#chatgpt-mermaid-_r_126_ .node path{fill:rgb(0, 40, 77);stroke:rgba(255, 255, 255, 0.1);stroke-width:1px;}#chatgpt-mermaid-_r_126_ .node rect{rx:16px;ry:16px;}#chatgpt-mermaid-_r_126_ .mermaid-decision .label-container{fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-dasharray:2,2;}#chatgpt-mermaid-_r_126_ .edgePaths .flowchart-link{stroke:rgb(175, 175, 175);stroke-width:1px;stroke-linecap:round;stroke-linejoin:round;}#chatgpt-mermaid-_r_126_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_126_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}YöneticiÖğretmen ve ÖğrenciOluştururDersleri OluştururSınıfları OluştururÖğretmenleri Derslere AtarÖğrencileri Sınıflara AtarÖğretmen Ödev OluştururSınıfa Ödev AtanırÖğrenciler Ödevi GörürÖğrenci Durumunu İşaretlerÖğrenci Açıklama YazabilirÖğretmen Ödev DurumlarınıTakip Eder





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
#chatgpt-mermaid-_r_128_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_128_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_128_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_128_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_128_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_128_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_128_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_128_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_128_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_128_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_128_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_128_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_128_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_128_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_128_ p{margin:0;}#chatgpt-mermaid-_r_128_ .entityBox{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_128_ .relationshipLabelBox{fill:rgb(48, 48, 48);opacity:0.7;background-color:rgb(48, 48, 48);}#chatgpt-mermaid-_r_128_ .relationshipLabelBox rect{opacity:0.5;}#chatgpt-mermaid-_r_128_ .labelBkg{background-color:rgba(48, 48, 48, 0.5);}#chatgpt-mermaid-_r_128_ .edgeLabel{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_128_ .edgeLabel .label rect{fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_128_ .edgeLabel .label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_128_ .edgeLabel .label{fill:rgb(31, 78, 148);font-size:14px;}#chatgpt-mermaid-_r_128_ .label{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_128_ .edge-pattern-dashed{stroke-dasharray:8,8;}#chatgpt-mermaid-_r_128_ .node rect,#chatgpt-mermaid-_r_128_ .node circle,#chatgpt-mermaid-_r_128_ .node ellipse,#chatgpt-mermaid-_r_128_ .node polygon{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_128_ .relationshipLine{stroke:rgb(175, 175, 175);stroke-width:1px;fill:none;}#chatgpt-mermaid-_r_128_ .marker{fill:none!important;stroke:rgb(175, 175, 175)!important;stroke-width:1;}#chatgpt-mermaid-_r_128_ [data-look=neo].labelBkg{background-color:rgba(48, 48, 48, 0.5);}#chatgpt-mermaid-_r_128_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_128_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_128_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_128_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_128_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_128_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_128_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_128_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_128_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_128_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_128_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_128_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_128_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_128_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_128_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_128_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_128_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_128_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}APPLICATIONUSERHOMEWORKCLASSROOMCOURSETEACHERCOURSEHOMEWORKASSIGNMENTcreatescontainsreceivesincludesteachesassigneddistributestracks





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
#chatgpt-mermaid-_r_12i_{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;fill:rgb(237, 237, 237);}@keyframes edge-animation-frame{from{stroke-dashoffset:0;}}@keyframes dash{to{stroke-dashoffset:0;}}#chatgpt-mermaid-_r_12i_ .edge-animation-slow{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 50s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_12i_ .edge-animation-fast{stroke-dasharray:9,5!important;stroke-dashoffset:900;animation:dash 20s linear infinite;stroke-linecap:round;}#chatgpt-mermaid-_r_12i_ .error-icon{fill:rgb(48, 48, 48);}#chatgpt-mermaid-_r_12i_ .error-text{fill:rgb(237, 237, 237);stroke:rgb(237, 237, 237);}#chatgpt-mermaid-_r_12i_ .edge-thickness-normal{stroke-width:1px;}#chatgpt-mermaid-_r_12i_ .edge-thickness-thick{stroke-width:3.5px;}#chatgpt-mermaid-_r_12i_ .edge-pattern-solid{stroke-dasharray:0;}#chatgpt-mermaid-_r_12i_ .edge-thickness-invisible{stroke-width:0;fill:none;}#chatgpt-mermaid-_r_12i_ .edge-pattern-dashed{stroke-dasharray:3;}#chatgpt-mermaid-_r_12i_ .edge-pattern-dotted{stroke-dasharray:2;}#chatgpt-mermaid-_r_12i_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_12i_ .marker.cross{stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_12i_ svg{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:16px;}#chatgpt-mermaid-_r_12i_ p{margin:0;}#chatgpt-mermaid-_r_12i_ .label{font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_12i_ .cluster-label text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_12i_ .cluster-label span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_12i_ .cluster-label span p{background-color:transparent;}#chatgpt-mermaid-_r_12i_ .label text,#chatgpt-mermaid-_r_12i_ span{fill:rgb(237, 237, 237);color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_12i_ .node rect,#chatgpt-mermaid-_r_12i_ .node circle,#chatgpt-mermaid-_r_12i_ .node ellipse,#chatgpt-mermaid-_r_12i_ .node polygon,#chatgpt-mermaid-_r_12i_ .node path{fill:rgb(9, 23, 44);stroke:rgb(31, 78, 148);stroke-width:1px;}#chatgpt-mermaid-_r_12i_ .rough-node .label text,#chatgpt-mermaid-_r_12i_ .node .label text,#chatgpt-mermaid-_r_12i_ .image-shape .label,#chatgpt-mermaid-_r_12i_ .icon-shape .label{text-anchor:middle;}#chatgpt-mermaid-_r_12i_ .node .katex path{fill:#000;stroke:#000;stroke-width:1px;}#chatgpt-mermaid-_r_12i_ .rough-node .label,#chatgpt-mermaid-_r_12i_ .node .label,#chatgpt-mermaid-_r_12i_ .image-shape .label,#chatgpt-mermaid-_r_12i_ .icon-shape .label{text-align:center;}#chatgpt-mermaid-_r_12i_ .node.clickable{cursor:pointer;}#chatgpt-mermaid-_r_12i_ .root .anchor path{fill:rgb(175, 175, 175)!important;stroke-width:0;stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_12i_ .arrowheadPath{fill:rgb(175, 175, 175);}#chatgpt-mermaid-_r_12i_ .edgePath .path{stroke:rgb(175, 175, 175);stroke-width:1px;}#chatgpt-mermaid-_r_12i_ .flowchart-link{stroke:rgb(175, 175, 175);fill:none;}#chatgpt-mermaid-_r_12i_ .edgeLabel{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_12i_ .edgeLabel p{background-color:rgb(0, 0, 0);}#chatgpt-mermaid-_r_12i_ .edgeLabel rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_12i_ .labelBkg{background-color:rgba(0, 0, 0, 0.5);}#chatgpt-mermaid-_r_12i_ .cluster rect{fill:rgb(48, 48, 48);stroke:rgba(255, 255, 255, 0.15);stroke-width:1px;}#chatgpt-mermaid-_r_12i_ .cluster text{fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_12i_ .cluster span{color:rgb(237, 237, 237);}#chatgpt-mermaid-_r_12i_ div.mermaidTooltip{position:absolute;text-align:center;max-width:200px;padding:2px;font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";font-size:12px;background:rgb(48, 48, 48);border:1px solid rgba(255, 255, 255, 0.15);border-radius:2px;pointer-events:none;z-index:100;}#chatgpt-mermaid-_r_12i_ .flowchartTitleText{text-anchor:middle;font-size:18px;fill:rgb(237, 237, 237);}#chatgpt-mermaid-_r_12i_ rect.text{fill:none;stroke-width:0;}#chatgpt-mermaid-_r_12i_ .icon-shape,#chatgpt-mermaid-_r_12i_ .image-shape{background-color:rgb(0, 0, 0);text-align:center;}#chatgpt-mermaid-_r_12i_ .icon-shape p,#chatgpt-mermaid-_r_12i_ .image-shape p{background-color:rgb(0, 0, 0);padding:2px;}#chatgpt-mermaid-_r_12i_ .icon-shape .label rect,#chatgpt-mermaid-_r_12i_ .image-shape .label rect{opacity:0.5;background-color:rgb(0, 0, 0);fill:rgb(0, 0, 0);}#chatgpt-mermaid-_r_12i_ .label-icon{display:inline-block;height:1em;overflow:visible;vertical-align:-0.125em;}#chatgpt-mermaid-_r_12i_ .node .label-icon path{fill:currentColor;stroke:revert;stroke-width:revert;}#chatgpt-mermaid-_r_12i_ .node .neo-node{stroke:rgb(31, 78, 148);}#chatgpt-mermaid-_r_12i_ [data-look="neo"].node rect,#chatgpt-mermaid-_r_12i_ [data-look="neo"].cluster rect,#chatgpt-mermaid-_r_12i_ [data-look="neo"].node polygon{stroke:url(#chatgpt-mermaid-_r_12i_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_12i_ [data-look="neo"].swimlane.cluster rect{filter:none;}#chatgpt-mermaid-_r_12i_ [data-look="neo"].node path{stroke:url(#chatgpt-mermaid-_r_12i_-gradient);stroke-width:1px;}#chatgpt-mermaid-_r_12i_ [data-look="neo"].node .outer-path{filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_12i_ [data-look="neo"].node .neo-line path{stroke:rgb(31, 78, 148);filter:none;}#chatgpt-mermaid-_r_12i_ [data-look="neo"].node circle{stroke:url(#chatgpt-mermaid-_r_12i_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_12i_ [data-look="neo"].node circle .state-start{fill:#000000;}#chatgpt-mermaid-_r_12i_ [data-look="neo"].icon-shape .icon{fill:url(#chatgpt-mermaid-_r_12i_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_12i_ [data-look="neo"].icon-shape .icon-neo path{stroke:url(#chatgpt-mermaid-_r_12i_-gradient);filter:drop-shadow( 1px 2px 2px rgba(185,185,185,1));}#chatgpt-mermaid-_r_12i_ .node text{font-size:14px;font-weight:600;letter-spacing:normal;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_12i_ .edgeLabels text{font-size:13px;font-weight:600;letter-spacing:-0.08px;fill:rgb(153, 206, 255);}#chatgpt-mermaid-_r_12i_ .node tspan[font-weight="normal"],#chatgpt-mermaid-_r_12i_ .edgeLabels tspan[font-weight="normal"]{font-weight:600;}#chatgpt-mermaid-_r_12i_ .edgeLabel .label rect{opacity:1;rx:13px;ry:13px;fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-width:1px;}#chatgpt-mermaid-_r_12i_ .node rect,#chatgpt-mermaid-_r_12i_ .node circle,#chatgpt-mermaid-_r_12i_ .node ellipse,#chatgpt-mermaid-_r_12i_ .node polygon,#chatgpt-mermaid-_r_12i_ .node path{fill:rgb(0, 40, 77);stroke:rgba(255, 255, 255, 0.1);stroke-width:1px;}#chatgpt-mermaid-_r_12i_ .node rect{rx:16px;ry:16px;}#chatgpt-mermaid-_r_12i_ .mermaid-decision .label-container{fill:rgb(0, 14, 26);stroke:rgb(26, 62, 95);stroke-dasharray:2,2;}#chatgpt-mermaid-_r_12i_ .edgePaths .flowchart-link{stroke:rgb(175, 175, 175);stroke-width:1px;stroke-linecap:round;stroke-linejoin:round;}#chatgpt-mermaid-_r_12i_ .marker{fill:rgb(175, 175, 175);stroke:rgb(175, 175, 175);}#chatgpt-mermaid-_r_12i_ :root{--mermaid-font-family:-apple-system-body,ui-sans-serif,-apple-system,system-ui,"Segoe UI",Helvetica,"Apple Color Emoji",Arial,sans-serif,"Segoe UI Emoji","Segoe UI Symbol";}Öğretmen Ödev OluştururClassroomId SeçilirSınıftaki Öğrenciler BulunurHer Öğrenci İçinHomeworkAssignmentOluşturulurÖdev Öğrenci PanelindeGörünür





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
