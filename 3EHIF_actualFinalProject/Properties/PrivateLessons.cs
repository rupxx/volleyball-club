namespace _3EHIF_FinalProject;

using System;

public class PrivateLessons
{
    public int Id { get; private set; }

    public int UserId { get; private set; }
    public Player User { get; private set; }

    public int TrainerId { get; private set; }
    public Trainer Trainer { get; private set; }

    public DateTime Date { get; private set; }
    public string Status { get; set; }

#pragma warning disable CS8618
    protected PrivateLessons() { }
#pragma warning restore CS8618

    public PrivateLessons(Player user, Trainer trainer, DateTime date, string status)
    {
        User = user;
        Trainer = trainer;

        UserId = user.Id;
        TrainerId = trainer.Id;

        Date = date;
        Status = status;
    }
}