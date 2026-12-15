
using MongoDB.Driver;
using TrainingService.Models;

namespace TrainingService.Repositories;

public class PersonalTrainingRepository : IPersonalTrainingRepository
{
    private IMongoCollection<PersonalTraining> _collection;
    private readonly ILogger<PersonalTrainingRepository> _logger;

    public PersonalTrainingRepository(IConfiguration config, ILogger<PersonalTrainingRepository> logger)
    {
        _logger = logger;
        
        string? connectionString = config["mongodb:ConnectionString"];
        string? databaseName = config["mongodb:DatabaseName"];

        MongoClient mongoClient = new MongoClient(connectionString);
        IMongoDatabase mongoDatabase = mongoClient.GetDatabase(databaseName);
        _collection = mongoDatabase.GetCollection<PersonalTraining>("PersonalTrainings");
    }

    public async Task<PersonalTraining?> GetById(int id)
    {
        FilterDefinition<PersonalTraining> filter = Builders<PersonalTraining>.Filter.Eq(p => p.Id, id);
        PersonalTraining? personalTraining = await _collection.Find(filter).FirstOrDefaultAsync();

        return personalTraining;
    }

    public async Task<List<PersonalTraining>> GetAll()
    {
        FilterDefinition<PersonalTraining> filter = Builders<PersonalTraining>.Filter.Empty;
        List<PersonalTraining> personalTrainings = await _collection.Find(filter).ToListAsync();

        return personalTrainings;
    }
    
    private static int _nextId = 1;
    public async Task<PersonalTraining> Create(PersonalTraining personalTraining)
    {
        try
        {
            personalTraining.Id = _nextId++;
            await _collection.InsertOneAsync(personalTraining);
            return personalTraining;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating personal training");
            throw;
        }
    }

    public async Task<PersonalTraining?> Update(int id, PersonalTraining personalTraining)
    {
        FilterDefinition<PersonalTraining> filter = Builders<PersonalTraining>.Filter.Eq(p => p.Id, id);
        PersonalTraining? existingPersonalTraining = await _collection.Find(filter).FirstOrDefaultAsync();

        if (existingPersonalTraining == null)
        {
            return null;
        }

        existingPersonalTraining.Status = personalTraining.Status;
        existingPersonalTraining.MemberId = personalTraining.MemberId;
        existingPersonalTraining.CoachId = personalTraining.CoachId;
        existingPersonalTraining.DaysPerWeek = personalTraining.DaysPerWeek;
        existingPersonalTraining.Start = personalTraining.Start;
        existingPersonalTraining.End = personalTraining.End;
        existingPersonalTraining.Location = personalTraining.Location;

        await _collection.ReplaceOneAsync(filter, existingPersonalTraining);
        return existingPersonalTraining;
    }

    public async Task<PersonalTraining?> Delete(int id)
    {
        FilterDefinition<PersonalTraining> filter = Builders<PersonalTraining>.Filter.Eq(p => p.Id, id);
        PersonalTraining? personalTraining = await _collection.FindOneAndDeleteAsync(filter);

        return personalTraining;
    }
}
