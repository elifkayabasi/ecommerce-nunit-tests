# E-Ticaret Test Raporu

**Proje:** ECommerceApp — C# / NUnit  
**Tarih:** 28 Nisan 2026  
**Test Cercevesi:** NUnit 4.x — .NET 10  
**Toplam Test:** 17 | PASS: 7 | FAIL: 10

---

## 1. Projeye Genel Bakis

Bu projede temel bir e-ticaret akisi simule edildi. Kullanici urun secer, sepete ekler, siparis verir ve odeme yapar. Amac sistemi calismaz hale getirmek degil; bilerek eklenmis 9 adet bug'i 4 farkli test yontemiyle yakalamak.

```
ECommerceApp/
 ├── ECommerceApp.Core/
 │    ├── Core/
 │    │    ├── Product.cs      ← BUG #1, #2
 │    │    ├── Cart.cs         ← BUG #4, #5, #6
 │    │    └── OrderService.cs ← BUG #7, #8, #9, #10
 │    └── Program.cs
 │
 └── ECommerceApp.Tests/
      ├── UnitTests/
      │    ├── CartUnitTests.cs   (White Box — TC-01 - TC-05)
      │    ├── BlackBoxTests.cs   (Black Box — TC-06 - TC-08)
      │    └── GrayBoxTests.cs   (Gray Box  — TC-09 - TC-12)
      └── IntegrationTests/
           └── OrderFlowIntegrationTests.cs (Integration — TC-13 - TC-16)
```

---

## 2. Bug Katalogu

Bug'lari kodun icine yorum satirlariyla isaretledim, nerede oldugu kolayca gorulebilsin diye.
Not: Daha once raporda gecen "BUG #3 (IsAvailable)" kaldirildi; cunku Product.IsAvailable() metodu Stock > 0 seklinde zaten dogru davranisi sergiliyor.

| Bug # | Dosya | Aciklama | Etki |
|-------|-------|----------|------|
| BUG #1 | Product.cs | Fiyat negatif olabilir, validasyon yok | Yanlis siparis tutari |
| BUG #2 | Product.cs | Stok negatif olabilir, validasyon yok | Mantiksal tutarsizlik |
| BUG #4 | Cart.cs | AddItem() stok kontrolu yapmiyor | Stokta olmayan urun sepete giriyor |
| BUG #5 | Cart.cs | RemoveItem() bulunamayan urunu sessizce gecisiyor | Hata hic belli olmuyor |
| BUG #6 | Cart.cs | Iskonto yuzde degil sabit 10 TL cikariyor | Yanlis fiyatlandirma |
| BUG #7 | OrderService.cs | PlaceOrder() bos sepet kontrolu yapmiyor | Bos siparis olusabiliyor |
| BUG #8 | OrderService.cs | ProcessPayment() negatif tutari kabul ediyor | Finansal hata |
| BUG #9 | OrderService.cs | CancelOrder() Shipped siparisi de iptal ediyor | Lojistik tutarsizligi |
| BUG #10 | OrderService.cs | E-posta karsilastirmasi case-sensitive | Musteri bulunamiyor |

---

## 3. Test Sonuclari

### 3.1 Unit Test (White Box) — TC-01 - TC-05

White Box testlerde kodun ic yapisini biliyoruz; hangi satirda ne yapildigi belli. Bu yuzden iskonto formulunun yanlis oldugunu veya stok kontrolunun yorum satirina alindigini direkt gorebiliyoruz.

| TC | Test Adi | Beklenti | Sonuc | Bug |
|----|----------|----------|-------|-----|
| TC-01 | AddItem_ValidProduct_AddsToCart | Gecerli urun sepete eklenir | PASS | — |
| TC-02 | AddItem_OutOfStockProduct_ThrowsException_BUG4 | Stok=0 → InvalidOperationException | FAIL | BUG #4 |
| TC-03 | GetTotal_WithDiscount_CalculatesCorrectly_BUG6 | %20 iskonto → 24.000 TL | FAIL | BUG #6 |
| TC-04 | RemoveItem_NonExistentProduct_ThrowsException_BUG5 | Olmayan urun → exception | FAIL | BUG #5 |
| TC-05 | AddItem_ZeroQuantity_ThrowsArgumentException | Sifir miktar → ArgumentException | PASS | — |

**TC-02 neden fail oldu:**

Stok=0 olan bir urunu sepete ekleyince exception bekliyordum ama hic bir sey olmadi. Cart.cs'e bakinca stok kontrolunun yorum satirina alindigini gordum, yani bug orada.

```
Expected: <System.InvalidOperationException>
But was:  null
// Cart.cs — stok kontrolu eksik (yorum satirina alinmis)
```

**TC-03 neden fail oldu:**

Bu biraz ilginc bir bug. Formulun `total * (1 - discountPercent / 100)` olmasi gerekiyor ama kod sabit 10 TL cikariyor. Test edince fark ettim ki 30.000 TL uzerinden %20 iskonto uygulamasi gerekiyorken 29.990 TL donuyor.

```
Expected: 24000m   (30000 * 0.80)
But was:  29990m   (30000 - 10)  ← BUG #6
```

