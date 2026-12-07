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
    private Mock<ILogger<TrainingDataController>> _mockLogger;
    private TrainingDataController _trainingDataController;

    private int trainingDataId = 1;

    private TrainingData trainingData = new TrainingData(
        1,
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
        _mockLogger = new Mock<ILogger<TrainingDataController>>();

        _trainingDataController = new TrainingDataController(
            _mockLogger.Object,
            _mockRepository.Object
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnNoContentWhenTrainingDataIsUpdated()
    {
        // Arrange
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
        _mockRepository.Setup(r => r.Update(trainingDataId, trainingData))
            .ReturnsAsync((TrainingData?)null);

        // Act
        var result = await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnBadRequestWhenIdDoesNotMatchTrainingDataId()
    {
        // Arrange
        int wrongId = 2;

        // Act
        var result = await _trainingDataController.Update(wrongId, trainingData);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<TrainingData>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.Update(trainingDataId, trainingData))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task Update_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.Update(trainingDataId, trainingData))
            .ReturnsAsync(trainingData);

        // Act
        await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        _mockRepository.Verify(r => r.Update(trainingDataId, trainingData), Times.Once);
    }
}