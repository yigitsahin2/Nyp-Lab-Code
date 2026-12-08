# Lab-Code
Hafta 2
Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?

Cihaz sınıfı, bütün cihazların ortak özelliklerini (Kimlik, Ad, AcikMi) taşıyan soyut (abstract) bir üst sınıfa dönüştürüldü. Artık doğrudan Cihaz nesnesi oluşturulamıyor. Cihazın türü sınıfın kendisinden anlaşıldığı için ayrı tutulan Tur bilgisi kaldırıldı.

Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?

Her cihazın kendine özgü verisi ve davranışı var: lambanın parlaklığı, klimanın hedef sıcaklığı bulunuyor, güvenlik sistemi ise yalnızca açılıp kapatılıyor. Ortak özellikler üst sınıfta tutuldu; her alt sınıf açma, kapatma ve bilgi gösterme davranışını kendisi tanımladı.

IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?

Yalnızca bu iki cihazın değiştirilebilen bir ayar değeri var. Güvenlik sisteminde ayarlanacak bir değer olmadığı için bu arayüzü uygulamıyor.


Hafta 3: Bildirim Sistemi
CihazYoneticisi neden oluşturuldu?

Hafta 2'de Program sınıfı hem menüyü hem de cihaz işlemlerini yönetiyordu. Cihaz listesi ve cihaz işlemleri CihazYoneticisi sınıfına taşındı. Böylece Program menü ve kullanıcı girişiyle, CihazYoneticisi ise cihazlarla ilgilenir. Kod daha okunabilir olur ve bakımı kolaylaşır.

CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?

CihazYoneticisi yalnızca IBildirimServisi arayüzünü bilir. İleride SMS gibi başka bir yöntem eklendiğinde yeni bir sınıf yazmak yeterlidir; CihazYoneticisi değişmez.

Bildirim servisi neden constructor üzerinden verilmektedir?

Hangi servisin kullanılacağına sınıfın dışında karar verilir (constructor injection). Bu sayede servis kolayca değiştirilebilir, testte sahte bir servis verilebilir ve sınıfın neye ihtiyaç duyduğu açıkça görülür.

Kullanılan SOLID prensipleri ve kullanım amaçları
Prensip	Projedeki kullanımı	Amacı
S - Tek Sorumluluk	Menü Program, cihaz yönetimi CihazYoneticisi, bildirim KonsolBildirimServisi içindedir.	Her sınıfın tek bir işi ve değişme nedeni olması
O - Açık/Kapalı	Yeni bir bildirim yöntemi, CihazYoneticisi değiştirilmeden eklenebilir.	Mevcut kodu bozmadan sistemi genişletmek
L - Liskov Yerine Geçme	Lamba, Klima ve GuvenlikSistemi, Cihaz beklenen her yerde kullanılabilir.	Alt sınıfların temel sınıfın davranışını bozmaması
I - Arayüz Ayrımı	Yalnızca Lamba ve Klima, IAyarlanabilir arayüzünü uygular.	Sınıfları kullanmadıkları metotlara zorlamamak
D - Bağımlılığın Tersine Çevrilmesi	CihazYoneticisi somut sınıfa değil IBildirimServisi arayüzüne bağlıdır.	Sınıflar arasındaki sıkı bağımlılığı azaltmak
