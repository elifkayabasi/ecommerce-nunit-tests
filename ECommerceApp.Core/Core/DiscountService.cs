namespace ECommerceApp.Core.Core
{
    /// <summary>
    /// İndirim (Discount) servisi.
    /// BUG #3: discountPercent > 100 durumu kontrol edilmiyor.
    ///         %110 verilirse toplam negatif çıkabilir.
    /// BUG #3b: discountPercent negatif olabilir — negatif iskonto = zam anlamına gelir.
    /// </summary>
    public class DiscountService
    {
        /// <summary>
        /// Verilen tutara iskonto uygular ve net tutarı döner.
        /// Geçerli aralık: 0 ≤ discountPercent ≤ 100
        ///
        /// BUG #3: Üst sınır (>100) ve alt sınır (<0) kontrolü EKSİK.
        ///         Aşağıdaki satırlar yorum satırına alınmış:
        ///         // if (discountPercent < 0 || discountPercent > 100)
        ///         //     throw new ArgumentOutOfRangeException(nameof(discountPercent), "İskonto 0-100 arasında olmalıdır.");
        /// </summary>
        public decimal ApplyDiscount(decimal total, decimal discountPercent)
        {
            if (total < 0)
                throw new ArgumentException("Toplam tutar negatif olamaz.", nameof(total));

            // BUG #3: Geçersiz iskonto aralığı kontrolü EKSİK
            // if (discountPercent < 0 || discountPercent > 100)
            //     throw new ArgumentOutOfRangeException(nameof(discountPercent));

            return total * (1 - discountPercent / 100m);
        }

        /// <summary>
        /// Kupon koduna göre iskonto yüzdesi döner.
        /// Geçerli kuponlar: "INDIRIM10" → %10, "INDIRIM20" → %20, "SUMMER50" → %50
        /// BUG #3c: Geçersiz kupon kodu 0 döndürmeli ama exception fırlatılmıyor.
        /// </summary>
        public decimal GetDiscountPercent(string couponCode)
        {
            return couponCode switch
            {
                "INDIRIM10" => 10m,
                "INDIRIM20" => 20m,
                "SUMMER50"  => 50m,
                _           => 0m   // BUG #3c: Geçersiz kod exception yerine 0 dönüyor
            };
        }
    }
}
