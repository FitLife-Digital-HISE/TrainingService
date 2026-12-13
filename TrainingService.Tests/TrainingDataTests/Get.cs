using System.Security.Claims;
using Microsoft.AspNetCore.Http;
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
    private Mock<IPersonalTrainingRepository> _mockPersonalTrainingRepository;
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

    private PersonalTraining personalTraining = new PersonalTraining(
        1,
        PersonalTraining.PtStatus.Accepted,
        1,
        2,
        3,
        new DateOnly(2026, 12, 1),
        new DateOnly(2027, 3, 1),
        "Aarhus"
    );

    // Common setup for all tests
    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<ITrainingDataRepository>();
        _mockTrainingSessionRepository = new Mock<ITrainingSessionRepository>();
        _mockPersonalTrainingRepository = new Mock<IPersonalTrainingRepository>();
        _mockLogger = new Mock<ILogger<TrainingDataController>>();

        _trainingDataController = new TrainingDataController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockTrainingSessionRepository.Object,
            _mockPersonalTrainingRepository.Object
        );

        _trainingDataController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(
                    new ClaimsIdentity(new[]
                    {
                        new Claim("UserId", "1"),
                        new Claim(ClaimTypes.Role, "Member")
                    }, "TestAuth"))
            }
        };

        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);

        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync(personalTraining);

        _mockPersonalTrainingRepository
            .Setup(r => r.GetAll())
            .ReturnsAsync(new List<PersonalTraining> { personalTraining });

        _mockTrainingSessionRepository
            .Setup(r => r.GetAll())
            .ReturnsAsync(new List<TrainingSession> { trainingSession });
    }

    // GetById tests

    [TestMethod]
    public async Task GetById_ShouldReturnOkWhenTrainingDataExists()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingDataId))
            .ReturnsAsync(trainingData);

        // Act
        var result = await _trainingDataController.GetById(trainingDataId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task GetById_ShouldReturnTrainingData()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingDataId))
            .ReturnsAsync(trainingData);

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
        _mockRepository.Setup(r => r.GetById(trainingDataId))
            .ReturnsAsync(trainingData);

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

        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(trainingDataList);

        // Act
        var result = await _trainingDataController.GetAll();

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);

        var returnedTrainingData = okResult.Value as List<TrainingData>;

        Assert.IsNotNull(returnedTrainingData);

        CollectionAssert.AreEqual(trainingDataList, returnedTrainingData);
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnOkWithEmptyListWhenNoTrainingDataExists()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<TrainingData>());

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
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<TrainingData>());

        // Act
        await _trainingDataController.GetAll();

        // Assert
        _mockRepository.Verify(r => r.GetAll(), Times.Once);
    }
}