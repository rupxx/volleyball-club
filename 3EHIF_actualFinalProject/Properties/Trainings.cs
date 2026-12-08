namespace _3EHIF_FinalProject;

public class Trainings
{
    public int Id { get; private set; }

    public DateTime Date { get; set; }
    public string Location { get; set; }

    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; }

#pragma warning disable CS8618
    protected Trainings() { }
#pragma warning restore CS8618

    public Trainings(DateTime date, string location, Trainer trainer)
    {
        Date = date;
        Location = location;
        Trainer = trainer;
        TrainerId = trainer.Id;
    }
}