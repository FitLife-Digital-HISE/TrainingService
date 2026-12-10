using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TrainingService.Controllers;
using TrainingService.Models;
using TrainingService.Repositories;
using Moq;

namespace TrainingServiceTests;

[TestClass]
public sealed class DeleteTrainingData
{
    private Mock<ITrainingDataRepository> _mockRepository;
    private Mock<ITrainingSessionRepository> _mockTrainingSessionRepository;
    private Mock<ILogger<TrainingDataController>> _mockLogger;
    private TrainingDataController _trainingDataController;

    private int trainingDataId = 1;

    private TrainingData trainingData = new TrainingData(
        1,
        1,
        120,
        50,
        new DateTime(2026, 12, 3, 10, 0, 0),
        5,
        "Running"
    );

    // Common setup for all tests
    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<ITrainingDataRepository>();
        _mockTrainingSessionRepository = new Mock<ITrainingSessionRepository>();
        _mockLogger = new Mock<ILogger<TrainingDataController>>();

        _trainingDataController = new TrainingDataController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockTrainingSessionRepository.Object
        );
    }

    [TestMethod]
    public async Task Delete_ShouldReturnNoContentWhenTrainingDataIsDeleted()
    {
        // Arrange
        _mockRepository.Setup(r => r.Delete(trainingDataId)).ReturnsAsync(trainingData);

        // Act
        var result = await _trainingDataController.Delete(trainingDataId);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task Delete_ShouldReturnNotFoundWhenTrainingDataDoesNotExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.Delete(trainingDataId))
            .ReturnsAsync((TrainingData?)null);

        // Act
        var result = await _trainingDataController.Delete(trainingDataId);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Delete_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.Delete(trainingDataId))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingDataController.Delete(trainingDataId);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task Delete_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.Delete(trainingDataId)).ReturnsAsync(trainingData);

        // Act
        await _trainingDataController.Delete(trainingDataId);

        // Assert
        _mockRepository.Verify(r => r.Delete(trainingDataId), Times.Once);
    }
}