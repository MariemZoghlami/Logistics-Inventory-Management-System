namespace LogisticsInventorySystem.Models
{
    public class Inventory
    {
        public int Id { get; set; }
        
        public int ProductId { get; set; }
        
        public int WarehouseId { get; set; }
        
        public int Quantity { get; set; }

        // Navigation properties
        public Product Product { get; set; }
        public Warehouse Warehouse { get; set; }
    }
}
