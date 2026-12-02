using TrainingService.Models;

namespace TrainingService.Controllers;
public class TrainingRepository : ITrainingRepository
{
    private readonly List<TrainingSession> _trainings = new()
    {
        new TrainingSession {Id=1, PersonalTrainingId = 1, MemberId = 101, Title = "Personlig styrketræning", Description = "Fokus på styrke og muskelopbygning", Start = new DateTime(2026, 12, 3, 10, 0, 0), End = new DateTime(2026, 12, 3, 11, 0, 0), TrainingData = new List<TrainingData>() },
        new TrainingSession { Id = 2, PersonalTrainingId = 2, MemberId = 102, Title = "Konditionstræning", Description = "Fokus på kondition og udholdenhed", Start = new DateTime(2026, 12, 4, 12, 0, 0), End = new DateTime(2026, 12, 4, 13, 0, 0), TrainingData = new List<TrainingData>() },
        new TrainingSession { Id = 3, PersonalTrainingId = 3, MemberId = 103, Title = "Personlig fitness", Description = "Individuelt træningsprogram med fokus på hele kroppen", Start = new DateTime(2026, 12, 5, 14, 0, 0), End = new DateTime(2026, 12, 5, 15, 0, 0), TrainingData = new List<TrainingData>() },
        new TrainingSession { Id = 4, PersonalTrainingId = 1, MemberId = 104, Title = "Genoptræning", Description = "Let træning med fokus på mobilitet og stabilitet", Start = new DateTime(2026, 12, 6, 9, 0, 0), End = new DateTime(2026, 12, 6, 10, 0, 0), TrainingData = new List<TrainingData>() }
    };

    public async Task<TrainingSession> GetById(int id)
    { 
        TrainingSession trainingSession = await Task.FromResult(_trainings.FirstOrDefault(t => t.Id == id));
        return trainingSession;
    }

    public async Task<List<TrainingSession>> GetAll()
    {
        Task<List<TrainingSession>> trainingSessions = Task.FromResult(_trainings);
        return await trainingSessions;
    }
}