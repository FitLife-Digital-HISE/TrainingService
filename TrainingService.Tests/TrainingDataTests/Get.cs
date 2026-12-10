using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TrainingService.Controllers;
using TrainingService.Models;
using TrainingService.Repositories;
using Moq;

namespace TrainingServiceTests;

[TestClass]
public sealed class GetTrainingData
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

    // GetById tests

    [TestMethod]
    public async Task GetById_ShouldReturnOkWhenTrainingDataExists()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingDataId)).ReturnsAsync(trainingData);

        // Act
        var result = await _trainingDataController.GetById(trainingDataId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task GetById_ShouldReturnTrainingData()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingDataId)).ReturnsAsync(trainingData);

        // Act
        var result = await _trainingDataController.GetById(trainingDataId);

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(trainingData, okResult.Value);
    }

    [TestMethod]
    public async Task GetById_ShouldReturnNotFoundWhenTrainingDataDoesNotExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingDataId))
            .ReturnsAsync((TrainingData?)null);

        // Act
        var result = await _trainingDataController.GetById(trainingDataId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task GetById_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingDataId))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingDataController.GetById(trainingDataId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task GetById_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingDataId)).ReturnsAsync(trainingData);

        // Act
        await _trainingDataController.GetById(trainingDataId);

        // Assert
        _mockRepository.Verify(r => r.GetById(trainingDataId), Times.Once);
    }

    // GetAll tests

    [TestMethod]
    public async Task GetAll_ShouldReturnOkWhenTrainingDataExists()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<TrainingData> { trainingData });

        // Act
        var result = await _trainingDataController.GetAll();

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnAllTrainingData()
    {
        // Arrange
        var trainingDataList = new List<TrainingData> { trainingData };

        _mockRepository.Setup(r => r.GetAll()).ReturnsAsync(trainingDataList);

        // Act
        var result = await _trainingDataController.GetAll();

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(trainingDataList, okResult.Value);
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnOkWithEmptyListWhenNoTrainingDataExists()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll()).ReturnsAsync(new List<TrainingData>());

        // Act
        var result = await _trainingDataController.GetAll();

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);

        var returnedTrainingData = okResult.Value as List<TrainingData>;

        Assert.IsNotNull(returnedTrainingData);
        Assert.AreEqual(0, returnedTrainingData.Count);
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll())
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingDataController.GetAll();

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task GetAll_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll()).ReturnsAsync(new List<TrainingData>());

        // Act
        await _trainingDataController.GetAll();

        // Assert
        _mockRepository.Verify(r => r.GetAll(), Times.Once);
    }
}