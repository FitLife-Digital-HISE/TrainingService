using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TrainingService.Controllers;
using TrainingService.Models;
using TrainingService.Repositories;
using Moq;

namespace TrainingServiceTests;

[TestClass]
public sealed class UpdateTrainingSession
{
    private Mock<ITrainingSessionRepository> _mockRepository;
    private Mock<ILogger<TrainingSessionController>> _mockLogger;
    private TrainingSessionController _trainingSessionController;

    private int trainingSessionId = 1;

    private TrainingSession trainingSession = new TrainingSession(
        1,
        1,
        1,
        "Strength Training",
        "Upper body workout",
        new DateTime(2026, 12, 3, 10, 0, 0),
        new DateTime(2026, 12, 3, 11, 0, 0),
        new List<TrainingData>()
    );

    // Common setup for all tests
    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<ITrainingSessionRepository>();
        _mockLogger = new Mock<ILogger<TrainingSessionController>>();

        _trainingSessionController = new TrainingSessionController(_mockLogger.Object, _mockRepository.Object);
    }

    [TestMethod]
    public async Task Update_ShouldReturnNoContentWhenTrainingSessionIsUpdated()
    {
        // Arrange
        _mockRepository.Setup(r => r.Update(trainingSessionId, trainingSession)).ReturnsAsync(trainingSession);

        // Act
        var result = await _trainingSessionController.Update(trainingSessionId, trainingSession);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnNotFoundWhenTrainingSessionDoesNotExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.Update(trainingSessionId, trainingSession)).ReturnsAsync((TrainingSession?)null);

        // Act
        var result = await _trainingSessionController.Update(trainingSessionId, trainingSession);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnBadRequestWhenIdDoesNotMatchTrainingSessionId()
    {
        // Arrange
        int wrongId = 2;

        // Act
        var result = await _trainingSessionController.Update(wrongId, trainingSession);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(r => r.Update(It.IsAny<int>(), It.IsAny<TrainingSession>()), Times.Never);
    }

    [TestMethod]
    public async Task Update_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.Update(trainingSessionId, trainingSession)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingSessionController.Update(trainingSessionId, trainingSession);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task Update_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.Update(trainingSessionId, trainingSession)).ReturnsAsync(trainingSession);

        // Act
        await _trainingSessionController.Update(trainingSessionId, trainingSession);

        // Assert
        _mockRepository.Verify(r => r.Update(trainingSessionId, trainingSession), Times.Once);
    }
}