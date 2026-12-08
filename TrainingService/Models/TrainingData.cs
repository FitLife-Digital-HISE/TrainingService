namespace TrainingService.Models;

public class TrainingData
{
    public TrainingData(int id, int? trainingSessionId, int memberId, double averagePulse, double weight, DateTime timeOfDay, double distance, string exerciseType)
    {
        Id = id;
        TrainingSessionId = trainingSessionId;
        MemberId = memberId;
        AveragePulse = averagePulse;
        Weight = weight;
        TimeOfDay = timeOfDay;
        Distance = distance;
        ExerciseType = exerciseType;
    }

    public int Id { get; set; }
    public int? TrainingSessionId { get; set; }
    
    public int MemberId { get; set; }
    public double AveragePulse { get; set; }
    public double Weight { get; set; }
    public DateTime TimeOfDay { get; set; }
    public double Distance { get; set; }
    public string ExerciseType { get; set; }
}