**TC-04 neden fail oldu:**

Sepette olmayan bir urunu silmeye calisinca exception gelmesi lazim, ama RemoveItem() item null olunca sessizce gecip gidiyor. Bu tur sessiz hatalar production'da cok zor fark edilir.

```
Expected: <System.InvalidOperationException>
But was:  null
// RemoveItem: item bulunamazsa sessizce devam ediyor
```

---

### 3.2 Black Box Test — TC-06 - TC-08

Black Box testlerde koda bakma imkanim yok, sadece sisteme ne verdigime ve ne aldigima bakiyorum. Hangi input hangi output'u vermeli sorusuna odaklaniyoruz.

| TC | Test Adi | Beklenti | Sonuc | Bug |
|----|----------|----------|-------|-----|
| TC-06 | PlaceOrder_EmptyCart_ThrowsException_BUG7 | Bos sepet → exception | FAIL | BUG #7 |
| TC-07 | ProcessPayment_NegativeAmount_ThrowsException_BUG8 | Negatif odeme → exception | FAIL | BUG #8 |
| TC-08 | ProcessPayment_ExactAmount_SetsStatusConfirmed | Tam odeme → Confirmed | PASS | — |

**TC-06 neden fail oldu:**

Bos sepete siparis verilince sistemin buna izin vermemesi gerekiyor. Ama PlaceOrder() bunu kontrol etmiyor, bos siparis rahatca olusturuluyor.

```
Expected: <System.InvalidOperationException>
But was:  null
// PlaceOrder() — bos sepet kontrolu yok
```

**TC-07 neden fail oldu:**

Negatif odeme tutari mantikli bir senaryo degil, sistemin bunu reddetmesi lazim. Ama ProcessPayment() tutarin isaretine bakmiyor.

```
Expected: <System.ArgumentException>
But was:  null
// ProcessPayment() — negatif tutar validasyonu yok
```

---

### 3.3 Gray Box Test — TC-09 - TC-12, TC-17

Gray Box burada biraz iki tarafli bir bakis: kodu tamamen bilmesek de state machine'in nasil calmasi gerektigini veya formulun ne olmasi gerektigini biliyoruz. Hem ic mantigi hem dis davranisi test ediyoruz.

| TC | Test Adi | Beklenti | Sonuc | Bug |
|----|----------|----------|-------|-----|
| TC-09 | GetOrdersByCustomer_CaseInsensitive_ReturnsOrders_BUG10 | Buyuk/kucuk harf fark etmemeli | FAIL | BUG #10 |
| TC-10 | CancelOrder_ShippedOrder_ThrowsException_BUG9 | Shipped → iptal exception | FAIL | BUG #9 |
| TC-11 | GetTotal_NoDiscount_ReturnsCorrectSum | Iskontosuz toplam dogru | PASS | — |
| TC-12 | Product_NegativePrice_ThrowsArgumentException_BUG1 | Negatif fiyat → exception | FAIL | BUG #1 |
| TC-17 | Product_WhenStockIsNegative_ShouldThrowException | Negatif stok → exception | FAIL | BUG #2 |

**TC-09 neden fail oldu:**

Bunu ilk basta atladigim bir bug'di acikcasi. Siparisi "Musteri@EXAMPLE.COM" ile olusturuyorum, sonra "musteri@example.com" ile sorguluyorum. Donen siparis sayisi 0 cikiyor cunku karsilastirma case-sensitive yapiliyor.

```
Expected: 1
But was:  0
// "Musteri@EXAMPLE.COM" != "musteri@example.com"
```

**TC-10 neden fail oldu:**

Kargoya verilmis (Shipped) bir siparis iptal edilemez olmali; bu lojistik acisindan mantikli. Ama CancelOrder() sadece Delivered durumunu engelliyor, Shipped'i geciriyor.

```
Expected: <System.InvalidOperationException>
But was:  null
// CancelOrder() — Shipped durumu kontrol edilmiyor
```

**TC-12 neden fail oldu:**

Product constructor'a negatif fiyat verilince hata gelmesi bekleniyor ama hic bir dogrulama yok, nesne sorunsuz olusturuluyor.

```
Expected: <System.ArgumentException>
But was:  null
// Product constructor'da fiyat validasyonu yok
```

**TC-17 neden fail oldu:**

Negatif stok degeri girmek mantikli degil; Product olusurken reddedilmesi (exception) gerekir. Ancak Product icinde stok icin dogrulama olmadigi icin nesne sorunsuz olusuyor.

```
Expected: <System.ArgumentException>
But was:  null
// Product constructor'da stok validasyonu yok
```

---

### 3.4 Integration Test — TC-13 - TC-16

Integration testlerde Cart, OrderService ve Product birlikte calisiyor. Burada amac tek bir sinifi degil, tam kullanici akisini test etmek.

