namespace TrainingService.Models;

public class TrainingData
{
    public int Id { get; set; }
    public int TrainingSessionId { get; set; }
    public double AvaragePulse { get; set; }
    public double Weight { get; set; }
    public DateTime TimeOfDay { get; set; }
    public double Distance { get; set; }
    public string ExerciseType { get; set; }
}