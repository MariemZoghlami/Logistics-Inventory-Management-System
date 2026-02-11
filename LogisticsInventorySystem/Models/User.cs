namespace LogisticsInventorySystem.Models
{
    public class User
    {
        public int Id { get; set; }
        
        public string Name { get; set; }
        
        public string Email { get; set; }
        
        public string PasswordHash { get; set; }
        
        /// <summary>
        /// Role: "Operator" or "Manager"
        /// </summary>
        public string Role { get; set; }
    }
}
