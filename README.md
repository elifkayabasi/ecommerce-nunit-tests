# ECommerceApp

## Proje Hakkında

Bu projede basit bir e-ticaret sistemi geliştirdim. Kullanıcı ürün seçebiliyor, sepete ekleyebiliyor, sipariş verip ödeme yapabiliyor.

Projede bazı yerlerde bilerek hatalar (bug) bıraktım ve bu hataları testlerle yakalamayı amaçladım.

---

## Kullanılan Teknolojiler

* C#
* .NET
* NUnit

---

## Test Türleri

Projede dört farklı test yaklaşımı kullanılmıştır:

* Unit Test (White Box)
* Black Box Test
* Gray Box Test
* Integration Test

---

## Test Sonuçları

Toplam 17 test bulunmaktadır:

* 7 test başarılı
* 10 test başarısız

Başarısız testler, sistemde bilerek bırakılan hataları yakalamak için yazılmıştır.

---

## Örnek Hatalar

Projede bulunan bazı hatalar:

* Stok kontrolü yapılmadan ürün sepete eklenebiliyor
* Boş sepetle sipariş verilebiliyor
* Negatif ödeme kabul ediliyor
* Toplam fiyat yanlış hesaplanıyor
* Olmayan ürün silinirken hata fırlatılmıyor
* Shipped sipariş iptal edilebiliyor
* Müşteri araması büyük/küçük harf duyarlı çalışıyor
* Negatif fiyatlı veya stoklu ürün oluşturulabiliyor

---

## Not

Testlerin bir kısmının başarısız olması beklenen bir durumdur. Amaç, sistemdeki hataların testler ile tespit edilebildiğini göstermektir.

---

## Çalıştırma

```bash
dotnet test
```
