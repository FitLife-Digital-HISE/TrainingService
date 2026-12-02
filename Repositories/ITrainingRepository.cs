using TrainingService.Models;

namespace TrainingService.Controllers;

public interface ITrainingRepository
{
    Task<TrainingSession> GetById(int id);
    Task<List<TrainingSession>> GetAll();
}