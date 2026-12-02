using TrainingService.Models;

namespace TrainingService.Repositories;

public interface ITrainingRepository
{
    Task<TrainingSession?> GetById(int id);
    Task<List<TrainingSession>> GetAll();
    Task<TrainingSession?> Update(int id, TrainingSession trainingSession);
    Task<TrainingSession?> Delete(int id);
}