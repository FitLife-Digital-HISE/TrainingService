namespace TrainingService.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
public class User
{
    public User(int id, string name, string email, int telephone, Roles role)
    {
        Id = id;
        Name = name;
        Email = email;
        Telephone = telephone;
        Role = role;
    }
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public int Telephone { get; set; }
    [BsonRepresentation(BsonType.String)]
    public Roles Role { get; set; }
    public enum Roles
    {
        Coach,
        Member
    } 
}


