public class Category
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; }
    public List<Product> Products { get; set; }
    public Category()
    {
        Products = new List<Product>();
    }
    public Category(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }
}