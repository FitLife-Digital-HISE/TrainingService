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
public sealed class UpdateTrainingSession
{
    private Mock<ITrainingSessionRepository> _mockRepository;
    private Mock<ILogger<TrainingSessionController>> _mockLogger;
    private TrainingSessionController _trainingSessionController;
    private Mock<IPersonalTrainingRepository> _mockPersonalTrainingRepository;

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

        _mockRepository
            .Setup(r => r.GetById(trainingSessionId))
            .ReturnsAsync(trainingSession);
    }

    [TestMethod]
    public async Task Update_ShouldReturnNoContentWhenTrainingSessionIsUpdated()
    {
        // Arrange
        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync(personalTraining);

        _mockRepository.Setup(r => r.Update(trainingSessionId, trainingSession))
            .ReturnsAsync(trainingSession);

        // Act
        var result = await _trainingSessionController.Update(
            trainingSessionId, trainingSession);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnNotFoundWhenTrainingSessionDoesNotExist()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetById(trainingSessionId))
            .ReturnsAsync((TrainingSession?)null);

        // Act
        var result = await _trainingSessionController.Update(
            trainingSessionId, trainingSession);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync(personalTraining);

        _mockRepository.Setup(r => r.Update(trainingSessionId, trainingSession))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingSessionController.Update(
            trainingSessionId, trainingSession);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task Update_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync(personalTraining);

        _mockRepository.Setup(r => r.Update(trainingSessionId, trainingSession))
            .ReturnsAsync(trainingSession);

        // Act
        await _trainingSessionController.Update(
            trainingSessionId, trainingSession);

        // Assert
        _mockRepository.Verify(
            r => r.Update(trainingSessionId, trainingSession),
            Times.Once
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnNotFoundWhenPersonalTrainingDoesNotExist()
    {
        // Arrange
        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync((PersonalTraining?)null);

        // Act
        var result = await _trainingSessionController.Update(
            trainingSessionId, trainingSession);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<TrainingSession>()),
            Times.Never
        );
    }
}