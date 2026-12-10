using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TrainingService.Controllers;
using TrainingService.Models;
using TrainingService.Repositories;
using Moq;

namespace TrainingServiceTests;

[TestClass]
public sealed class CreateTrainingData
{
    private Mock<ITrainingDataRepository> _mockRepository;
    private Mock<ILogger<TrainingDataController>> _mockLogger;
    private TrainingDataController _trainingDataController;
    private Mock<ITrainingSessionRepository> _mockTrainingSessionRepository;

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
        _mockLogger = new Mock<ILogger<TrainingDataController>>();
        _mockTrainingSessionRepository = new Mock<ITrainingSessionRepository>();

        _trainingDataController = new TrainingDataController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockTrainingSessionRepository.Object
        );
    }

    [TestMethod]
    public async Task Create_ShouldReturnOkWhenTrainingDataIsCreated()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);
        
        _mockRepository.Setup(r => r.Create(trainingData)).ReturnsAsync(trainingData);

        // Act
        var result = await _trainingDataController.Create(trainingData);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task Create_ShouldReturnCreatedTrainingData()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);
        
        _mockRepository.Setup(r => r.Create(trainingData)).ReturnsAsync(trainingData);

        // Act
        var result = await _trainingDataController.Create(trainingData);

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(trainingData, okResult.Value);
    }

    [TestMethod]
    public async Task Create_ShouldReturnInternalServerErrorWhenRepositoryThrowsException()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);
        
        _mockRepository.Setup(r => r.Create(trainingData))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingDataController.Create(trainingData);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(StatusCodeResult));

        var statusCodeResult = result.Result as StatusCodeResult;

        Assert.IsNotNull(statusCodeResult);
        Assert.AreEqual(500, statusCodeResult.StatusCode);
    }

    [TestMethod]
    public async Task Create_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);
        
        _mockRepository.Setup(r => r.Create(trainingData)).ReturnsAsync(trainingData);

        // Act
        await _trainingDataController.Create(trainingData);

        // Assert
        _mockRepository.Verify(r => r.Create(trainingData), Times.Once);
    }
    
    [TestMethod]
    public async Task Create_ShouldReturnNotFoundWhenTrainingSessionDoesNotExist()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync((TrainingSession?)null);

        // Act
        var result = await _trainingDataController.Create(trainingData);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(
            r => r.Create(It.IsAny<TrainingData>()),
            Times.Never);
    }
}