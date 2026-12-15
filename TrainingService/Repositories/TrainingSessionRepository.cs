
using MongoDB.Driver;
using TrainingService.Models;

namespace TrainingService.Repositories;

public class TrainingSessionRepository : ITrainingSessionRepository
{
    private IMongoCollection<TrainingSession> _collection;
    private readonly ILogger<TrainingSessionRepository> _logger;

    public TrainingSessionRepository(IConfiguration config, ILogger<TrainingSessionRepository> logger)
    {
        _logger = logger;
        
        string? connectionString = config["mongodb:ConnectionString"];
        string? databaseName = config["mongodb:DatabaseName"];

        MongoClient mongoClient = new MongoClient(connectionString);
        IMongoDatabase mongoDatabase = mongoClient.GetDatabase(databaseName);
        _collection = mongoDatabase.GetCollection<TrainingSession>("TrainingSessions");
    }

    public async Task<TrainingSession?> GetById(int id)
    {
        FilterDefinition<TrainingSession> filter = Builders<TrainingSession>.Filter.Eq(t => t.Id, id);
        TrainingSession? trainingSession = await _collection.Find(filter).FirstOrDefaultAsync();

        return trainingSession;
    }

    public async Task<List<TrainingSession>> GetAll()
    {
        FilterDefinition<TrainingSession> filter = Builders<TrainingSession>.Filter.Empty;
        List<TrainingSession> trainingSessions = await _collection.Find(filter).ToListAsync();

        return trainingSessions;
    }

    private static int _nextId = 1;
    public async Task<TrainingSession> Create(TrainingSession trainingSession)
    {
        try
        {
            trainingSession.Id = _nextId++;
            await _collection.InsertOneAsync(trainingSession);
            return trainingSession;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating training data");
            throw;
        }
    }

    public async Task<TrainingSession?> Update(int id, TrainingSession trainingSession)
    {
        FilterDefinition<TrainingSession> filter = Builders<TrainingSession>.Filter.Eq(t => t.Id, id);
        TrainingSession? existingTrainingSession = await _collection.Find(filter).FirstOrDefaultAsync();

        if (existingTrainingSession == null)
        {
            return null;
        }
        existingTrainingSession.PersonalTrainingId = trainingSession.PersonalTrainingId;
        existingTrainingSession.Title = trainingSession.Title;
        existingTrainingSession.Description = trainingSession.Description;
        existingTrainingSession.Start = trainingSession.Start;
        existingTrainingSession.End = trainingSession.End;

        await _collection.ReplaceOneAsync(filter, existingTrainingSession);
        return existingTrainingSession;
    }

    public async Task<TrainingSession?> Delete(int id)
    {
        FilterDefinition<TrainingSession> filter = Builders<TrainingSession>.Filter.Eq(t => t.Id, id);
        TrainingSession? trainingSession = await _collection.FindOneAndDeleteAsync(filter);

        return trainingSession;
    }
}
