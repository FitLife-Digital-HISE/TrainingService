using TrainingService.Models;

namespace TrainingService.Repositories;

public interface IPersonalTrainingRepository
{
    Task<PersonalTraining?> GetById(int id);
    Task<List<PersonalTraining>> GetAll();
    Task<PersonalTraining> Create(PersonalTraining personalTraining);
    Task<PersonalTraining?> Update(int id, PersonalTraining personalTraining);
    Task<PersonalTraining?> Delete(int id);
}