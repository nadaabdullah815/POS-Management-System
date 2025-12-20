public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
    public Guid CategoryId { get; set; }
    public Product() { }
    public Product(string name, decimal price, string description, int quantity, Guid categoryId)
    {
        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        Description = description;
        Quantity = quantity;
        CategoryId = categoryId;
    }
}