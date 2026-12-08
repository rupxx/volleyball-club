namespace _3EHIF_FinalProject;

using System;
using System.Collections.Generic;

public class Orders
{
    public int Id { get; private set; }

    public int UserId { get; private set; }
    public Player User { get; private set; }

    public DateTime Date { get; private set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;  // ← neu hinzufügen

    public double TotalPrice { get; private set; }

    public List<OrderItems> Items { get; private set; } = new();

#pragma warning disable CS8618
    protected Orders() { }
#pragma warning restore CS8618

    public Orders(Player user, double totalPrice)
    {
        User = user;
        UserId = user.Id;
        TotalPrice = totalPrice;
        Date = DateTime.UtcNow;
    }
}