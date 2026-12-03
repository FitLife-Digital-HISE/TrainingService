using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TrainingService.Controllers;
using TrainingService.Models;
using TrainingService.Repositories;
using Moq;

namespace TrainingServiceTests;

[TestClass]
public sealed class CreateTrainingSession
{
    private Mock<ITrainingRepository> _mockRepository;
    private Mock<ILogger<TrainingController>> _mockLogger;
    private TrainingController _controller;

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

    //setup for all tests
    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<ITrainingRepository>();
        _mockLogger = new Mock<ILogger<TrainingController>>();

        _controller = new TrainingController(
            _mockLogger.Object,
            _mockRepository.Object
        );
    }

    [TestMethod]
    public async Task Create_ShouldReturnOkWhenTrainingSessionIsCreated()
    {
        // Arrange
        _mockRepository.Setup(r => r.Create(trainingSession)).ReturnsAsync(trainingSession);

        // Act
        var result = await _controller.Create(trainingSession);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task Create_ShouldReturnCreatedTrainingSession()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Create(trainingSession)).ReturnsAsync(trainingSession);

        // Act
        var result = await _controller.Create(trainingSession);

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(trainingSession, okResult.Value);
    }

    [TestMethod]
    public async Task Create_ShouldReturnInternalServerErrorWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.Create(trainingSession)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.Create(trainingSession);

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
        _mockRepository.Setup(r => r.Create(trainingSession)).ReturnsAsync(trainingSession);

        // Act
        await _controller.Create(trainingSession);

        // Assert
        _mockRepository.Verify(r => r.Create(trainingSession), Times.Once
        );
    }
}