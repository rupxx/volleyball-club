namespace _3EHIF_FinalProject;

using System;

public class Matches
{
    public int Id { get; private set; }

    public DateTime Date { get; set; }
    public string Opponent { get; set; }
    public string Location { get; set; }

#pragma warning disable CS8618
    protected Matches() { }
#pragma warning restore CS8618

    public Matches(DateTime date, string opponent, string location)
    {
        Date = date;
        Opponent = opponent;
        Location = location;
    }
}