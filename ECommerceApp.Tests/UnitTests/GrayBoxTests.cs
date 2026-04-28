using NUnit.Framework;
using ECommerceApp.Core.Core;

namespace ECommerceApp.Tests.UnitTests
{
    /// <summary>
    /// GRAY BOX Testler — hem dışarıdan görünen davranışı hem de kısmi iç bilgiyi kullanıyoruz.
    /// (Örneğin: iskonto formülünün ne olması gerektiğini biliyoruz ama sadece public API'yi test ediyoruz.)
    /// TC-09 → TC-11
    /// </summary>
    [TestFixture]
    [Category("GrayBoxTest")]
    public class GrayBoxTests
    {
        private Cart _cart = null!;
        private OrderService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _cart    = new Cart();
            _service = new OrderService();
        }

        // ─────────────────────────────────────────────────────────────
        // TC-09 | GRAY BOX | FAIL BEKLENEN ← BUG #10
        // Amaç : Farklı büyük/küçük harf kombinasyonuyla oluşturulan siparişler
        //        aynı müşteriye ait sayılmalı.
        //        BUG: case-sensitive karşılaştırma nedeniyle 0 sipariş dönüyor.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-09: E-posta büyük/küçük harf duyarsız arama yapmalı. BUG #10 nedeniyle FAIL.")]
        public void GetOrdersByCustomer_CaseInsensitive_ReturnsOrders_BUG10()
        {
            var product = new Product(5, "Mouse", 350m, 10);
            _cart.AddItem(product, 1);
            _service.PlaceOrder(_cart, "Musteri@EXAMPLE.COM"); // büyük harfli

            var orders = _service.GetOrdersByCustomer("musteri@example.com"); // küçük harfli

            // Beklenti: 1 sipariş bulunmalı
            // Gerçek: 0 sipariş — BUG #10
            Assert.That(orders.Count, Is.EqualTo(1));
        }

        // ─────────────────────────────────────────────────────────────
        // TC-10 | GRAY BOX | FAIL BEKLENEN ← BUG #9
        // Amaç : "Shipped" durumundaki sipariş iptal edilememelidir.
        //        İç state makinesini bildiğimiz için bu geçişin hatalı olduğunu biliyoruz.
        //        BUG: CancelOrder Shipped durumunu kontrol etmiyor.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-10: Shipped sipariş iptal edilememelidir. BUG #9 nedeniyle FAIL.")]
        public void CancelOrder_ShippedOrder_ThrowsException_BUG9()
        {
            var product = new Product(6, "Ekran", 4000m, 3);
            _cart.AddItem(product, 1);
            var order = _service.PlaceOrder(_cart, "kargo@test.com");
            _service.ProcessPayment(order, 4000m);
            order.Status = OrderStatus.Shipped;

            // Beklenti: InvalidOperationException — kargodaki sipariş iptal edilemez
            // Gerçek: İptal ediliyor — BUG #9
            Assert.Throws<InvalidOperationException>(() =>
                _service.CancelOrder(order)
            );
        }

        // ─────────────────────────────────────────────────────────────
        // TC-11 | GRAY BOX | PASS BEKLENEN
        // Amaç : İskontosuz toplam tutarın doğru hesaplanması.
        //        Formülü (Price × Qty) biliyoruz → 2 × 350 = 700.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-11: İskontosuz toplam = Price × Qty. PASS bekleniyor.")]
        public void GetTotal_NoDiscount_ReturnsCorrectSum()
        {
            var p1 = new Product(7, "Kablo", 100m, 20);
            var p2 = new Product(8, "Hub",   250m, 10);
            _cart.AddItem(p1, 3); // 300
            _cart.AddItem(p2, 1); // 250

            var total = _cart.GetTotal();

            Assert.That(total, Is.EqualTo(550m));
        }

        // ─────────────────────────────────────────────────────────────
        // TC-12 | GRAY BOX | PASS BEKLENEN
        // Amaç : Negatif fiyatlı ürün oluşturulabilmeli mi? Hayır!
        //        Sınır değer analizi (boundary value).
        //        BUG #1'i doğrular: Product fiyat validasyonu yok.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-12: Negatif fiyatlı ürün oluşturulunca ArgumentException gelmeli. BUG #1 nedeniyle FAIL.")]
        public void Product_NegativePrice_ThrowsArgumentException_BUG1()
        {
            // Beklenti: Fiyat negatif ise ArgumentException
            // Gerçek: Sorunsuz oluşturuluyor — BUG #1
            Assert.Throws<ArgumentException>(() =>
                _ = new Product(99, "Hatalı Ürün", -500m, 5)
            );
        }

        // ─────────────────────────────────────────────────────────────
        // TC-17 | GRAY BOX | FAIL BEKLENEN ← BUG #2
        // Amaç : Negatif stok ile ürün oluşturulmamalı.
        //        BUG #2'yi doğrular: Product stok validasyonu yok.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-17: Negatif stok ile ürün oluşturulunca ArgumentException gelmeli. BUG #2 nedeniyle FAIL.")]
        public void Product_WhenStockIsNegative_ShouldThrowException()
        {
            // Beklenti: Stok negatif ise ArgumentException
            // Gerçek: Sorunsuz oluşturuluyor — BUG #2
            Assert.Throws<ArgumentException>(() =>
                _ = new Product(100, "Hatalı Stoklu Ürün", 100m, -1)
            );
        }
    }
}
