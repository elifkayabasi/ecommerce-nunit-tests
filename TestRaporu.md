# E-Ticaret Sistemi — Final Test Raporu

**Proje:** ECommerceApp — C# / NUnit  
**Test Tarihi:** 12 Haziran 2026  
**Test Çerçevesi:** NUnit 4.x — .NET 10  
**Toplam Test:** 25 | ✅ PASS: 12 | ❌ FAIL: 13

---

## 1. Proje Yapısı

```
ECommerceApp/
 ├── ECommerceApp.Core/
 │    ├── Core/
 │    │    ├── Product.cs         ← BUG #1, #2
 │    │    ├── Cart.cs            ← BUG #4, #5, #6
 │    │    ├── DiscountService.cs ← BUG #3 (YENİ)
 │    │    └── OrderService.cs    ← BUG #7, #8, #9, #10, #11 (YENİ)
 │    └── Program.cs
 │
 └── ECommerceApp.Tests/
      ├── UnitTests/
      │    ├── CartUnitTests.cs         (White Box — TC-01..05)
      │    ├── BlackBoxTests.cs         (Black Box — TC-06..08)
      │    ├── GrayBoxTests.cs          (Gray Box  — TC-09..12, TC-17)
      │    ├── DiscountServiceTests.cs  (White Box — TC-18..22) ← YENİ
      │    └── MinOrderTests.cs         (Black Box — TC-23..25) ← YENİ
      └── IntegrationTests/
           └── OrderFlowIntegrationTests.cs (Integration — TC-13..16)
```

---

## 2. STLC — Yazılım Test Yaşam Döngüsü

### 2.1 Gereksinim Analizi (Requirement Analysis)

E-ticaret sisteminin temel gereksinimleri:

| # | Gereksinim | Öncelik |
|---|-----------|---------|
| R1 | Kullanıcı ürün seçip sepete ekleyebilmeli | Yüksek |
| R2 | Stokta olmayan ürün sepete eklenememeli | Yüksek |
| R3 | İskonto %0–%100 arasında olmalı | Orta |
| R4 | Minimum sipariş tutarı karşılanmalı (sınır dahil) | Orta |
| R5 | Boş sepette sipariş verilemez | Yüksek |
| R6 | Negatif ödeme kabul edilmemeli | Yüksek |
| R7 | Kargoya verilen sipariş iptal edilemez | Orta |
| R8 | E-posta araması büyük/küçük harfe duyarsız olmalı | Düşük |

### 2.2 Test Planı (Test Plan)

- **Test türleri:** Unit (White Box), Black Box, Gray Box, Integration
- **Test teknikleri:** Equivalence Partitioning (EP), Boundary Value Analysis (BVA)
- **Kapsam:** Tüm Core sınıfları (Product, Cart, DiscountService, OrderService)
- **Test ortamı:** .NET 10, NUnit 4.x, dotnet test CLI
- **Hedef:** Minimum 20 test case, kasıtlı bug'lar tespit edilmeli

### 2.3 Test Tasarımı (Test Design)

Testler 4 kategoride tasarlandı. Her test için:
- EP sınıfı (Geçerli / Geçersiz)
- BVA değeri (Alt sınır / Üst sınır / Sınır±1)
- Beklenen sonuç (PASS / FAIL) önceden belirlendi

### 2.4 Test Yürütme (Test Execution)

```
dotnet test --verbosity normal
```

Tüm 25 test otomatik olarak çalıştırıldı.

### 2.5 Test Sonucu ve Raporlama (Test Result & Reporting)

```
Toplam test sayısı : 25
Geçti (PASS)       : 12
Başarısız (FAIL)   : 13
Toplam süre        : 0,4471 saniye
```

---

## 3. Hata Kavramları

### Error (İnsan Hatası)
Geliştiricinin yaptığı düşünce ya da kodlama yanlışı.

> **Örnek:** Geliştirici, `GetTotal()` metodunda iskonto formülünü uygularken  
> `total * (1 - discountPercent / 100m)` yerine `total - 10` yazmış.  
> Bu bir *human error* (insan hatası)'dır.

---

