using System.Text.Json;

namespace TrainingService.Messaging;

public class UserDeletedEvent
{
    public int UserId { get; set; }
}