| TC | Test Adi | Beklenti | Sonuc | Bug |
|----|----------|----------|-------|-----|
| TC-13 | FullOrderFlow_HappyPath_OrderConfirmed | Tam akis → Confirmed | PASS | — |
| TC-14 | OrderFlow_OutOfStockProduct_ShouldFail_BUG4 | Stok=0 urun sepete girmemeli | FAIL | BUG #4 |
| TC-15 | OrderFlow_PartialPayment_OrderStaysPending | Eksik odeme → Pending | PASS | — |
| TC-16 | GetOrdersByCustomer_MultipleCustomers_ReturnsCorrectOrders | Musteri siparisleri karismamali | PASS | — |

**TC-14 neden fail oldu:**

Bu testte beklenen davranis stok=0 olan urunun sepete eklenememesidir. Ancak Cart.AddItem icinde stok kontrolu olmadigi icin exception gelmez ve test bu noktada fail eder. (Bu test bos sepet senaryosunu (BUG #7) dogrudan yakalamiyor.)

```
Expected: <System.InvalidOperationException>
But was:  null
```

---

## 4. Ozet Tablo

| TC | Tur | Test Adi | Sonuc | Bug |
|----|-----|----------|-------|-----|
| TC-01 | White Box | AddItem_ValidProduct_AddsToCart | PASS | — |
| TC-02 | White Box | AddItem_OutOfStockProduct_ThrowsException_BUG4 | FAIL | BUG #4 |
| TC-03 | White Box | GetTotal_WithDiscount_CalculatesCorrectly_BUG6 | FAIL | BUG #6 |
| TC-04 | White Box | RemoveItem_NonExistentProduct_ThrowsException_BUG5 | FAIL | BUG #5 |
| TC-05 | White Box | AddItem_ZeroQuantity_ThrowsArgumentException | PASS | — |
| TC-06 | Black Box | PlaceOrder_EmptyCart_ThrowsException_BUG7 | FAIL | BUG #7 |
| TC-07 | Black Box | ProcessPayment_NegativeAmount_ThrowsException_BUG8 | FAIL | BUG #8 |
| TC-08 | Black Box | ProcessPayment_ExactAmount_SetsStatusConfirmed | PASS | — |
| TC-09 | Gray Box | GetOrdersByCustomer_CaseInsensitive_ReturnsOrders_BUG10 | FAIL | BUG #10 |
| TC-10 | Gray Box | CancelOrder_ShippedOrder_ThrowsException_BUG9 | FAIL | BUG #9 |
| TC-11 | Gray Box | GetTotal_NoDiscount_ReturnsCorrectSum | PASS | — |
| TC-12 | Gray Box | Product_NegativePrice_ThrowsArgumentException_BUG1 | FAIL | BUG #1 |
| TC-17 | Gray Box | Product_WhenStockIsNegative_ShouldThrowException | FAIL | BUG #2 |
| TC-13 | Integration | FullOrderFlow_HappyPath_OrderConfirmed | PASS | — |
| TC-14 | Integration | OrderFlow_OutOfStockProduct_ShouldFail_BUG4 | FAIL | BUG #4 |
| TC-15 | Integration | OrderFlow_PartialPayment_OrderStaysPending | PASS | — |
| TC-16 | Integration | GetOrdersByCustomer_MultipleCustomers_ReturnsCorrectOrders | PASS | — |

---

## 5. dotnet test Ciktisi

```
Toplam test sayisi: 17
     Gecti    : 7
     Basarisiz: 10
 Toplam sure  : 0,3788 Saniye
```

---

## 6. Duzeltme Onerileri

Bug'lari kasitli olarak koda yorum satirlari olarak biraktim, duzeltmek icin su degisiklikler yapilmali:

| Bug # | Yapilmasi Gereken |
|-------|-------------------|
| BUG #1 | Product constructor'a `if (price < 0) throw new ArgumentException(...)` ekle |
| BUG #4 | Cart.AddItem() icine `if (product.Stock < quantity) throw new InvalidOperationException(...)` ekle |
| BUG #5 | Cart.RemoveItem() icinde item null gelirse exception firlatilmali |
| BUG #6 | Cart.GetTotal() formulunu `total * (1 - discountPercent / 100m)` olarak duzelt |
| BUG #7 | OrderService.PlaceOrder() basina `if (cart.IsEmpty) throw new InvalidOperationException(...)` ekle |
| BUG #8 | OrderService.ProcessPayment() icine `if (paymentAmount <= 0) throw new ArgumentException(...)` ekle |
| BUG #9 | OrderService.CancelOrder() icine Shipped kontrolu ekle |
| BUG #10 | GetOrdersByCustomer() karsilastirmasini `StringComparison.OrdinalIgnoreCase` ile yap |

---

## 7. Test Turleri Karsilastirmasi

| Tur | Ne Test Eder | Ic Kodu Bilir mi | Bu Projede |
|-----|-------------|------------------|------------|
| White Box | Dallar, donguler, ic mantik | Evet | Cart mantigi, iskonto formulu |
| Black Box | Girdi/Cikti sozlesmesi | Hayir | OrderService public API |
| Gray Box | Kismi ic bilgi + dis davranis | Kismen | State machine, sinir deger analizi |
| Integration | Bilesenlerin birlikte calismasi | Genel | Uctan uca siparis akisi |

---

*dotnet test komutuyla calistirilan 16 test senaryosunun raporu.*
