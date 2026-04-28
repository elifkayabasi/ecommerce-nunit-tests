using NUnit.Framework;
using ECommerceApp.Core.Core;

namespace ECommerceApp.Tests.UnitTests
{
    /// <summary>
    /// WHITE BOX (Birim) Testler — iç implementasyonu bilerek test ediyoruz.
    /// TC-01 → TC-05
    /// </summary>
    [TestFixture]
    [Category("UnitTest")]
    public class CartUnitTests
    {
        private Cart _cart = null!;
        private Product _productInStock = null!;
        private Product _productOutOfStock = null!;

        [SetUp]
        public void SetUp()
        {
            _cart = new Cart();
            _productInStock    = new Product(1, "Laptop", 15000m, 5, "Elektronik");
            _productOutOfStock = new Product(2, "Telefon", 9000m, 0, "Elektronik"); // stok yok
        }

        // ─────────────────────────────────────────────────────────────
        // TC-01 | WHITE BOX | PASS BEKLENEN
        // Amaç : Geçerli ürün sepete eklendiğinde miktar doğru olmalı
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-01: Geçerli ürün sepete eklendiğinde CartItem listesine eklenir.")]
        public void AddItem_ValidProduct_AddsToCart()
        {
            _cart.AddItem(_productInStock, 2);

            Assert.That(_cart.TotalItems, Is.EqualTo(2));
            Assert.That(_cart.Items.Count, Is.EqualTo(1));
        }

        // ─────────────────────────────────────────────────────────────
        // TC-02 | WHITE BOX | FAIL BEKLENEN ← BUG #4
        // Amaç : Stokta olmayan ürün sepete eklenememelidir.
        //        Ama AddItem stok kontrolü yapmadığı için exception fırlatmıyor.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-02: Stok=0 ürün eklendiğinde InvalidOperationException fırlatılmalı. BUG #4 nedeniyle FAIL.")]
        public void AddItem_OutOfStockProduct_ThrowsException_BUG4()
        {
            // Beklenti: Stok=0 ürün eklenince exception gelsin
            // Gerçek: Exception gelmiyor — BUG #4
            Assert.Throws<InvalidOperationException>(() =>
                _cart.AddItem(_productOutOfStock, 1)
            );
        }

        // ─────────────────────────────────────────────────────────────
        // TC-03 | WHITE BOX | FAIL BEKLENEN ← BUG #6
        // Amaç : %20 iskonto uygulandığında toplam doğru hesaplanmalı.
        //        GetTotal(20) → 30000 * 0.80 = 24000 olmalı.
        //        BUG: 30000 - 10 = 29990 döndürüyor.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-03: %20 iskontolu toplam doğru hesaplanmalı. BUG #6 nedeniyle FAIL.")]
        public void GetTotal_WithDiscount_CalculatesCorrectly_BUG6()
        {
            _cart.AddItem(_productInStock, 2); // 2 × 15000 = 30000

            var discountedTotal = _cart.GetTotal(discountPercent: 20);

            // Doğru hesap: 30000 * (1 - 20/100) = 24000
            Assert.That(discountedTotal, Is.EqualTo(24000m));
            // BUG #6: 30000 - 10 = 29990 döner → test FAIL
        }

        // ─────────────────────────────────────────────────────────────
        // TC-04 | WHITE BOX | FAIL BEKLENEN ← BUG #5
        // Amaç : Sepette olmayan bir ürünü çıkarmak InvalidOperationException fırlatmalı.
        //        BUG: Sessizce devam ediyor.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-04: Olmayan ürün çıkarılınca exception fırlatılmalı. BUG #5 nedeniyle FAIL.")]
        public void RemoveItem_NonExistentProduct_ThrowsException_BUG5()
        {
            Assert.Throws<InvalidOperationException>(() =>
                _cart.RemoveItem(999) // Sepette 999 id'li ürün yok
            );
        }

        // ─────────────────────────────────────────────────────────────
        // TC-05 | WHITE BOX | PASS BEKLENEN
        // Amaç : Sıfır veya negatif miktar ile ürün eklenince ArgumentException gelmeli.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-05: Sıfır miktar ile ürün eklenince ArgumentException fırlatılmalı.")]
        public void AddItem_ZeroQuantity_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                _cart.AddItem(_productInStock, 0)
            );
        }
    }
}
