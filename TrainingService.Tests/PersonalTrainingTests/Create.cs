
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TrainingService.Controllers;
using TrainingService.Models;
using TrainingService.Repositories;
using Moq;

namespace TrainingServiceTests;

[TestClass]
public sealed class CreatePersonalTraining
{
    private Mock<IPersonalTrainingRepository> _mockRepository;
    private Mock<ILogger<PersonalTrainingController>> _mockLogger;
    private PersonalTrainingController _personalTrainingController;

    private PersonalTraining personalTraining = new PersonalTraining(
        1,
        PersonalTraining.PtStatus.Accepted,
        1,
        2,
        3,
        new DateOnly(2026, 12, 3),
        new DateOnly(2027, 1, 3),
        "Fitness Center"
    );

    // setup for all tests
    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IPersonalTrainingRepository>();
        _mockLogger = new Mock<ILogger<PersonalTrainingController>>();

        _personalTrainingController = new PersonalTrainingController(
            _mockLogger.Object,
            _mockRepository.Object
        );
    }

    [TestMethod]
    public async Task Create_ShouldReturnOkWhenPersonalTrainingIsCreated()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Create(personalTraining))
            .ReturnsAsync(personalTraining);

        // Act
        var result = await _personalTrainingController.Create(personalTraining);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task Create_ShouldReturnCreatedPersonalTraining()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Create(personalTraining))
            .ReturnsAsync(personalTraining);

        // Act
        var result = await _personalTrainingController.Create(personalTraining);

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(personalTraining, okResult.Value);
    }

    [TestMethod]
    public async Task Create_ShouldReturnInternalServerErrorWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Create(personalTraining))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _personalTrainingController.Create(personalTraining);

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
        _mockRepository
            .Setup(r => r.Create(personalTraining))
            .ReturnsAsync(personalTraining);

        // Act
        await _personalTrainingController.Create(personalTraining);

        // Assert
        _mockRepository.Verify(
            r => r.Create(personalTraining),
            Times.Once
        );
    }
}
