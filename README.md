# 📦 Northwind Mini ERP

Northwind Mini ERP, **ASP.NET Core MVC** kullanılarak geliştirilmiş; müşteri, ürün ve sipariş süreçlerinin yönetilmesini amaçlayan web tabanlı bir mini ERP uygulamasıdır.

Proje, **Northwind veritabanı** kullanılarak geliştirilmiş ve sürdürülebilir bir yapı oluşturmak amacıyla **Repository Pattern** ve **Dependency Injection** prensipleri uygulanmıştır.

## 📸 Uygulama Görselleri

### Dashboard

![Northwind Mini ERP Dashboard](docs/screenshots/NorthwindminiERP1.PNG)

Dashboard üzerinden toplam müşteri, sipariş, ürün ve kategori sayıları; kritik stok, ortalama fiyat, toplam stok ve stok değeri gibi temel istatistikler takip edilebilmektedir.

### Müşteri Yönetimi

![Müşteri Yönetimi](docs/screenshots/NorthwindminiERP2.PNG)

Müşteriler listelenebilir ve firma adına göre aranabilir. Müşteri detayları görüntülenebilir; yeni müşteri ekleme, güncelleme ve silme işlemleri gerçekleştirilebilir.

### Ürün Yönetimi

![Ürün Yönetimi](docs/screenshots/NorthwindminiERP4.PNG)

Ürünler kategori, tedarikçi, fiyat ve stok bilgileriyle birlikte yönetilebilmektedir. Ürün arama, ekleme, görüntüleme, güncelleme ve silme işlemleri desteklenmektedir.

### Sipariş Oluşturma

![Yeni Sipariş Oluşturma](docs/screenshots/NorthwindminiERP6.PNG)

Yeni sipariş oluşturulurken müşteri ve çalışan seçimi yapılabilir; sipariş tarihi, kargo tipi ve teslimat bilgileri sistem üzerinden yönetilebilir.

## ✨ Temel Özellikler

* Kullanıcı giriş sistemi
* Cookie Authentication
* Rol bazlı yetkilendirme
* Admin yetkisi gerektiren işlemler
* Müşteri listeleme, arama, ekleme, güncelleme ve silme
* Ürün listeleme ve arama
* Kategori ve tedarikçi bilgileriyle ürün yönetimi
* Sipariş oluşturma ve listeleme
* Sipariş detaylarını görüntüleme
* Müşteri ve çalışan bilgileriyle sipariş takibi
* Kritik stok ürünlerini görüntüleme
* En pahalı ürün ve ortalama fiyat gibi ürün istatistikleri
* Dashboard ve raporlama işlemleri
* TempData ile kullanıcı bildirimleri
* Sayfalama

## 🛠️ Kullanılan Teknolojiler

* C#
* .NET / ASP.NET Core MVC
* Entity Framework Core
* Microsoft SQL Server
* Northwind Database
* Repository Pattern
* Dependency Injection
* Cookie Authentication
* HTML
* CSS
* Bootstrap
* Git / GitHub

## 🏗️ Proje Yapısı

Projede veri erişim işlemlerini uygulamanın diğer bölümlerinden ayırmak amacıyla **Repository Pattern** kullanılmıştır.

Repository yapısı içerisinde müşteri, ürün, sipariş, kategori, tedarikçi ve kullanıcı işlemleri için ayrı repository sınıfları bulunmaktadır.

Dependency Injection kullanılarak repository sınıfları uygulama içerisinde bağımlılıkları azaltacak şekilde yönetilmiştir.

## 🔐 Authentication ve Authorization

Projede kullanıcı giriş işlemleri **Cookie Authentication** ile gerçekleştirilmiştir.

Kullanıcıların rollerine göre bazı sayfalara erişimleri sınırlandırılmış ve yönetici işlemlerinde rol bazlı yetkilendirme uygulanmıştır.

## 🗄️ Veritabanı

Uygulama, Microsoft SQL Server üzerinde bulunan **Northwind** veritabanı ile çalışmaktadır.

Entity Framework Core kullanılarak veritabanı tabloları uygulamaya aktarılmış ve veritabanı işlemleri repository katmanı üzerinden gerçekleştirilmiştir.

## 🎯 Projenin Amacı

Bu proje ile ASP.NET Core MVC üzerinde gerçek bir iş uygulaması senaryosu geliştirilerek;

* Entity Framework Core
* Repository Pattern
* Dependency Injection
* Authentication ve Authorization
* CRUD işlemleri
* SQL Server
* MVC mimarisi

konularında uygulamalı deneyim kazanılması amaçlanmıştır.

## 👨‍💻 Geliştirici

**Emirhan Şahin**

C# / .NET Backend Developer
