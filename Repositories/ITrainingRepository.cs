using TrainingService.Models;

namespace TrainingService.Repositories;

public interface ITrainingRepository
{
    Task<TrainingSession?> GetById(int id);
    Task<List<TrainingSession>> GetAll();
}