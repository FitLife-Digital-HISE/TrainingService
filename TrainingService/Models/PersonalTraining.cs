namespace TrainingService.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

public class PersonalTraining
{
    public PersonalTraining(int id, PtStatus status, int memberId, int coachId, int daysPerWeek, DateOnly start, DateOnly end, string location)
    {
        Id = id;
        Status = status;
        MemberId = memberId;
        CoachId = coachId;
        DaysPerWeek = daysPerWeek;
        Start = start;
        End = end;
        Location = location;
    }

    public int Id { get; set; }
    
    [BsonRepresentation(BsonType.String)]
    public PtStatus Status {get; set;}
    
    public int MemberId {get; set;}
    public int CoachId {get; set;}
    [Range(1, 7)]
    public int DaysPerWeek { get; set; }
    public DateOnly Start { get; set; }
    public DateOnly End { get; set; }
    public string Location { get; set; }

    public enum PtStatus
    {
        Pending,
        Accepted,
        Rejected
    }
}