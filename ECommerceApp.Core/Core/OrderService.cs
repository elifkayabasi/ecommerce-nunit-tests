namespace ECommerceApp.Core.Core
{
    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Shipped,
        Delivered,
        Cancelled
    }

    public class Order
    {
        public Guid Id { get; } = Guid.NewGuid();
        public List<CartItem> Items { get; }
        public decimal TotalAmount { get; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; } = DateTime.UtcNow;
        public string CustomerEmail { get; }

        public Order(List<CartItem> items, decimal totalAmount, string customerEmail)
        {
            Items = items;
            TotalAmount = totalAmount;
            CustomerEmail = customerEmail;
            Status = OrderStatus.Pending;
        }
    }

    /// <summary>
    /// Sipariş servisi.
    /// BUG #7: PlaceOrder boş sepet kontrolü yapmıyor.
    /// BUG #8: ProcessPayment negatif tutarları kabul ediyor.
    /// BUG #9: CancelOrder yalnızca Pending durumunda iptale izin vermeli,
    ///         ama Shipped siparişi de iptal edebiliyor.
    /// </summary>
    public class OrderService
    {
        private readonly List<Order> _orders = new();

        /// <summary>
        /// Sepetten sipariş oluşturur.
        /// BUG #7: Boş sepet kontrolü yok — boş sepette sipariş oluşuyor.
        /// BUG #11: Minimum sipariş tutarı kontrolü yanlış (&lt; yerine &lt;= kullanılmalıydı).
        ///          total == minOrderAmount olduğunda da sipariş VERİLMELİ, ama bu bug nedeniyle
        ///          yalnızca total > minOrderAmount ise kabul ediliyor.
        ///          Doğrusu: if (total &lt; minOrderAmount) — sınır değer dahil edilmeli
        ///          Yazılan: if (total &lt;= minOrderAmount) — sınır değeri de reddediyor (BUG)
        /// </summary>
        public Order PlaceOrder(Cart cart, string customerEmail, decimal minOrderAmount = 0m)
        {
            if (string.IsNullOrWhiteSpace(customerEmail))
                throw new ArgumentException("Müşteri e-posta adresi boş olamaz.", nameof(customerEmail));

            // BUG #7: cart.IsEmpty kontrolü EKSİK
            // if (cart.IsEmpty) throw new InvalidOperationException("Sepet boş, sipariş verilemez.");

            var total = cart.GetTotal();

            // BUG #11: Minimum sipariş tutarı kontrolü YANLIŞ
            // Doğrusu: if (total < minOrderAmount) throw ...
            // Yazılan: <= kullanılmış → sınır değerde de exception fırlatılıyor
            if (minOrderAmount > 0 && total <= minOrderAmount)
                throw new InvalidOperationException(
                    $"Minimum sipariş tutarı {minOrderAmount:C2} olmalıdır. Sepet tutarı: {total:C2}");

            var order = new Order(cart.Items.ToList(), total, customerEmail);
            _orders.Add(order);
            cart.Clear();
            return order;
        }

        /// <summary>
        /// Ödeme işlemini gerçekleştirir.
        /// BUG #8: Ödeme tutarı negatif olabilir (validasyon eksik).
        /// </summary>
        public bool ProcessPayment(Order order, decimal paymentAmount)
        {
            // BUG #8: paymentAmount <= 0 kontrolü EKSİK
            // if (paymentAmount <= 0) throw new ArgumentException("Ödeme tutarı pozitif olmalıdır.");

            if (paymentAmount >= order.TotalAmount)
            {
                order.Status = OrderStatus.Confirmed;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Siparişi iptal eder.
        /// BUG #9: Shipped siparişleri de iptal edilebiliyor — sadece Pending/Confirmed iptal edilmeli.
        /// </summary>
        public void CancelOrder(Order order)
        {
            // BUG #9: Durum kontrolü yanlış — Shipped ve Delivered de iptal edilebiliyor
            if (order.Status == OrderStatus.Delivered)
                throw new InvalidOperationException("Teslim edilen sipariş iptal edilemez.");

            // Shipped kontrolü EKSİK — aşağıdaki satır yorum satırına alınmış
            // if (order.Status == OrderStatus.Shipped) throw new InvalidOperationException("...");

            order.Status = OrderStatus.Cancelled;
        }

        public IReadOnlyList<Order> GetAllOrders() => _orders.AsReadOnly();

        public Order? GetOrderById(Guid id) =>
            _orders.FirstOrDefault(o => o.Id == id);

        /// <summary>
        /// Müşteriye ait siparişleri döner.
        /// BUG #10: E-posta karşılaştırması büyük/küçük harf duyarlı — "user@test.com" ve "USER@TEST.COM" farklı müşteri sayılıyor.
        /// </summary>
        public List<Order> GetOrdersByCustomer(string customerEmail)
        {
            // BUG #10: StringComparison.OrdinalIgnoreCase kullanılmıyor
            return _orders.Where(o => o.CustomerEmail == customerEmail).ToList();
        }
    }
}
