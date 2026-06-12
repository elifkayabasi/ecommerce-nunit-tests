using NUnit.Framework;
using ECommerceApp.Core.Core;

namespace ECommerceApp.Tests.UnitTests
{
    /// <summary>
    /// WHITE BOX + Equivalence Partitioning + Boundary Value Analysis
    /// DiscountService için birim testler.
    /// TC-18 → TC-22
    /// </summary>
    [TestFixture]
    [Category("UnitTest")]
    public class DiscountServiceTests
    {
        private DiscountService _discountService = null!;

        [SetUp]
        public void SetUp()
        {
            _discountService = new DiscountService();
        }

        // ─────────────────────────────────────────────────────────────
        // TC-18 | WHITE BOX | PASS BEKLENEN
        // Teknik: EP (Geçerli Sınıf) + BVA (Alt Sınır = 0)
        // Amaç : %0 iskonto uygulandığında tutar değişmemeli.
        //        Geçerli aralık sınır değeri: discountPercent = 0
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-18: EP-Geçerli / BVA-Alt Sınır | %0 iskonto → tutar değişmez. PASS bekleniyor.")]
        public void ApplyDiscount_ZeroPercent_ReturnsSameTotal()
        {
            // EP: Geçerli sınıf (0 ≤ discountPercent ≤ 100)
            // BVA: Alt sınır = 0
            decimal result = _discountService.ApplyDiscount(1000m, 0m);

            Assert.That(result, Is.EqualTo(1000m));
        }

        // ─────────────────────────────────────────────────────────────
        // TC-19 | WHITE BOX | PASS BEKLENEN
        // Teknik: EP (Geçerli Sınıf — Orta Değer)
        // Amaç : %50 iskonto doğru hesaplanmalı → 1000 × 0.50 = 500
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-19: EP-Geçerli Orta | %50 iskonto → 500 TL. PASS bekleniyor.")]
        public void ApplyDiscount_FiftyPercent_ReturnsHalfTotal()
        {
            // EP: Geçerli sınıf, orta değer (discountPercent = 50)
            decimal result = _discountService.ApplyDiscount(1000m, 50m);

            Assert.That(result, Is.EqualTo(500m));
        }

        // ─────────────────────────────────────────────────────────────
        // TC-20 | WHITE BOX | PASS BEKLENEN
        // Teknik: EP (Geçerli Sınıf) + BVA (Üst Sınır = 100)
        // Amaç : %100 iskonto → sonuç 0 olmalı.
        //        Geçerli aralık üst sınır değeri: discountPercent = 100
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-20: EP-Geçerli / BVA-Üst Sınır | %100 iskonto → 0 TL. PASS bekleniyor.")]
        public void ApplyDiscount_HundredPercent_ReturnsZero()
        {
            // EP: Geçerli sınıf, üst sınır (discountPercent = 100)
            decimal result = _discountService.ApplyDiscount(1000m, 100m);

            Assert.That(result, Is.EqualTo(0m));
        }

        // ─────────────────────────────────────────────────────────────
        // TC-21 | WHITE BOX | FAIL BEKLENEN ← BUG #3
        // Teknik: EP (Geçersiz Sınıf) + BVA (Üst Sınır Aşımı = 101)
        // Amaç : %101 iskonto → ArgumentOutOfRangeException fırlatılmalı.
        //        BUG: Kontrol yok, negatif tutar dönüyor.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-21: EP-Geçersiz / BVA-Üst Sınır+1 | %101 iskonto → exception beklenir. BUG #3 nedeniyle FAIL.")]
        public void ApplyDiscount_OverHundredPercent_ThrowsException_BUG3()
        {
            // EP: Geçersiz sınıf (discountPercent > 100)
            // BVA: Üst sınır + 1 = 101
            // Beklenti: ArgumentOutOfRangeException
            // Gerçek: Exception yok, negatif tutar dönüyor → BUG #3
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _discountService.ApplyDiscount(1000m, 101m)
            );
        }

        // ─────────────────────────────────────────────────────────────
        // TC-22 | WHITE BOX | FAIL BEKLENEN ← BUG #3
        // Teknik: EP (Geçersiz Sınıf) + BVA (Alt Sınır Altı = -1)
        // Amaç : Negatif iskonto → ArgumentOutOfRangeException fırlatılmalı.
        //        BUG: Kontrol yok, negatif iskonto zam anlamına geliyor.
        // ─────────────────────────────────────────────────────────────
        [Test]
        [Description("TC-22: EP-Geçersiz / BVA-Alt Sınır-1 | Negatif iskonto → exception beklenir. BUG #3 nedeniyle FAIL.")]
        public void ApplyDiscount_NegativePercent_ThrowsException_BUG3()
        {
            // EP: Geçersiz sınıf (discountPercent < 0)
            // BVA: Alt sınır - 1 = -1
            // Beklenti: ArgumentOutOfRangeException
            // Gerçek: Exception yok, tutar artıyor → BUG #3
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _discountService.ApplyDiscount(1000m, -10m)
            );
        }
    }
}
