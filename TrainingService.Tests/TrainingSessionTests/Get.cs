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
public sealed class GetTrainingSession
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

    private PersonalTraining personalTraining = new PersonalTraining(
        1,
        PersonalTraining.PtStatus.Accepted,
        3,
        2,
        3,
        new DateOnly(2026, 12, 1),
        new DateOnly(2027, 1, 1),
        "Aarhus"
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

        var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("UserId", "2"),
            new Claim(ClaimTypes.Role, "Coach")
        }, "TestAuthentication"));

        _trainingSessionController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync(personalTraining);

        _mockPersonalTrainingRepository
            .Setup(r => r.GetAll())
            .ReturnsAsync(new List<PersonalTraining> { personalTraining });
    }

    // GetById tests

    [TestMethod]
    public async Task GetById_ShouldReturnOkWhenTrainingSessionExists()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingSessionId))
            .ReturnsAsync(trainingSession);

        // Act
        var result = await _trainingSessionController.GetById(trainingSessionId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task GetById_ShouldReturnTrainingSession()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingSessionId))
            .ReturnsAsync(trainingSession);

        // Act
        var result = await _trainingSessionController.GetById(trainingSessionId);

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(trainingSession, okResult.Value);
    }

    [TestMethod]
    public async Task GetById_ShouldReturnNotFoundWhenTrainingSessionDoesNotExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingSessionId))
            .ReturnsAsync((TrainingSession?)null);

        // Act
        var result = await _trainingSessionController.GetById(trainingSessionId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task GetById_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingSessionId))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingSessionController.GetById(trainingSessionId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task GetById_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingSessionId))
            .ReturnsAsync(trainingSession);

        // Act
        await _trainingSessionController.GetById(trainingSessionId);

        // Assert
        _mockRepository.Verify(
            r => r.GetById(trainingSessionId),
            Times.Once
        );
    }

    // GetAll tests

    [TestMethod]
    public async Task GetAll_ShouldReturnOkWhenTrainingSessionsExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<TrainingSession> { trainingSession });

        // Act
        var result = await _trainingSessionController.GetAll();

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnAllTrainingSessions()
    {
        // Arrange
        var trainingSessions = new List<TrainingSession> { trainingSession };

        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(trainingSessions);

        // Act
        var result = await _trainingSessionController.GetAll();

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);

        var returnedSessions = okResult.Value as List<TrainingSession>;

        Assert.IsNotNull(returnedSessions);
        CollectionAssert.AreEqual(trainingSessions, returnedSessions);
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnOkWithEmptyListWhenNoTrainingSessionsExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<TrainingSession>());

        // Act
        var result = await _trainingSessionController.GetAll();

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);

        var returnedSessions = okResult.Value as List<TrainingSession>;

        Assert.IsNotNull(returnedSessions);
        Assert.AreEqual(0, returnedSessions.Count);
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll())
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingSessionController.GetAll();

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task GetAll_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<TrainingSession>());

        // Act
        await _trainingSessionController.GetAll();

        // Assert
        _mockRepository.Verify(r => r.GetAll(), Times.Once);
    }
}