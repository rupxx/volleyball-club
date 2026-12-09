namespace _3EHIF_FinalProject;

public class Products
{
    public int Id { get; private set; }

    public string Name { get; set; }
    public double Price { get; set; }
    public string Category { get; set; }
    public int Stock { get; set; }

#pragma warning disable CS8618
    protected Products() { }
#pragma warning restore CS8618

    public Products(string name, double price, string category, int stock)
    {
        Name = name;
        Price = price;
        Category = category;
        Stock = stock;
    }
}