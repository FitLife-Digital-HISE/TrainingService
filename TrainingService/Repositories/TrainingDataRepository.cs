using MongoDB.Driver;
using TrainingService.Models;

namespace TrainingService.Repositories;

public class TrainingDataRepository : ITrainingDataRepository
{
    private IMongoCollection<TrainingData> _collection;

    public TrainingDataRepository(IConfiguration config)
    {
        string? connectionString = config["mongodb:ConnectionString"];
        string? databaseName = config["mongodb:DatabaseName"];

        MongoClient mongoClient = new MongoClient(connectionString);
        IMongoDatabase mongoDatabase = mongoClient.GetDatabase(databaseName);
        _collection = mongoDatabase.GetCollection<TrainingData>("TrainingData");
    }

    public async Task<TrainingData?> GetById(int id)
    {
        var filter = Builders<TrainingData>.Filter.Eq(t => t.Id, id);
        TrainingData? trainingData = await _collection.Find(filter).FirstOrDefaultAsync();

        return trainingData;
    }

    public async Task<List<TrainingData>> GetAll()
    {
        var filter = Builders<TrainingData>.Filter.Empty;
        List<TrainingData> trainingData = await _collection.Find(filter).ToListAsync();

        return trainingData;
    }

    private static int _nextId = 1;
    public async Task<TrainingData> Create(TrainingData trainingData)
    {
        trainingData.Id = _nextId++;
        await _collection.InsertOneAsync(trainingData);
        return trainingData;
    }

    public async Task<TrainingData?> Update(int id, TrainingData trainingData)
    {
        var filter = Builders<TrainingData>.Filter.Eq(t => t.Id, id);
        TrainingData? existingTrainingData = await _collection.Find(filter).FirstOrDefaultAsync();

        if (existingTrainingData == null)
        {
            return null;
        }

        existingTrainingData.MemberId = trainingData.MemberId;
        existingTrainingData.TrainingSessionId = trainingData.TrainingSessionId;
        existingTrainingData.AveragePulse = trainingData.AveragePulse;
        existingTrainingData.Weight = trainingData.Weight;
        existingTrainingData.TimeOfDay = trainingData.TimeOfDay;
        existingTrainingData.Distance = trainingData.Distance;
        existingTrainingData.ExerciseType = trainingData.ExerciseType;

        await _collection.ReplaceOneAsync(filter, existingTrainingData);
        return existingTrainingData;
    }

    public async Task<TrainingData?> Delete(int id)
    {
        var filter = Builders<TrainingData>.Filter.Eq(t => t.Id, id);
        TrainingData? trainingData = await _collection.FindOneAndDeleteAsync(filter);

        return trainingData;
    }
}
