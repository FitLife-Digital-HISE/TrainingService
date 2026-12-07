using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TrainingService.Controllers;
using TrainingService.Models;
using TrainingService.Repositories;
using Moq;

namespace TrainingServiceTests;

[TestClass]
public sealed class UpdatePersonalTraining
{
    private Mock<IPersonalTrainingRepository> _mockRepository;
    private Mock<ILogger<PersonalTrainingController>> _mockLogger;
    private PersonalTrainingController _personalTrainingController;

    private int personalTrainingId = 1;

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

    // Common setup for all tests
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
    public async Task Update_ShouldReturnNoContentWhenPersonalTrainingIsUpdated()
    {
        // Arrange
        _mockRepository.Setup(r => r.Update(personalTrainingId, personalTraining))
            .ReturnsAsync(personalTraining);

        // Act
        var result = await _personalTrainingController.Update(personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnNotFoundWhenPersonalTrainingDoesNotExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.Update(personalTrainingId, personalTraining))
            .ReturnsAsync((PersonalTraining?)null);

        // Act
        var result = await _personalTrainingController.Update(personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnBadRequestWhenIdDoesNotMatchPersonalTrainingId()
    {
        // Arrange
        int wrongId = 2;

        // Act
        var result = await _personalTrainingController.Update(wrongId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<PersonalTraining>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.Update(personalTrainingId, personalTraining))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _personalTrainingController.Update(personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task Update_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.Update(personalTrainingId, personalTraining))
            .ReturnsAsync(personalTraining);

        // Act
        await _personalTrainingController.Update(personalTrainingId, personalTraining);

        // Assert
        _mockRepository.Verify(r => r.Update(personalTrainingId, personalTraining), Times.Once);
    }
}