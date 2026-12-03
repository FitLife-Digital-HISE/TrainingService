namespace TrainingService.Models;

public class TrainingData
{
    public TrainingData(int id, int trainingSessionId, double avaragePulse, double weight, DateTime timeOfDay, double distance, string exerciseType)
    {
        Id = id;
        TrainingSessionId = trainingSessionId;
        AvaragePulse = avaragePulse;
        Weight = weight;
        TimeOfDay = timeOfDay;
        Distance = distance;
        ExerciseType = exerciseType;
    }

    public int Id { get; set; }
    public int TrainingSessionId { get; set; }
    public double AvaragePulse { get; set; }
    public double Weight { get; set; }
    public DateTime TimeOfDay { get; set; }
    public double Distance { get; set; }
    public string ExerciseType { get; set; }
}