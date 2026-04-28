using NUnit.Framework;
using ECommerceApp.Core.Core;

namespace ECommerceApp.Tests.UnitTests
{
    /// <summary>
    /// BLACK BOX Testler — yalnızca dışarıdan görünen davranışı test ediyoruz;
    /// iç implementasyonu bilmiyoruz.
    /// TC-06 → TC-08
    /// </summary>
    [TestFixture]
    [Category("BlackBoxTest")]
    public class BlackBoxTests
    {
        private OrderService _service = null!;
        private Cart _cart = null!;

        [SetUp]
        public void SetUp()
        {
            _service = new OrderService();
            _cart    = new Cart();
        }

        // ─────────────────────────────────────────────────────────────
        // TC-06 | BLACK BOX | FAIL BEKLENEN ← BUG #7
        // Amaç : Boş sepet ile sipariş verilince hata fırlatılmalı.
        //        Kullanıcı boş sepette sipariş verememelidir (sistemin dışarıya sunduğu sözleşme).
        //        BUG: PlaceOrder boş sepeti kontrol etmiyor.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-06: Boş sepette sipariş verilince InvalidOperationException gelmeli. BUG #7 nedeniyle FAIL.")]
        public void PlaceOrder_EmptyCart_ThrowsException_BUG7()
        {
            // _cart boş
            Assert.Throws<InvalidOperationException>(() =>
                _service.PlaceOrder(_cart, "test@example.com")
            );
        }

        // ─────────────────────────────────────────────────────────────
        // TC-07 | BLACK BOX | FAIL BEKLENEN ← BUG #8
        // Amaç : Negatif ödeme tutarı işleme alınmamalı — hata fırlatılmalı.
        //        Sistem dışarıdan görünüş itibarıyla negatif ödeme kabul etmemeli.
        //        BUG: ProcessPayment negatif değerleri kabul ediyor.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-07: Negatif ödeme tutarı işleme alınmamalı. BUG #8 nedeniyle FAIL.")]
        public void ProcessPayment_NegativeAmount_ThrowsException_BUG8()
        {
            var product = new Product(1, "Kulaklık", 500m, 3);
            _cart.AddItem(product, 1);
            var order = _service.PlaceOrder(_cart, "musteri@site.com");

            Assert.Throws<ArgumentException>(() =>
                _service.ProcessPayment(order, -100m)
            );
        }

        // ─────────────────────────────────────────────────────────────
        // TC-08 | BLACK BOX | PASS BEKLENEN
        // Amaç : Tam tutar ödendiğinde sipariş Confirmed durumuna geçmeli.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-08: Tam tutar ödenir → sipariş Confirmed olmalı. PASS bekleniyor.")]
        public void ProcessPayment_ExactAmount_SetsStatusConfirmed()
        {
            var product = new Product(10, "Klavye", 800m, 2);
            _cart.AddItem(product, 1);
            var order = _service.PlaceOrder(_cart, "bb@example.com");

            var result = _service.ProcessPayment(order, 800m);

            Assert.That(result, Is.True);
            Assert.That(order.Status, Is.EqualTo(OrderStatus.Confirmed));
        }
    }
}
