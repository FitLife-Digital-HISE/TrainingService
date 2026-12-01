namespace TrainingService.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class PersonalTraining
{
    public int Id { get; set; }
    
    [BsonRepresentation(BsonType.String)]
    public PTStatus Status {get; set;} = PTStatus.Pending;
    public int DaysPerWeek { get; set; }
    public DateOnly Start { get; set; }
    public DateOnly End { get; set; }
    public string Location { get; set; }

    public enum PTStatus
    {
        Pending,
        Accepted,
        Rejected
    }
}