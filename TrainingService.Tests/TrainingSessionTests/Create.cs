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
public sealed class CreateTrainingSession
{
    private Mock<ITrainingSessionRepository> _mockRepository;
    private Mock<IPersonalTrainingRepository> _mockPersonalTrainingRepository;
    private Mock<ILogger<TrainingSessionController>> _mockLogger;
    private TrainingSessionController _trainingSessionController;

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

    // Setup for all tests
    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<ITrainingSessionRepository>();
        _mockLogger = new Mock<ILogger<TrainingSessionController>>();
        _mockPersonalTrainingRepository = new Mock<IPersonalTrainingRepository>();

        _trainingSessionController = new TrainingSessionController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockPersonalTrainingRepository.Object
        );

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
    }

    [TestMethod]
    public async Task Create_ShouldReturnOkWhenTrainingSessionIsCreated()
    {
        // Arrange
        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync(personalTraining);

        _mockRepository.Setup(r => r.Create(trainingSession))
            .ReturnsAsync(trainingSession);

        // Act
        var result = await _trainingSessionController.Create(trainingSession);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task Create_ShouldReturnCreatedTrainingSession()
    {
        // Arrange
        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync(personalTraining);

        _mockRepository
            .Setup(r => r.Create(trainingSession))
            .ReturnsAsync(trainingSession);

        // Act
        var result = await _trainingSessionController.Create(trainingSession);

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(trainingSession, okResult.Value);
    }

    [TestMethod]
    public async Task Create_ShouldReturnInternalServerErrorWhenRepositoryThrowsException()
    {
        // Arrange
        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync(personalTraining);

        _mockRepository.Setup(r => r.Create(trainingSession))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingSessionController.Create(trainingSession);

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
        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync(personalTraining);

        _mockRepository.Setup(r => r.Create(trainingSession))
            .ReturnsAsync(trainingSession);

        // Act
        await _trainingSessionController.Create(trainingSession);

        // Assert
        _mockRepository.Verify(
            r => r.Create(trainingSession),
            Times.Once
        );
    }

    [TestMethod]
    public async Task Create_ShouldReturnNotFoundWhenPersonalTrainingDoesNotExist()
    {
        // Arrange
        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync((PersonalTraining?)null);

        // Act
        var result = await _trainingSessionController.Create(trainingSession);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(
            r => r.Create(It.IsAny<TrainingSession>()),
            Times.Never
        );
    }
}