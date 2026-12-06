using TrainingService.Models;

namespace TrainingService.Repositories;

public interface ITrainingSessionRepository
{
    Task<TrainingSession?> GetById(int id);
    Task<List<TrainingSession>> GetAll();
    Task<TrainingSession> Create(TrainingSession trainingSession);
    Task<TrainingSession?> Update(int id, TrainingSession trainingSession);
    Task<TrainingSession?> Delete(int id);
}