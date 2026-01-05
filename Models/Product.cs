public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
    public Guid CategoryId { get; set; }
    public Product() { }
    public Product(string name, decimal purchasePrice, decimal salePrice, string description, int quantity, Guid categoryId)
    {
        Id = Guid.NewGuid();
        Name = name;
        PurchasePrice = purchasePrice;
        SalePrice = salePrice;
        Description = description;
        Quantity = quantity;
        CategoryId = categoryId;
    }
}