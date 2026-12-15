using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using TrainingService.Repositories;

namespace TrainingService.Messaging;

public class RabbitMqConsumer : BackgroundService
{
    private readonly RabbitMqConnection _rabbitMqConnection;
    private readonly IServiceScopeFactory _scopeFactory;

    public RabbitMqConsumer(RabbitMqConnection rabbitMqConnection, IServiceScopeFactory scopeFactory)
    {
        _rabbitMqConnection = rabbitMqConnection;
        _scopeFactory = scopeFactory;
    }
    

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        await using var connection =
            await _rabbitMqConnection.CreateConnectionAsync();

        await using var channel =
            await connection.CreateChannelAsync();
        
        await channel.ExchangeDeclareAsync(
            exchange: "fitlife",
            type: ExchangeType.Direct,
            durable: true);
        
        await channel.QueueDeclareAsync(
            queue: "training.user.delete",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);
        
        await channel.QueueBindAsync(
            queue: "training.user.delete",
            exchange: "fitlife",
            routingKey: "user/delete");
        
        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                Console.WriteLine($"Received message: {message}");

                var userDeletedEvent =
                    JsonSerializer.Deserialize<UserDeletedEvent>(message);

                if (userDeletedEvent == null)
                {
                    await channel.BasicNackAsync(
                        deliveryTag: ea.DeliveryTag,
                        multiple: false,
                        requeue: false);

                    return;
                }

                using var scope = _scopeFactory.CreateScope();

                var trainingDataRepository =
                    scope.ServiceProvider.GetRequiredService<ITrainingDataRepository>();

                var trainingSessionRepository =
                    scope.ServiceProvider.GetRequiredService<ITrainingSessionRepository>();

                var personalTrainingRepository =
                    scope.ServiceProvider.GetRequiredService<IPersonalTrainingRepository>();

                var userId = userDeletedEvent.UserId;

                var personalTrainings = await personalTrainingRepository.GetAll();

                var userPersonalTrainings = personalTrainings
                    .Where(pt => pt.MemberId == userId)
                    .ToList();

                var userPersonalTrainingIds = userPersonalTrainings
                    .Select(pt => pt.Id)
                    .ToList();

                var trainingSessions = await trainingSessionRepository.GetAll();

                var userTrainingSessions = trainingSessions
                    .Where(s => userPersonalTrainingIds.Contains(s.PersonalTrainingId))
                    .ToList();

                var userTrainingSessionIds = userTrainingSessions
                    .Select(s => s.Id)
                    .ToList();

                var trainingData = await trainingDataRepository.GetAll();

                var userTrainingData = trainingData
                    .Where(d => userTrainingSessionIds.Contains(d.TrainingSessionId))
                    .ToList();

                foreach (var data in userTrainingData)
                {
                    await trainingDataRepository.Delete(data.Id);
                }

                foreach (var session in userTrainingSessions)
                {
                    await trainingSessionRepository.Delete(session.Id);
                }

                foreach (var personalTraining in userPersonalTrainings)
                {
                    await personalTrainingRepository.Delete(personalTraining.Id);
                }

                await channel.BasicAckAsync(
                    deliveryTag: ea.DeliveryTag,
                    multiple: false);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Invalid JSON: {ex.Message}");

                await channel.BasicNackAsync(
                    deliveryTag: ea.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing message: {ex.Message}");

                await channel.BasicNackAsync(
                    deliveryTag: ea.DeliveryTag,
                    multiple: false,
                    requeue: true);
            }
        };

        await channel.BasicConsumeAsync(
            queue: "training.user.delete",
            autoAck: false,
            consumer: consumer);
        
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}