namespace _3EHIF_FinalProject;

public class Admin : User
{
#pragma warning disable CS8618
    protected Admin() { }
#pragma warning restore CS8618

    public Admin(string username, string email, string passwordHash)
        : base(username, email, passwordHash)
    {
    }
}