namespace _3EHIF_FinalProject;

using System;

public abstract class User
{
    public int Id { get; private set; }

    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; }
    public DateTime CreatedAt { get; set; }

#pragma warning disable CS8618
    protected User() { }
#pragma warning restore CS8618

    protected User(string username, string email, string passwordHash)
    {
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        CreatedAt = DateTime.UtcNow;
    }
}