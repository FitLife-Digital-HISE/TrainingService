
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TrainingService.Controllers;
using TrainingService.Models;
using TrainingService.Repositories;
using Moq;

namespace TrainingServiceTests;

[TestClass]
public sealed class UpdateTrainingData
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

    private TrainingSession trainingSession = new TrainingSession(
        1,
        1,
        "Personal Training",
        "Strength training",
        new DateTime(2026, 12, 3, 10, 0, 0),
        new DateTime(2026, 12, 3, 11, 0, 0)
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
    public async Task Update_ShouldReturnNoContentWhenTrainingDataIsUpdated()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);

        _mockRepository.Setup(r => r.Update(trainingDataId, trainingData))
            .ReturnsAsync(trainingData);

        // Act
        var result = await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnNotFoundWhenTrainingDataDoesNotExist()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);

        _mockRepository.Setup(r => r.Update(trainingDataId, trainingData))
            .ReturnsAsync((TrainingData?)null);

        // Act
        var result = await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnNotFoundWhenTrainingSessionDoesNotExist()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync((TrainingSession?)null);

        // Act
        var result = await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<TrainingData>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnInternalServerErrorWhenRepositoryThrowsException()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);

        _mockRepository.Setup(r => r.Update(trainingDataId, trainingData))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        Assert.IsInstanceOfType(result, typeof(StatusCodeResult));

        var statusCodeResult = result as StatusCodeResult;

        Assert.IsNotNull(statusCodeResult);
        Assert.AreEqual(500, statusCodeResult.StatusCode);
    }

    [TestMethod]
    public async Task Update_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);

        _mockRepository.Setup(r => r.Update(trainingDataId, trainingData))
            .ReturnsAsync(trainingData);

        // Act
        await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        _mockRepository.Verify(
            r => r.Update(trainingDataId, trainingData),
            Times.Once
        );
    }
}
