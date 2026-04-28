using ECommerceApp.Core.Core;

// =====================================================================
//  E-Ticaret Uygulaması - Demo Akışı
//  Kasıtlı bug'lar içeriyor; testler bu bug'ları yakalar.
// =====================================================================

Console.WriteLine("=== E-TİCARET SİSTEMİ DEMO ===\n");

// 1. Ürünler oluştur
var laptop = new Product(1, "Laptop Pro", 24999.99m, 5, "Elektronik");
var mouse  = new Product(2, "Kablosuz Mouse", 349.90m, 10, "Aksesuar");
var headset= new Product(3, "Gaming Headset", 1299.50m, 0, "Aksesuar"); // Stok: 0

Console.WriteLine("📦 Ürünler:");
Console.WriteLine(laptop);
Console.WriteLine(mouse);
Console.WriteLine(headset);

// 2. Sepete ekle
var cart = new Cart();
cart.AddItem(laptop, 1);
cart.AddItem(mouse, 2);

// BUG #4 Demo: Stok=0 olan headset sepete ekleniyor (hata fırlatılmıyor!)
cart.AddItem(headset, 1);
Console.WriteLine($"\n🛒 Sepet ({cart.TotalItems} ürün):");
foreach (var item in cart.Items)
    Console.WriteLine($"  - {item.Product.Name} x{item.Quantity} = {item.Subtotal:C2}");

// BUG #6 Demo: %10 iskonto yanlış hesaplanıyor
var totalWithDiscount = cart.GetTotal(10);
Console.WriteLine($"\n💰 %10 İskontolu Toplam: {totalWithDiscount:C2}  ← BUG: sabit 10 çıkarıldı!");

// 3. Sipariş ver
var service = new OrderService();
var order = service.PlaceOrder(cart, "musteri@example.com");
Console.WriteLine($"\n✅ Sipariş Oluşturuldu: {order.Id}");
Console.WriteLine($"   Durum: {order.Status}");

// 4. Ödeme yap
var paid = service.ProcessPayment(order, order.TotalAmount);
Console.WriteLine($"   Ödeme: {(paid ? "BAŞARILI" : "BAŞARISIZ")}");
Console.WriteLine($"   Durum: {order.Status}");

// BUG #9 Demo: Shipped siparişi iptal edilebiliyor
order.Status = OrderStatus.Shipped;
service.CancelOrder(order);
Console.WriteLine($"\n⚠️  BUG #9: Shipped sipariş iptal edildi! Durum: {order.Status}");

Console.WriteLine("\n=== TEST KOŞMAK İÇİN: dotnet test ===");
