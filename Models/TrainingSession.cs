namespace TrainingService.Models;

public class TrainingSession
{
    public TrainingSession(int id, int personalTrainingId, int memberId, string title, string description, DateTime start, DateTime end, List<TrainingData> trainingData)
    {
        Id = id;
        PersonalTrainingId = personalTrainingId;
        MemberId = memberId;
        Title = title;
        Description = description;
        Start = start;
        End = end;
        TrainingData = trainingData;
    }

    public int Id { get; set; }
    public int PersonalTrainingId { get; set; }
    public int MemberId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    
    public List<TrainingData> TrainingData { get; set; }
}