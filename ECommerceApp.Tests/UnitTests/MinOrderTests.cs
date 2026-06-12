using NUnit.Framework;
using ECommerceApp.Core.Core;

namespace ECommerceApp.Tests.UnitTests
{
    /// <summary>
    /// BLACK BOX + Boundary Value Analysis
    /// Minimum sipariş tutarı (minOrderAmount) kontrolü testleri.
    /// TC-23 → TC-25
    /// </summary>
    [TestFixture]
    [Category("BlackBoxTest")]
    public class MinOrderTests
    {
        private OrderService _service = null!;
        private Cart _cart = null!;
        private Product _product = null!;

        [SetUp]
        public void SetUp()
        {
            _service = new OrderService();
            _cart    = new Cart();
            // Ürün: birim fiyat 100 TL, stok 50
            _product = new Product(1, "Test Ürünü", 100m, 50, "Genel");
        }

        // ─────────────────────────────────────────────────────────────
        // TC-23 | BLACK BOX | PASS BEKLENEN
        // Teknik: BVA (Alt Sınır - 1)
        // Amaç : Sepet tutarı min'den az ise sipariş verilememeli.
        //        minOrderAmount = 500, sepet = 499 → exception beklenir.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-23: BVA-Alt Sınır-1 | Sepet(499) < min(500) → InvalidOperationException. PASS bekleniyor.")]
        public void PlaceOrder_BelowMinAmount_ThrowsException()
        {
            // BVA: Sınır değerin hemen altı (499 TL → min 500 TL)
            _cart.AddItem(_product, 4); // 4 × 100 = 400 TL — 500'ün altı

            // Hem BUG #11'deki <= ile de, doğru < ile de exception fırlatılır
            Assert.Throws<InvalidOperationException>(() =>
                _service.PlaceOrder(_cart, "musteri@test.com", minOrderAmount: 500m)
            );
        }

        // ─────────────────────────────────────────────────────────────
        // TC-24 | BLACK BOX | FAIL BEKLENEN ← BUG #11
        // Teknik: BVA (Tam Sınır Değeri)
        // Amaç : Sepet tutarı min'e TAM EŞİT olduğunda sipariş verilebilmeli.
        //        minOrderAmount = 500, sepet = 500 → sipariş KABUL edilmeli.
        //        BUG #11: <= kullandığı için 500 de reddediliyor!
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-24: BVA-Tam Sınır | Sepet(500) = min(500) → sipariş kabul edilmeli. BUG #11 nedeniyle FAIL.")]
        public void PlaceOrder_ExactMinAmount_ShouldSucceed_BUG11()
        {
            // BVA: Tam sınır değeri (500 TL = minOrderAmount 500 TL)
            // Beklenti: Sipariş oluşturulmalı (exception YOK)
            // Gerçek: BUG #11 nedeniyle exception fırlatılıyor
            _cart.AddItem(_product, 5); // 5 × 100 = 500 TL (tam eşit)

            Assert.DoesNotThrow(() =>
                _service.PlaceOrder(_cart, "musteri@test.com", minOrderAmount: 500m)
            );
        }

        // ─────────────────────────────────────────────────────────────
        // TC-25 | BLACK BOX | PASS BEKLENEN
        // Teknik: BVA (Alt Sınır + 1)
        // Amaç : Sepet tutarı min'den fazla olduğunda sipariş verilebilmeli.
        //        minOrderAmount = 500, sepet = 501 → sipariş KABUL edilmeli.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-25: BVA-Alt Sınır+1 | Sepet(600) > min(500) → sipariş kabul edilmeli. PASS bekleniyor.")]
        public void PlaceOrder_AboveMinAmount_ShouldSucceed()
        {
            // BVA: Sınır değerin hemen üstü (600 TL → min 500 TL)
            _cart.AddItem(_product, 6); // 6 × 100 = 600 TL — 500'ün üstü

            Order? order = null;
            Assert.DoesNotThrow(() =>
                order = _service.PlaceOrder(_cart, "musteri@test.com", minOrderAmount: 500m)
            );

            Assert.That(order, Is.Not.Null);
            Assert.That(order!.TotalAmount, Is.EqualTo(600m));
        }
    }
}
