namespace _3EHIF_FinalProject;

public class Player : User
{
#pragma warning disable CS8618
    protected Player() { }
#pragma warning restore CS8618

    public Player(string username, string email, string passwordHash)
        : base(username, email, passwordHash)
    {
    }
}