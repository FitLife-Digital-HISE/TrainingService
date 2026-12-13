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
public sealed class UpdateTrainingData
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

        _mockRepository
            .Setup(r => r.GetById(trainingDataId))
            .ReturnsAsync(trainingData);

        _mockPersonalTrainingRepository
            .Setup(r => r.GetById(trainingSession.PersonalTrainingId))
            .ReturnsAsync(personalTraining);
    }

    [TestMethod]
    public async Task Update_ShouldReturnOkWhenTrainingDataIsUpdated()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);

        _mockRepository.Setup(r => r.Update(trainingDataId, trainingData))
            .ReturnsAsync(trainingData);

        // Act
        var result = await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnNotFoundWhenTrainingDataDoesNotExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(trainingDataId))
            .ReturnsAsync((TrainingData?)null);

        // Act
        var result = await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnNotFoundWhenTrainingSessionDoesNotExist()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync((TrainingSession?)null);

        // Act
        var result = await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<TrainingData>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnInternalServerErrorWhenRepositoryThrowsException()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);

        _mockRepository.Setup(r => r.Update(trainingDataId, trainingData))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        Assert.IsInstanceOfType(result, typeof(StatusCodeResult));

        var statusCodeResult = result as StatusCodeResult;

        Assert.IsNotNull(statusCodeResult);
        Assert.AreEqual(500, statusCodeResult.StatusCode);
    }

    [TestMethod]
    public async Task Update_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockTrainingSessionRepository
            .Setup(r => r.GetById(trainingData.TrainingSessionId))
            .ReturnsAsync(trainingSession);

        _mockRepository.Setup(r => r.Update(trainingDataId, trainingData))
            .ReturnsAsync(trainingData);

        // Act
        await _trainingDataController.Update(trainingDataId, trainingData);

        // Assert
        _mockRepository.Verify(
            r => r.Update(trainingDataId, trainingData),
            Times.Once
        );
    }
}