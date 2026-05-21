.Net Entity Framework ile bir otomasyon projesi geliştireceksin.
Sen, .Net alanında senior full stack developer'sin.


##Veri tabanı tarafı:
###Veri tabanı olarak Microsoft SQL Server Kullanacaksın, aşağıda
veri tabanının connection string bilgisi yer almaktadır.

<connectionStrings>
  <add name="CustomerDbContext" 
       connectionString="Data Source=DESKTOP-PRC22H3\SQLEXPRESS;Initial Catalog=Otomasyon_Ybs2b;Integrated Security=True" 
       providerName="System.Data.SqlClient" />
</connectionStrings>

Bu bağlantıyı, Visual studio'da yer alan app.config içerisine
tanımladıktan sonra. Sana görselde verdiğim ve ilişkisel veri tabanı
yönetimiyle birbirine bağlı 4 tabloyu bir class (Model) olarak
C# tarafına aktaracaksın.
Daha sonra, Her bir tablo için CRUD işlemlerini yerine getirmek amacıyla
DbContext class'ı oluşturacaksın. Hem model hem de dbcontext isimleri
için mantıklı isimlendirme kullan. Tabloların ilişkilerini doğru
bir şekilde yansıt.

Ayrıca, Product ve Customer tablolarının buluştuğu CustomerProduct
tablosu (modeli) için DbContext sınıfında CRUD işlemlerinin yanı sıra
en çok satın alınan ürünleri, en çok ürün satın alan müşteriyi 
ve en fazla harcama yapan müşteriyi 3 adet RadioButton'a bağla.
Bu RadioButton'lardan herhangi birine tıklandığında, senden
yukarıda istediğim bilgiler gelsin (her bir bilgi için bir radiobutton
kullanacaksın)

##Windows Form Tarafı:
###Her bir model için bir tane form tasarlayacaksın.
Bu formların her birinde aşağıda verdiğim bileşenler (tools)
yer almalıdır!
1 adet datagridview, ekleme, silme, güncelleme ve listeleme işlemleri
için 4 adet button, ekleme ve güncelleme işlemi için veri girişi 
sağlayan textbox'lar. Ekleme ve güncelleme için veri girişi sağlarken
her bir tablonun kaç adet sütunu varsa o kadar textbox ekle.
Bir de, CustomerProduct modeli için form oluşturduğunda yukarıdakilerin
her biri yine bu formda yer alacak ama sana bahsettiğim 3 özellik
için 3 tane radiobutton'u sadece bu form'a ekle.
Her bir formda ana form'a gidiş olsun. Ana form, program ilk 
çalıştığında kullanıcının karşısına gelen ve bir başlık (LABEL)
bilgisine sahip olan form olacak. 4 tane form'a yönlendirmek için
bu form üzerinde 4 adet button yer alacak ve button'ların text bilgisinde
form'un adı yazıyor olacak.

##CI/CD Süreci:
###Github üzerinde https://github.com/furkanatlan/My_Automation_Project_Example_with_EF 
adresinde bu proje için bir repo oluşturdum. Tüm modelleri, tüm 
modeller için tüm dbcontext sınıflarını oluşturduktan sonra commit at.
Her bir form'u bitirdikten sonra commit at.