### Fault (Kusur / Kod Hatası)
Error'ın koda yansıyan hali — kaynak koddaki yanlış satır.

> **Örnek:** [Cart.cs](file:///Users/elif/projects/school_projects/proje-yazılım-kalite/ECommerceApp/ECommerceApp.Core/Core/Cart.cs) 57. satır:
> ```csharp
> total = total - 10;  // FAULT: sabit 10 çıkarılıyor, yüzde uygulanmıyor
> ```

---

### Failure (Başarısızlık)
Sistemin çalışma zamanında yanlış davranış sergilemesi.

> **Örnek:** `GetTotal(discountPercent: 20)` çağrısı 30.000 TL'lik sepet için  
> `24.000 TL` yerine `29.990 TL` döndürüyor.  
> Bu bir *runtime failure*'dır.

---

### Defect / Bug (Hata Kaydı)
Test sırasında yakalanan ve kayıt altına alınan davranış problemi.

> **Örnek:** BUG #6 → "Cart.GetTotal() iskonto hesabı yanlış: yüzde uygulamak yerine sabit 10 TL çıkarıyor."  
> Bu bir *defect*'tir — bug takip sistemine kaydedilir.

---

## 4. Test Stratejileri

### Agile Testing
Testler kodla eş zamanlı yazılır; her yeni özelliğe test eklenir. Bu projede her yeni sınıf (`DiscountService`, `MinOrderTests`) yazılınca hemen testleri de oluşturuldu.

### Risk-Based Testing
En kritik senaryolar önce test edildi. Stok kontrolü (BUG #4), ödeme doğrulama (BUG #8) ve sipariş limiti (BUG #11) gibi finansal etkisi yüksek alanlar önceliklendirildi.

### Regression Testing
Yeni özellikler eklendiğinde (`DiscountService`, `minOrderAmount`) mevcut 17 test yeniden çalıştırıldı; eski testlerin bozulmadığı doğrulandı. Bu `dotnet test` komutuyla otomatik yapıldı.

---

## 5. Bug Kataloğu (11 Bug)

| Bug # | Dosya | Açıklama | Etki | Durum |
|-------|-------|----------|------|-------|
| BUG #1 | Product.cs | Fiyat negatif olabilir, validasyon yok | Yanlış fiyatlandırma | ❌ FAIL |
| BUG #2 | Product.cs | Stok negatif olabilir, validasyon yok | Mantıksal tutarsızlık | ❌ FAIL |
| BUG #3 | DiscountService.cs | %0–100 aralığı dışı iskonto kabul ediliyor | Negatif toplam çıkabilir | ❌ FAIL |
| BUG #4 | Cart.cs | AddItem() stok kontrolü yapmıyor | Stokta olmayan ürün sepete giriyor | ❌ FAIL |
| BUG #5 | Cart.cs | RemoveItem() bulunamayan ürünü sessizce geçiyor | Hata fark edilmiyor | ❌ FAIL |
| BUG #6 | Cart.cs | İskonto yüzde değil sabit 10 TL çıkarıyor | Yanlış fiyatlandırma | ❌ FAIL |
| BUG #7 | OrderService.cs | PlaceOrder() boş sepet kontrolü yapmıyor | Boş sipariş oluşabiliyor | ❌ FAIL |
| BUG #8 | OrderService.cs | ProcessPayment() negatif tutarı kabul ediyor | Finansal hata | ❌ FAIL |
| BUG #9 | OrderService.cs | CancelOrder() Shipped siparişi de iptal ediyor | Lojistik tutarsızlığı | ❌ FAIL |
| BUG #10 | OrderService.cs | E-posta karşılaştırması case-sensitive | Müşteri bulunamıyor | ❌ FAIL |
| BUG #11 | OrderService.cs | Minimum tutar kontrolünde `<=` yerine `<` kullanılmalıydı | Sınır değer reddediliyor | ❌ FAIL |

---

## 6. Test Case Tablosu (25 Test)

| TC | Tür | EP / BVA | Test Adı | Beklenti | Sonuç | Bug |
|----|-----|----------|----------|----------|-------|-----|
| TC-01 | White Box | EP: Geçerli | AddItem_ValidProduct_AddsToCart | PASS | ✅ PASS | — |
| TC-02 | White Box | EP: Geçersiz | AddItem_OutOfStockProduct_ThrowsException | FAIL | ❌ FAIL | BUG #4 |
| TC-03 | White Box | EP: Geçerli | GetTotal_WithDiscount_CalculatesCorrectly | FAIL | ❌ FAIL | BUG #6 |
| TC-04 | White Box | EP: Geçersiz | RemoveItem_NonExistentProduct_ThrowsException | FAIL | ❌ FAIL | BUG #5 |
| TC-05 | White Box | BVA: Alt Sınır (0) | AddItem_ZeroQuantity_ThrowsArgumentException | PASS | ✅ PASS | — |
| TC-06 | Black Box | EP: Geçersiz | PlaceOrder_EmptyCart_ThrowsException | FAIL | ❌ FAIL | BUG #7 |
| TC-07 | Black Box | EP: Geçersiz | ProcessPayment_NegativeAmount_ThrowsException | FAIL | ❌ FAIL | BUG #8 |
| TC-08 | Black Box | EP: Geçerli | ProcessPayment_ExactAmount_SetsStatusConfirmed | PASS | ✅ PASS | — |
| TC-09 | Gray Box | EP: Geçerli | GetOrdersByCustomer_CaseInsensitive | FAIL | ❌ FAIL | BUG #10 |
| TC-10 | Gray Box | EP: Geçersiz | CancelOrder_ShippedOrder_ThrowsException | FAIL | ❌ FAIL | BUG #9 |
| TC-11 | Gray Box | EP: Geçerli | GetTotal_NoDiscount_ReturnsCorrectSum | PASS | ✅ PASS | — |
| TC-12 | Gray Box | BVA: Alt Sınır (-1) | Product_NegativePrice_ThrowsArgumentException | FAIL | ❌ FAIL | BUG #1 |
| TC-13 | Integration | EP: Geçerli | FullOrderFlow_HappyPath_OrderConfirmed | PASS | ✅ PASS | — |
| TC-14 | Integration | EP: Geçersiz | OrderFlow_OutOfStockProduct_ShouldFail | FAIL | ❌ FAIL | BUG #4 |
| TC-15 | Integration | EP: Geçerli | OrderFlow_PartialPayment_OrderStaysPending | PASS | ✅ PASS | — |
| TC-16 | Integration | EP: Geçerli | GetOrdersByCustomer_MultipleCustomers | PASS | ✅ PASS | — |
| TC-17 | Gray Box | BVA: Alt Sınır (-1) | Product_WhenStockIsNegative_ShouldThrowException | FAIL | ❌ FAIL | BUG #2 |
| TC-18 | White Box | BVA: Alt Sınır (0) | ApplyDiscount_ZeroPercent_ReturnsSameTotal | PASS | ✅ PASS | — |
| TC-19 | White Box | EP: Geçerli Orta | ApplyDiscount_FiftyPercent_ReturnsHalfTotal | PASS | ✅ PASS | — |
| TC-20 | White Box | BVA: Üst Sınır (100) | ApplyDiscount_HundredPercent_ReturnsZero | PASS | ✅ PASS | — |
| TC-21 | White Box | BVA: Üst Sınır+1 (101) | ApplyDiscount_OverHundredPercent_ThrowsException | FAIL | ❌ FAIL | BUG #3 |
| TC-22 | White Box | BVA: Alt Sınır-1 (-1) | ApplyDiscount_NegativePercent_ThrowsException | FAIL | ❌ FAIL | BUG #3 |
| TC-23 | Black Box | BVA: Alt Sınır-1 (499) | PlaceOrder_BelowMinAmount_ThrowsException | PASS | ✅ PASS | — |
| TC-24 | Black Box | BVA: Tam Sınır (500) | PlaceOrder_ExactMinAmount_ShouldSucceed | FAIL | ❌ FAIL | BUG #11 |
| TC-25 | Black Box | BVA: Alt Sınır+1 (600) | PlaceOrder_AboveMinAmount_ShouldSucceed | PASS | ✅ PASS | — |

---

## 7. Test Türü Dağılımı

| Tür | Test Sayısı | PASS | FAIL |
|-----|-------------|------|------|
| White Box (Unit) | 8 | 4 | 4 |
| Black Box | 6 | 4 | 2 |
| Gray Box | 5 | 1 | 4 |
| Integration | 4 | 3 | 1 |
| **Toplam** | **25** | **12** | **13** |

---

## 8. Başarısız Test Detayları

### TC-02 — BUG #4 (White Box)
Stok=0 olan ürün sepete eklenince `InvalidOperationException` bekleniyor.  
`Cart.AddItem()` içindeki stok kontrolü yorum satırına alınmış.
```
Expected: <System.InvalidOperationException>
But was:  null
```

### TC-03 — BUG #6 (White Box)
%20 iskonto uygulandığında 30.000 × 0.80 = 24.000 TL bekleniyor.  
`Cart.GetTotal()` sabit 10 TL çıkarıyor → 29.990 TL dönüyor.
```
Expected: 24000m
But was:  29990m
```

### TC-04 — BUG #5 (White Box)
Sepette olmayan ürün çıkarılınca exception bekleniyor.  
`RemoveItem()` item null ise sessizce devam ediyor.
```
Expected: <System.InvalidOperationException>
But was:  null
```

### TC-06 — BUG #7 (Black Box)
Boş sepette sipariş verilince exception bekleniyor.  
`PlaceOrder()` boş sepet kontrolü yapmıyor.
```
Expected: <System.InvalidOperationException>
But was:  null
```

### TC-07 — BUG #8 (Black Box)
Negatif ödeme tutarı işleme alınmamalı.  
`ProcessPayment()` tutarın işaretini kontrol etmiyor.
```
Expected: <System.ArgumentException>
But was:  null
```

### TC-09 — BUG #10 (Gray Box)
"Musteri@EXAMPLE.COM" ile oluşturulan sipariş "musteri@example.com" ile sorgulanınca 1 sipariş dönmeli.  
`GetOrdersByCustomer()` case-sensitive karşılaştırma yapıyor.
```
Expected: 1
But was:  0
```

### TC-10 — BUG #9 (Gray Box)
Shipped durumundaki sipariş iptal edilince exception bekleniyor.  
`CancelOrder()` yalnızca Delivered durumunu engelliyor; Shipped geçiyor.
```
Expected: <System.InvalidOperationException>
But was:  null
```

### TC-12 — BUG #1 (Gray Box)
Negatif fiyatlı ürün oluşturulunca `ArgumentException` bekleniyor.  
`Product` constructor'da fiyat validasyonu yok.
```
Expected: <System.ArgumentException>
But was:  null
```

### TC-14 — BUG #4 (Integration)
Uçtan uca akışta stok=0 ürün sepete eklenememelidir.  
`Cart.AddItem()` stok kontrolü yapmadığı için exception gelmiyor.
```
Expected: <System.InvalidOperationException>
But was:  null
```

### TC-17 — BUG #2 (Gray Box)
Negatif stok ile ürün oluşturulunca `ArgumentException` bekleniyor.  
`Product` constructor'da stok validasyonu yok.
```
Expected: <System.ArgumentException>
But was:  null
```

### TC-21 — BUG #3 (White Box / BVA Üst Sınır+1)
%101 iskonto verilince `ArgumentOutOfRangeException` bekleniyor.  
`DiscountService.ApplyDiscount()` aralık kontrolü yapmıyor; negatif tutar dönüyor.
```
Expected: <System.ArgumentOutOfRangeException>
But was:  null
```

### TC-22 — BUG #3 (White Box / BVA Alt Sınır-1)
Negatif iskonto verilince `ArgumentOutOfRangeException` bekleniyor.  
`DiscountService.ApplyDiscount()` aralık kontrolü yapmıyor; tutar artıyor (zam etkisi).
```
Expected: <System.ArgumentOutOfRangeException>
But was:  null
```

### TC-24 — BUG #11 (Black Box / BVA Tam Sınır)
500 TL sepet, minOrderAmount=500 TL → sipariş kabul edilmeli (exception YOK).  
`PlaceOrder()` `total <= minOrderAmount` kullandığı için tam eşit değerde de exception fırlatıyor.
```
Expected: No Exception to be thrown
But was:  InvalidOperationException: Minimum sipariş tutarı ₺500,00 olmalıdır. Sepet tutarı: ₺500,00
```

---

## 9. Equivalence Partitioning Özeti

### DiscountService — discountPercent Parametresi

| Sınıf | Aralık | Örnek Değer | Beklenti | Test |
|-------|--------|-------------|----------|------|
| Geçersiz (alt) | < 0 | -10 | Exception | TC-22 ❌ |
| Geçerli (sınır alt) | = 0 | 0 | Tutar değişmez | TC-18 ✅ |
| Geçerli (orta) | 1–99 | 50 | Doğru hesap | TC-19 ✅ |
| Geçerli (sınır üst) | = 100 | 100 | 0 TL | TC-20 ✅ |
| Geçersiz (üst) | > 100 | 101 | Exception | TC-21 ❌ |

### OrderService — minOrderAmount (BVA)

| Değer | Açıklama | Beklenti | Test |
|-------|----------|----------|------|
| 499 TL | Sınır - 1 | Exception | TC-23 ✅ |
| 500 TL | Tam sınır | Kabul | TC-24 ❌ (BUG #11) |
| 600 TL | Sınır + 1 | Kabul | TC-25 ✅ |

---

## 10. dotnet test Çıktısı

```
Toplam test sayısı : 25
     Geçti         : 12
     Başarısız     : 13
 Toplam süre       : 0,4471 Saniye
```

---

## 11. Düzeltme Önerileri

| Bug # | Yapılması Gereken |
|-------|-------------------|
| BUG #1 | `Product` constructor: `if (price < 0) throw new ArgumentException(...)` ekle |
| BUG #2 | `Product` constructor: `if (stock < 0) throw new ArgumentException(...)` ekle |
| BUG #3 | `DiscountService.ApplyDiscount()`: `if (discountPercent < 0 \|\| discountPercent > 100) throw new ArgumentOutOfRangeException(...)` ekle |
| BUG #4 | `Cart.AddItem()`: `if (product.Stock < quantity) throw new InvalidOperationException(...)` ekle |
| BUG #5 | `Cart.RemoveItem()`: item null ise `throw new InvalidOperationException(...)` fırlat |
| BUG #6 | `Cart.GetTotal()`: `total = total * (1 - discountPercent / 100m)` şeklinde düzelt |
| BUG #7 | `OrderService.PlaceOrder()`: `if (cart.IsEmpty) throw new InvalidOperationException(...)` ekle |
| BUG #8 | `OrderService.ProcessPayment()`: `if (paymentAmount <= 0) throw new ArgumentException(...)` ekle |
| BUG #9 | `OrderService.CancelOrder()`: `if (order.Status == OrderStatus.Shipped) throw new InvalidOperationException(...)` ekle |
| BUG #10 | `GetOrdersByCustomer()`: `StringComparison.OrdinalIgnoreCase` kullan |
| BUG #11 | `OrderService.PlaceOrder()`: `total <= minOrderAmount` yerine `total < minOrderAmount` yaz |

---

## 12. Test Türleri Karşılaştırması

| Tür | Ne Test Eder | İç Kodu Bilir mi | Bu Projede |
|-----|-------------|------------------|------------|
| White Box | Dallar, döngüler, iç mantık | Evet | Cart iskonto formülü, DiscountService aralık kontrolü |
| Black Box | Girdi/Çıktı sözleşmesi | Hayır | OrderService public API, minimum sipariş sınırı |
| Gray Box | Kısmi iç bilgi + dış davranış | Kısmen | State machine geçişleri, e-posta karşılaştırması |
| Integration | Bileşenlerin birlikte çalışması | Genel | Uçtan uca sipariş akışı |

---

*dotnet test komutuyla çalıştırılan 25 test senaryosunun final raporu.*
