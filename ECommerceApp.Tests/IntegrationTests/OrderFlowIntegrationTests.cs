using NUnit.Framework;
using ECommerceApp.Core.Core;

namespace ECommerceApp.Tests.IntegrationTests
{
    /// <summary>
    /// INTEGRATION Testler — Cart + OrderService + Product birlikte çalışıyor.
    /// Uçtan uca kullanıcı akışlarını test ediyoruz.
    /// TC-13 → TC-16
    /// </summary>
    [TestFixture]
    [Category("IntegrationTest")]
    public class OrderFlowIntegrationTests
    {
        // ─────────────────────────────────────────────────────────────
        // TC-13 | INTEGRATION | PASS BEKLENEN
        // Amaç : Tam sipariş akışı — ürün ekle, sipariş ver, ödeme yap → Confirmed.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-13: Ürün seç → Sepete ekle → Sipariş ver → Ödeme yap → Confirmed. PASS bekleniyor.")]
        public void FullOrderFlow_HappyPath_OrderConfirmed()
        {
            // Arrange
            var product = new Product(1, "Akıllı Saat", 5000m, 10, "Giyilebilir");
            var cart    = new Cart();
            var service = new OrderService();

            // Act
            cart.AddItem(product, 2);                              // 10.000 TL
            var order = service.PlaceOrder(cart, "ali@test.com");
            var paid  = service.ProcessPayment(order, 10000m);

            // Assert
            Assert.That(paid, Is.True);
            Assert.That(order.Status, Is.EqualTo(OrderStatus.Confirmed));
            Assert.That(order.TotalAmount, Is.EqualTo(10000m));
            Assert.That(cart.IsEmpty, Is.True, "Sipariş sonrası sepet temizlenmeli.");
        }

        // ─────────────────────────────────────────────────────────────
        // TC-14 | INTEGRATION | FAIL BEKLENEN ← BUG #4
        // Amaç : Stok=0 ürünü sepete eklemek mümkün olmamalı.
        //        (Bu senaryoda "boş sepet" bug'ı (BUG #7) test edilmiyor.)
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-14: Stok=0 ürün sepete eklenememelidir. BUG #4 nedeniyle FAIL.")]
        public void OrderFlow_OutOfStockProduct_ShouldFail_BUG4()
        {
            var product = new Product(2, "Drone", 12000m, 0, "Elektronik"); // stok 0
            var cart    = new Cart();

            // Beklenti: Stok=0 ürün eklenince exception
            Assert.Throws<InvalidOperationException>(() => cart.AddItem(product, 1));
        }

        // ─────────────────────────────────────────────────────────────
        // TC-15 | INTEGRATION | PASS BEKLENEN
        // Amaç : Eksik ödeme yapılınca sipariş Pending kalmalı.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-15: Eksik ödeme → sipariş Pending kalmalı. PASS bekleniyor.")]
        public void OrderFlow_PartialPayment_OrderStaysPending()
        {
            var product = new Product(3, "Tablet", 8000m, 5);
            var cart    = new Cart();
            var service = new OrderService();

            cart.AddItem(product, 1);
            var order = service.PlaceOrder(cart, "can@test.com");
            var paid  = service.ProcessPayment(order, 4000m); // yarım ödeme

            Assert.That(paid, Is.False);
            Assert.That(order.Status, Is.EqualTo(OrderStatus.Pending));
        }

        // ─────────────────────────────────────────────────────────────
        // TC-16 | INTEGRATION | PASS BEKLENEN
        // Amaç : Birden fazla müşteri siparişi doğru filtrelenmeli.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-16: Farklı müşterilerin siparişleri karışmamalı. PASS bekleniyor.")]
        public void GetOrdersByCustomer_MultipleCustomers_ReturnsCorrectOrders()
        {
            var service = new OrderService();
            var p = new Product(4, "Şarj Aleti", 300m, 20);

            var cart1 = new Cart();
            cart1.AddItem(p, 1);
            service.PlaceOrder(cart1, "alice@test.com");

            var cart2 = new Cart();
            cart2.AddItem(p, 2);
            service.PlaceOrder(cart2, "bob@test.com");

            var aliceOrders = service.GetOrdersByCustomer("alice@test.com");
            var bobOrders   = service.GetOrdersByCustomer("bob@test.com");

            Assert.That(aliceOrders.Count, Is.EqualTo(1));
            Assert.That(bobOrders.Count,   Is.EqualTo(1));
        }
    }
}
