namespace TrainingService.Models;

public class TrainingSession
{
    public int Id { get; set; }
    public int PersonalTrainingId { get; set; }
    public int MemberId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    
    public List<TrainingData> TrainingData { get; set; }
}