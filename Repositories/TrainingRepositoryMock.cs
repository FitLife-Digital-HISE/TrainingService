using TrainingService.Models;

namespace TrainingService.Repositories;
public class TrainingRepositoryMock : ITrainingRepository
{
    private readonly List<TrainingSession> _trainings = new()
    {
        new TrainingSession(1, 1, 101, "Personlig styrketræning", "Fokus på styrke og muskelopbygning", new DateTime(2026, 12, 3, 10, 0, 0), new DateTime(2026, 12, 3, 11, 0, 0), new List<TrainingData>()),
        new TrainingSession(2, 2, 102, "Konditionstræning", "Fokus på kondition og udholdenhed", new DateTime(2026, 12, 4, 12, 0, 0), new DateTime(2026, 12, 4, 13, 0, 0), new List<TrainingData>()),
        new TrainingSession(3, 3, 103, "Personlig fitness", "Individuelt træningsprogram med fokus på hele kroppen", new DateTime(2026, 12, 5, 14, 0, 0), new DateTime(2026, 12, 5, 15, 0, 0), new List<TrainingData>()),
        new TrainingSession(4, 1, 104, "Genoptræning", "Let træning med fokus på mobilitet og stabilitet", new DateTime(2026, 12, 6, 9, 0, 0), new DateTime(2026, 12, 6, 10, 0, 0), new List<TrainingData>())
    };

    public async Task<TrainingSession?> GetById(int id)
    { 
        TrainingSession? trainingSession = await Task.FromResult(_trainings.FirstOrDefault(t => t.Id == id));
        return trainingSession;
    }
    public async Task<List<TrainingSession>> GetAll()
    {
        return await Task.FromResult(_trainings);
    }
    
    public async Task<TrainingSession> Create(TrainingSession trainingSession)
    {
        _trainings.Add(trainingSession);
        return await Task.FromResult(trainingSession);
    }
    public async Task<TrainingSession?> Update(int id, TrainingSession trainingSession)
    {
        TrainingSession? existingTrainingSession = _trainings
            .FirstOrDefault(t => t.Id == id);

        if (existingTrainingSession == null)
        {
            return null;
        }
        existingTrainingSession.PersonalTrainingId = trainingSession.PersonalTrainingId;
        existingTrainingSession.MemberId = trainingSession.MemberId;
        existingTrainingSession.Title = trainingSession.Title;
        existingTrainingSession.Description = trainingSession.Description;
        existingTrainingSession.Start = trainingSession.Start;
        existingTrainingSession.End = trainingSession.End;
        existingTrainingSession.TrainingData = trainingSession.TrainingData;

        return await Task.FromResult(existingTrainingSession);
    }
    public async Task<TrainingSession?> Delete(int id)
    {
        TrainingSession? trainingSession = _trainings
            .FirstOrDefault(t => t.Id == id);

        if (trainingSession == null)
        {
            return null;
        }
        _trainings.Remove(trainingSession);
        return await Task.FromResult(trainingSession);
    }
    
}