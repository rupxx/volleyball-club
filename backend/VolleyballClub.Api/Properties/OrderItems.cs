namespace _3EHIF_FinalProject;

public class OrderItems
{
    public int Id { get; private set; }

    public int OrderId { get; private set; }
    public Orders Order { get; private set; }

    public int ProductId { get; private set; }
    public Products Product { get; private set; }

    public int Quantity { get; private set; }

#pragma warning disable CS8618
    protected OrderItems() { }
#pragma warning restore CS8618

    public OrderItems(Orders order, Products product, int quantity)
    {
        Order = order;
        Product = product;

        OrderId = order.Id;
        ProductId = product.Id;

        Quantity = quantity;
    }
}