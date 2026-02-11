namespace LogisticsInventorySystem.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        public string Name { get; set; }
        
        public string SKU { get; set; }
        
        public string Description { get; set; }
        
        public decimal Price { get; set; }
        
        public int Quantity { get; set; }

        // Navigation properties
        public ICollection<Inventory>? Inventories { get; set; }
        public ICollection<Order>? Orders { get; set; }
    }
}
