namespace _3EHIF_FinalProject;

public class Profiles
{
    public int Id { get; private set; }

    public int UserId { get; private set; }
    public User User { get; private set; }

    public string Phone { get; set; }
    public string Address { get; set; }

#pragma warning disable CS8618
    protected Profiles() { }
#pragma warning restore CS8618

    public Profiles(User user, string phone, string address)
    {
        User = user;
        UserId = user.Id;
        Phone = phone;
        Address = address;
    }
}