using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TrainingService.Controllers;
using TrainingService.Models;
using TrainingService.Repositories;
using Moq;

namespace TrainingServiceTests;

[TestClass]
public sealed class DeleteTrainingSession
{
    private Mock<ITrainingSessionRepository> _mockRepository;
    private Mock<IPersonalTrainingRepository> _mockPersonalTrainingRepository;
    private Mock<ILogger<TrainingSessionController>> _mockLogger;
    private TrainingSessionController _trainingSessionController;

    private int trainingSessionId = 1;

    private TrainingSession trainingSession = new TrainingSession(
        1,
        1,
        "Strength Training",
        "Upper body workout",
        new DateTime(2026, 12, 3, 10, 0, 0),
        new DateTime(2026, 12, 3, 11, 0, 0)
    );

    // Common setup for all tests
    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<ITrainingSessionRepository>();
        _mockPersonalTrainingRepository = new Mock<IPersonalTrainingRepository>();
        _mockLogger = new Mock<ILogger<TrainingSessionController>>();

        _trainingSessionController = 
            new TrainingSessionController(
                _mockLogger.Object,
                _mockRepository.Object,
                _mockPersonalTrainingRepository.Object);
    }

    [TestMethod]
    public async Task Delete_ShouldReturnNoContentWhenTrainingSessionIsDeleted()
    {
        // Arrange
        _mockRepository.Setup(r => r.Delete(trainingSessionId)).ReturnsAsync(trainingSession);

        // Act
        var result = await _trainingSessionController.Delete(trainingSessionId);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task Delete_ShouldReturnNotFoundWhenTrainingSessionDoesNotExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.Delete(trainingSessionId)).ReturnsAsync((TrainingSession?)null);

        // Act
        var result = await _trainingSessionController.Delete(trainingSessionId);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Delete_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.Delete(trainingSessionId)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingSessionController.Delete(trainingSessionId);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task Delete_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.Delete(trainingSessionId)).ReturnsAsync(trainingSession);

        // Act
        await _trainingSessionController.Delete(trainingSessionId);

        // Assert
        _mockRepository.Verify(r => r.Delete(trainingSessionId), Times.Once);
    }
}