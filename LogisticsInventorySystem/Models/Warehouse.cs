namespace LogisticsInventorySystem.Models
{
    public class Warehouse
    {
        public int Id { get; set; }
        
        public string Name { get; set; }
        
        public string Location { get; set; }

        // Navigation properties
        public ICollection<Inventory>? Inventories { get; set; }
        public ICollection<Order>? Orders { get; set; }
        public ICollection<Shipment>? Shipments { get; set; }
    }
}
