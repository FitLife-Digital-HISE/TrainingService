using TrainingService.Models;

namespace TrainingService.Repositories;

public interface ITrainingDataRepository
{
    Task<TrainingData?> GetById(int id);
    Task<List<TrainingData>> GetAll();
    Task<TrainingData> Create(TrainingData trainingData);
    Task<TrainingData?> Update(int id, TrainingData trainingData);
    Task<TrainingData?> Delete(int id);
}