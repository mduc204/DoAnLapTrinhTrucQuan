namespace DoAnLapTrinhTrucQuan.Models
{
    internal enum Area { Indoor, Garden, AirConditioned }
    internal enum TableState { Empty, Serving, Cleaning, Locked }

    internal sealed class DiningTable(
        string id, int seats, Area area, TableState state,
        string note = "Sẵn sàng đón khách", Order? order = null)
    {
        public string Id { get; } = id;
        public int Seats { get; } = seats;
        public Area Area { get; } = area;
        public TableState State { get; set; } = state;
        public string Note { get; set; } = note;
        public Order? Order { get; set; } = order;
    }

    internal sealed record Order(string Code, DateTime CreatedAt, int Guests, OrderLine[] Lines, string Voucher = "", int Revision = 0, decimal Discount = 0)
    {
        public KitchenBatch[] Kitchen { get; init; } = [];
        public string OpenedAt => CreatedAt.ToString("HH:mm");
        public decimal Subtotal => Lines.Sum(line => line.Amount);
        public decimal DiscountAmount => Discount;
        public decimal Total => Subtotal - DiscountAmount;
    }

    internal sealed record KitchenBatch(int DetailId, string Name, int Quantity, int Stage, string Note);

    internal sealed record OrderLine(string Name, int Quantity, decimal UnitPrice, string ProductId = "", string Note = "")
    {
        public decimal Amount => Quantity * UnitPrice;
    }
}
