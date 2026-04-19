namespace StockMaster.Domain.Entities;
public class Product
{
    public int Id { get; set; }
    public string SKU { get; set; } = string.Empty; // Example: "LAP-HP-001"
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}