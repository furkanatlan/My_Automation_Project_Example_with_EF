<div align="center">

# 💎 My Automation Project Example with EF

### 🛒 Jewelry Store Automation | C# Windows Forms | Entity Framework | SQL Server

Takı, kolye, yüzük, bileklik, küpe ve benzeri kadın/erkek aksesuar ürünlerinin; kategori, ürün, müşteri ve müşteri-ürün ilişkileri üzerinden yönetildiği **C# Windows Forms tabanlı otomasyon projesi**.

<br/>

![C#](https://img.shields.io/badge/C%23-Windows%20Forms-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-Framework-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-ORM-68217A?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-IDE-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)
![GitHub](https://img.shields.io/badge/GitHub-Repository-181717?style=for-the-badge&logo=github&logoColor=white)

</div>

---

## 📌 Proje Hakkında

Bu proje, **nesnesel tasarım**, **ilişkisel veri tabanı modelleme**, **Entity Framework ORM kullanımı** ve **Windows Forms arayüz geliştirme** konularını bir araya getiren örnek bir otomasyon uygulamasıdır.

Uygulama temel olarak bir takı mağazasındaki ürünleri, müşterileri, ürün kategorilerini ve müşterilerin satın aldığı ürünleri yönetmek için geliştirilmiştir. Projede takı ürünleri örnek olarak **kolye, yüzük, bileklik, küpe, saat ve aksesuar** gibi ürünlerden oluşabilir.

---

## 🎯 Projenin Amacı

Bu otomasyon projesinin temel amacı; SQL Server üzerinde oluşturulan ilişkisel tabloları C# tarafında model sınıflarıyla temsil etmek, Entity Framework aracılığıyla veritabanı işlemlerini yönetmek ve kullanıcı dostu Windows Forms ekranları üzerinden CRUD işlemlerini gerçekleştirmektir.

Projede ayrıca `CustomerProduct` ara tablosu üzerinden satış/alışveriş ilişkileri analiz edilerek:

- 🏆 En çok satın alınan ürün,
- 👤 En çok ürün satın alan müşteri,
- 💰 En fazla harcama yapan müşteri

bilgileri RadioButton kontrolleri aracılığıyla kullanıcıya gösterilir.

---

## 🖼️ Veri Tabanı Görseli

Aşağıdaki görsel, projede kullanılan 4 temel veri tabanı tablosunu göstermektedir:

<p align="center">
  <img src="assets/database-schema.png" alt="Database Schema" width="850"/>
</p>

---

## 🧩 Kullanılan Teknolojiler

| İkon | Teknoloji | Açıklama |
|---|---|---|
| 🟪 | **C#** | Uygulama geliştirme dili |
| 🪟 | **Windows Forms** | Masaüstü kullanıcı arayüzü geliştirme teknolojisi |
| 🧱 | **.NET Framework** | Projenin çalışma altyapısı |
| 🔗 | **Entity Framework** | ORM yapısı ile veri tabanı işlemleri |
| 🗄️ | **Microsoft SQL Server** | İlişkisel veri tabanı yönetim sistemi |
| 🧰 | **Visual Studio** | Geliştirme ortamı |
| 🧬 | **Git & GitHub** | Versiyon kontrolü ve kaynak kod yönetimi |

---

## 🗃️ Veri Tabanı Tasarımı

Projede 4 ana tablo bulunmaktadır:

### 📦 Product Tablosu

Ürün bilgilerinin tutulduğu tablodur. Takı mağazasındaki kolye, yüzük, bileklik gibi ürünler bu tablo üzerinden yönetilir.

| Alan Adı | Veri Tipi | Açıklama |
|---|---:|---|
| `Product_Id` | `int` | Ürün benzersiz kimliği |
| `Product_Name` | `nvarchar(50)` | Ürün adı |
| `Product_Price` | `decimal(18,0)` | Ürün fiyatı |
| `Category_Id` | `int` | Ürünün bağlı olduğu kategori |

---

### 👤 Customer Tablosu

Müşteri bilgilerinin tutulduğu tablodur.

| Alan Adı | Veri Tipi | Açıklama |
|---|---:|---|
| `Customer_Id` | `int` | Müşteri benzersiz kimliği |
| `Customer_Name` | `nvarchar(50)` | Müşteri adı |
| `Customer_Surname` | `nvarchar(50)` | Müşteri soyadı |
| `Customer_Email` | `nvarchar(50)` | Müşteri e-posta adresi |
| `Customer_Telephone` | `nvarchar(50)` | Müşteri telefon numarası |

---

### 🏷️ Category Tablosu

Ürün kategorilerinin tutulduğu tablodur.

| Alan Adı | Veri Tipi | Açıklama |
|---|---:|---|
| `Category_Id` | `int` | Kategori benzersiz kimliği |
| `Category_Name` | `nvarchar(50)` | Kategori adı |

Örnek kategori adları:

```text
Kolye
Yüzük
Bileklik
Küpe
Saat
Erkek Aksesuar
Kadın Aksesuar
```

---

### 🧾 CustomerProduct Tablosu

Müşteri ile ürün arasındaki satın alma ilişkisini temsil eden ara tablodur. Bu tablo sayesinde hangi müşterinin hangi ürünü satın aldığı takip edilir.

| Alan Adı | Veri Tipi | Açıklama |
|---|---:|---|
| `CusPro_Id` | `int` | Satın alma kaydı benzersiz kimliği |
| `Customer_Id` | `int` | Satın alan müşteri |
| `Product_Id` | `int` | Satın alınan ürün |

---

## 🔗 Tablo İlişkileri

Projede kullanılan ilişkisel yapı aşağıdaki gibidir:

```mermaid
erDiagram
    Category ||--o{ Product : contains
    Customer ||--o{ CustomerProduct : buys
    Product ||--o{ CustomerProduct : purchased_as

    Category {
        int Category_Id PK
        nvarchar Category_Name
    }

    Product {
        int Product_Id PK
        nvarchar Product_Name
        decimal Product_Price
        int Category_Id FK
    }

    Customer {
        int Customer_Id PK
        nvarchar Customer_Name
        nvarchar Customer_Surname
        nvarchar Customer_Email
        nvarchar Customer_Telephone
    }

    CustomerProduct {
        int CusPro_Id PK
        int Customer_Id FK
        int Product_Id FK
    }
```

### İlişki Açıklamaları

| İlişki | Açıklama |
|---|---|
| 🏷️ `Category` → `Product` | Bir kategoriye birden fazla ürün bağlı olabilir. |
| 👤 `Customer` → `CustomerProduct` | Bir müşteri birden fazla ürün satın alabilir. |
| 📦 `Product` → `CustomerProduct` | Bir ürün birden fazla müşteri tarafından satın alınabilir. |
| 🔁 `CustomerProduct` | `Customer` ve `Product` tablolarını birbirine bağlayan ara tablodur. |

---

## 🧠 Nesnesel Tasarım Yapısı

Veri tabanındaki tablolar C# tarafında model sınıflarıyla temsil edilir.

```text
Models/
├── Category.cs
├── Product.cs
├── Customer.cs
└── CustomerProduct.cs
```

Önerilen model ilişkileri:

```csharp
public class Category
{
    public int Category_Id { get; set; }
    public string Category_Name { get; set; }

    public virtual ICollection<Product> Products { get; set; }
}
```

```csharp
public class Product
{
    public int Product_Id { get; set; }
    public string Product_Name { get; set; }
    public decimal Product_Price { get; set; }
    public int Category_Id { get; set; }

    public virtual Category Category { get; set; }
    public virtual ICollection<CustomerProduct> CustomerProducts { get; set; }
}
```

```csharp
public class Customer
{
    public int Customer_Id { get; set; }
    public string Customer_Name { get; set; }
    public string Customer_Surname { get; set; }
    public string Customer_Email { get; set; }
    public string Customer_Telephone { get; set; }

    public virtual ICollection<CustomerProduct> CustomerProducts { get; set; }
}
```

```csharp
public class CustomerProduct
{
    public int CusPro_Id { get; set; }
    public int Customer_Id { get; set; }
    public int Product_Id { get; set; }

    public virtual Customer Customer { get; set; }
    public virtual Product Product { get; set; }
}
```

---

## 🧬 Entity Framework DbContext Yapısı

Projede veri tabanı işlemleri için Entity Framework `DbContext` sınıfı kullanılır.

```csharp
public class JewelryDbContext : DbContext
{
    public JewelryDbContext() : base("name=CustomerDbContext")
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<CustomerProduct> CustomerProducts { get; set; }
}
```

---

## 🪟 Windows Forms Ekran Yapısı

Proje, 1 ana form ve 4 yönetim formundan oluşur.

```mermaid
flowchart TD
    A[🏠 Main Form] --> B[📦 Product Form]
    A --> C[👤 Customer Form]
    A --> D[🏷️ Category Form]
    A --> E[🧾 CustomerProduct Form]

    B --> B1[➕ Ekle]
    B --> B2[✏️ Güncelle]
    B --> B3[🗑️ Sil]
    B --> B4[📋 Listele]

    E --> E1[🏆 En Çok Satın Alınan Ürün]
    E --> E2[👤 En Çok Ürün Satın Alan Müşteri]
    E --> E3[💰 En Fazla Harcama Yapan Müşteri]
```

---

## 🧭 Formlar ve Görevleri

| Form | İkon | Görevi |
|---|---:|---|
| `MainForm` | 🏠 | Program açıldığında gelen ana yönlendirme ekranıdır. |
| `ProductForm` | 📦 | Ürün ekleme, silme, güncelleme ve listeleme işlemleri yapılır. |
| `CustomerForm` | 👤 | Müşteri ekleme, silme, güncelleme ve listeleme işlemleri yapılır. |
| `CategoryForm` | 🏷️ | Ürün kategorileri yönetilir. |
| `CustomerProductForm` | 🧾 | Müşteri-ürün satın alma ilişkileri ve raporlar yönetilir. |

---

## 🛠️ Formlarda Kullanılan Temel Kontroller

Her formda ortak olarak aşağıdaki kontroller bulunur:

| Kontrol | İkon | Kullanım Amacı |
|---|---:|---|
| `DataGridView` | 📊 | Kayıtları tablo halinde göstermek |
| `Button - Ekle` | ➕ | Yeni kayıt eklemek |
| `Button - Sil` | 🗑️ | Seçili kaydı silmek |
| `Button - Güncelle` | ✏️ | Seçili kaydı güncellemek |
| `Button - Listele` | 📋 | Kayıtları yeniden listelemek |
| `TextBox` | ⌨️ | Kullanıcıdan veri almak |
| `Button - Ana Forma Dön` | 🏠 | Ana menüye geri dönmek |

`CustomerProductForm` ekranında bunlara ek olarak 3 adet RadioButton bulunur.

---

## 📊 CustomerProductForm Raporlama Özellikleri

`CustomerProduct` tablosu, satış verilerinin analiz edilmesini sağlar. Bu form üzerinde bulunan 3 RadioButton ile aşağıdaki raporlar alınır.

### 🏆 1. En Çok Satın Alınan Ürün

Bu rapor, `CustomerProduct` tablosundaki kayıtları ürün bazında gruplayarak en fazla satın alınan ürünü listeler.

```csharp
var mostPurchasedProduct = context.CustomerProducts
    .GroupBy(cp => cp.Product_Id)
    .Select(g => new
    {
        ProductId = g.Key,
        Count = g.Count()
    })
    .OrderByDescending(x => x.Count)
    .FirstOrDefault();
```

---

### 👤 2. En Çok Ürün Satın Alan Müşteri

Bu rapor, hangi müşterinin en fazla ürün satın aldığını gösterir.

```csharp
var topCustomer = context.CustomerProducts
    .GroupBy(cp => cp.Customer_Id)
    .Select(g => new
    {
        CustomerId = g.Key,
        ProductCount = g.Count()
    })
    .OrderByDescending(x => x.ProductCount)
    .FirstOrDefault();
```

---

### 💰 3. En Fazla Harcama Yapan Müşteri

Bu rapor, müşterilerin satın aldığı ürün fiyatlarını toplayarak en fazla harcama yapan müşteriyi bulur.

```csharp
var highestSpender = context.CustomerProducts
    .GroupBy(cp => cp.Customer_Id)
    .Select(g => new
    {
        CustomerId = g.Key,
        TotalSpent = g.Sum(cp => cp.Product.Product_Price)
    })
    .OrderByDescending(x => x.TotalSpent)
    .FirstOrDefault();
```

---

## 🧾 CRUD İşlemleri

Projede her tablo için temel CRUD işlemleri uygulanır.

| İşlem | İkon | Açıklama |
|---|---:|---|
| Create | ➕ | Yeni kayıt ekleme |
| Read | 📋 | Kayıtları listeleme |
| Update | ✏️ | Mevcut kaydı güncelleme |
| Delete | 🗑️ | Seçili kaydı silme |

---

## ⚙️ Kurulum ve Çalıştırma

### 1️⃣ Repoyu Klonlayın

```bash
git clone https://github.com/furkanatlan/My_Automation_Project_Example_with_EF.git
```

```bash
cd My_Automation_Project_Example_with_EF
```

---

### 2️⃣ Visual Studio ile Açın

Projeyi Visual Studio üzerinden açın:

```text
My_Automation_Project_Example_with_EF.sln
```

---

### 3️⃣ SQL Server Bağlantısını Kontrol Edin

`App.config` dosyasında aşağıdaki bağlantı tanımının yer aldığından emin olun:

```xml
<connectionStrings>
  <add name="CustomerDbContext"
       connectionString="Data Source=DESKTOP-PRC22H3\SQLEXPRESS;Initial Catalog=Otomasyon_Ybs2b;Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

> ⚠️ Farklı bir bilgisayarda çalıştırırken `Data Source` değerini kendi SQL Server instance adınıza göre güncelleyin.

---

### 4️⃣ NuGet Paketlerini Yükleyin

Visual Studio içerisinde:

```text
Tools → NuGet Package Manager → Manage NuGet Packages for Solution
```

Gerekirse Package Manager Console üzerinden:

```powershell
Update-Package -reinstall
```

---

### 5️⃣ Veri Tabanını Hazırlayın

SQL Server üzerinde aşağıdaki veri tabanının mevcut olduğundan emin olun:

```sql
CREATE DATABASE Otomasyon_Ybs2b;
```

Tabloları SQL Server Management Studio üzerinden oluşturduktan sonra proje çalıştırılabilir.

---

### 6️⃣ Projeyi Çalıştırın

Visual Studio üzerinden:

```text
Start / F5
```

---

## 📁 Önerilen Proje Klasör Yapısı

```text
My_Automation_Project_Example_with_EF/
│
├── Models/
│   ├── Category.cs
│   ├── Product.cs
│   ├── Customer.cs
│   └── CustomerProduct.cs
│
├── Data/
│   └── JewelryDbContext.cs
│
├── Forms/
│   ├── MainForm.cs
│   ├── ProductForm.cs
│   ├── CustomerForm.cs
│   ├── CategoryForm.cs
│   └── CustomerProductForm.cs
│
├── assets/
│   └── database-schema.png
│
├── App.config
├── README.md
└── My_Automation_Project_Example_with_EF.sln
```

---

## 🎨 Arayüz Tasarım Önerileri

| Bölüm | Öneri |
|---|---|
| 🏠 Ana Form | Proje başlığı üstte büyük bir Label olarak yer almalıdır. |
| 🔘 Menü Butonları | Product, Customer, Category ve CustomerProduct formlarına yönlendirmelidir. |
| 📊 DataGridView | Formun merkezinde geniş bir alan kaplamalıdır. |
| ⌨️ TextBox Alanları | Sol veya üst bölümde düzenli şekilde konumlandırılmalıdır. |
| ➕ CRUD Butonları | Aynı hizada ve ikon mantığına uygun sırada bulunmalıdır. |
| 🧾 Rapor RadioButtonları | Yalnızca CustomerProduct formunda yer almalıdır. |

Önerilen buton ikon mantığı:

```text
➕ Ekle
✏️ Güncelle
🗑️ Sil
📋 Listele
🏠 Ana Forma Dön
```

---

## 📸 Ekran Görüntüsü Alanı

Projeye ait ekran görüntüleri eklendiğinde aşağıdaki yapı kullanılabilir:

```text
assets/
├── database-schema.png
├── main-form.png
├── product-form.png
├── customer-form.png
├── category-form.png
└── customer-product-form.png
```

README içinde görsel göstermek için örnek kullanım:

```markdown
![Main Form](assets/main-form.png)
```

---

## 🔄 Git ve Commit Süreci

Bu proje için önerilen commit akışı aşağıdaki gibidir:

| Aşama | Commit Mesajı |
|---|---|
| 🧱 Model sınıfları oluşturulduktan sonra | `Add entity models and relationships` |
| 🧬 DbContext oluşturulduktan sonra | `Add Entity Framework DbContext` |
| 🏠 Ana form tamamlandıktan sonra | `Add main navigation form` |
| 📦 Product form tamamlandıktan sonra | `Add product CRUD form` |
| 👤 Customer form tamamlandıktan sonra | `Add customer CRUD form` |
| 🏷️ Category form tamamlandıktan sonra | `Add category CRUD form` |
| 🧾 CustomerProduct form tamamlandıktan sonra | `Add customer product CRUD and reports form` |
| 📘 README tamamlandıktan sonra | `Update project README documentation` |

---

## 🚀 Öne Çıkan Özellikler

- ✅ C# Windows Forms ile masaüstü otomasyon geliştirme
- ✅ Entity Framework ile veritabanı bağlantısı
- ✅ SQL Server üzerinde ilişkisel veri tabanı tasarımı
- ✅ Product, Customer, Category ve CustomerProduct tabloları
- ✅ Her tablo için CRUD işlemleri
- ✅ DataGridView ile kayıt listeleme
- ✅ RadioButton ile raporlama mantığı
- ✅ Nesnesel modelleme ve tablo ilişkilerinin C# sınıflarına aktarılması
- ✅ Takı/aksesuar mağazası senaryosuna uygun veri yapısı

---

## 🧪 Örnek Senaryo

Bir müşteri mağazadan bir yüzük ve bir kolye satın aldığında süreç şu şekilde ilerler:

```mermaid
sequenceDiagram
    participant C as 👤 Customer
    participant F as 🪟 Windows Form
    participant EF as 🔗 Entity Framework
    participant DB as 🗄️ SQL Server

    C->>F: Ürün satın alma bilgisi girilir
    F->>EF: CustomerProduct kaydı oluşturulur
    EF->>DB: Kayıt veritabanına eklenir
    DB-->>EF: İşlem sonucu döner
    EF-->>F: Liste güncellenir
    F-->>C: Satın alma kaydı görüntülenir
```

---

## 🧱 Geliştirilebilir Özellikler

İlerleyen aşamalarda projeye aşağıdaki özellikler eklenebilir:

- 🔐 Kullanıcı giriş sistemi
- 🧾 Fatura oluşturma ekranı
- 🔍 Ürün adı veya kategoriye göre arama
- 📅 Tarihe göre satış raporu
- 📈 Grafik destekli satış analizi
- 🧮 Stok takip sistemi
- 🖨️ Raporları PDF veya Excel olarak dışa aktarma
- 🎨 Modern UI tasarımı

---

## 👨‍💻 Geliştirici

<div align="center">

**Furkan ATLAN**

[![GitHub](https://img.shields.io/badge/GitHub-furkanatlan-181717?style=for-the-badge&logo=github)](https://github.com/furkanatlan)

</div>

---

## 📄 Lisans

Bu proje eğitim ve örnek otomasyon geliştirme amacıyla hazırlanmıştır. Dilerseniz proje içerisine ayrıca bir `LICENSE` dosyası ekleyerek lisans bilgisini netleştirebilirsiniz.

---

<div align="center">

### 💎 Jewelry Automation with Entity Framework

**C# • Windows Forms • Entity Framework • SQL Server**

</div>
