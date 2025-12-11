public class Product
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
    public Guid CategoryId { get; set; }
}