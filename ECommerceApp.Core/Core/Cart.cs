namespace ECommerceApp.Core.Core
{
    /// <summary>
    /// Alışveriş sepeti.
    /// BUG #4: AddItem stok kontrolünü yapmıyor — stokta olmayan ürün sepete eklenebiliyor.
    /// BUG #5: RemoveItem bulunamayan ürünü sessizce görmezden geliyor, exception fırlatmıyor.
    /// BUG #6: GetTotal() iskonto hesabı yanlış (% yerine sabit değer çıkarıyor).
    /// </summary>
    public class Cart
    {
        private readonly List<CartItem> _items = new();

        public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

        /// <summary>
        /// Sepete ürün ekler.
        /// BUG #4: Stok kontrolü yapılmıyor — Stock=0 olan ürün de eklenebiliyor.
        /// </summary>
        public void AddItem(Product product, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Miktar 0'dan büyük olmalıdır.", nameof(quantity));

            // BUG #4: Stok kontrolü EKSİK — aşağıdaki satır yorum satırına alınmış
            // if (product.Stock < quantity) throw new InvalidOperationException("Yetersiz stok.");

            var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existing != null)
                existing.Quantity += quantity;
            else
                _items.Add(new CartItem(product, quantity));
        }

        /// <summary>
        /// Sepetten ürün çıkarır.
        /// BUG #5: Ürün bulunamazsa exception fırlatmak yerine sessizce devam ediyor.
        /// </summary>
        public void RemoveItem(int productId)
        {
            var item = _items.FirstOrDefault(i => i.Product.Id == productId);
            // BUG #5: item null ise hiçbir şey yapmıyor — istisna fırlatılmalıydı
            if (item != null)
                _items.Remove(item);
        }

        /// <summary>
        /// Toplam tutarı hesaplar.
        /// BUG #6: İskonto yüzde olarak değil, sabit 10 olarak çıkarılıyor.
        ///         Doğrusu: total * (1 - discountPercent/100)
        /// </summary>
        public decimal GetTotal(decimal discountPercent = 0)
        {
            var total = _items.Sum(i => i.Product.Price * i.Quantity);

            // BUG #6: İskonto hesabı yanlış — yüzde yerine sabit 10 çıkarıyor
            if (discountPercent > 0)
                total = total - 10; // YANLIŞ: total * (1 - discountPercent / 100) olmalı

            return total;
        }

        public int TotalItems => _items.Sum(i => i.Quantity);

        public void Clear() => _items.Clear();

        public bool IsEmpty => !_items.Any();
    }

    public class CartItem
    {
        public Product Product { get; }
        public int Quantity { get; set; }

        public CartItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }

        public decimal Subtotal => Product.Price * Quantity;
    }
}
