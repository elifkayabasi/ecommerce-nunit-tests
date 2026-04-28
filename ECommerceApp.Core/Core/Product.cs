namespace ECommerceApp.Core.Core
{
    /// <summary>
    /// Ürün modeli.
    /// BUG #1: Fiyat 0 veya negatif olabilir (Price setter'da validasyon yok).
    /// BUG #2: Stok negatif olabilir (Stock setter'da validasyon yok).
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // BUG #1: Fiyat negatif olabilir — validasyon eklenmemiş
        public decimal Price { get; set; }

        // BUG #2: Stok negatif olabilir
        public int Stock { get; set; }

        public string Category { get; set; } = string.Empty;

        public Product(int id, string name, decimal price, int stock, string category = "Genel")
        {
            Id = id;
            Name = name;
            Price = price;   // doğrulama yok
            Stock = stock;   // doğrulama yok
            Category = category;
        }

        /// <summary>
        /// Ürünün stokta olup olmadığını kontrol eder.
        /// Not: Stok 0 iken ürün stokta sayılmamalı; bu yüzden Stock > 0 kontrolü doğrudur.
        /// </summary>
        public bool IsAvailable() => Stock > 0;

        public override string ToString() =>
            $"[{Id}] {Name} - {Price:C2} (Stok: {Stock})";
    }
}
