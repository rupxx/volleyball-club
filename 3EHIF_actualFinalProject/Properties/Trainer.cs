namespace _3EHIF_FinalProject;

public class Trainer : User
{
    public double Discount { get; set; }

#pragma warning disable CS8618
    protected Trainer() { }
#pragma warning restore CS8618

    public Trainer(string username, string email, string passwordHash, double discount)
        : base(username, email, passwordHash)
    {
        Discount = discount;
    }
}