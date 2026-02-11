namespace LogisticsInventorySystem.Models
{
    public class Shipment
    {
        public int Id { get; set; }
        
        public int OrderId { get; set; }
        
        public int ShippedFromWarehouseId { get; set; }
        
        public string ShippedTo { get; set; }
        
        public string Status { get; set; }

        // Navigation properties
        public Order Order { get; set; }
        public Warehouse ShippedFromWarehouse { get; set; }
    }
}
