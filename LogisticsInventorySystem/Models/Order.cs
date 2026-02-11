namespace LogisticsInventorySystem.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        public int ProductId { get; set; }
        
        public int WarehouseId { get; set; }
        
        public int Quantity { get; set; }
        
        public string Status { get; set; }
        
        public DateTime OrderDate { get; set; }

        // Navigation properties
        public Product Product { get; set; }
        public Warehouse Warehouse { get; set; }
        public ICollection<Shipment>? Shipments { get; set; }
    }
}
