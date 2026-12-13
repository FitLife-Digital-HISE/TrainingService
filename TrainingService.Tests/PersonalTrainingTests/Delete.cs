using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Clients;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TrainingService.Controllers;
using TrainingService.Models;
using TrainingService.Repositories;
using Moq;

namespace TrainingServiceTests;

[TestClass]
public sealed class DeletePersonalTraining
{
    private Mock<IPersonalTrainingRepository> _mockRepository;
    private Mock<ILogger<PersonalTrainingController>> _mockLogger;
    private PersonalTrainingController _personalTrainingController;
    private Mock<IUserServiceClient> _mockUserServiceClient;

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
        _mockUserServiceClient = new Mock<IUserServiceClient>();

        _personalTrainingController = new PersonalTrainingController(
            _mockLogger.Object,
            _mockRepository.Object,
            _mockUserServiceClient.Object
        );

        _personalTrainingController.ControllerContext = new ControllerContext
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
            .Setup(r => r.GetById(personalTrainingId))
            .ReturnsAsync(personalTraining);
    }

    [TestMethod]
    public async Task Delete_ShouldReturnNoContentWhenPersonalTrainingIsDeleted()
    {
        // Arrange
        _mockRepository.Setup(r => r.Delete(personalTrainingId))
            .ReturnsAsync(personalTraining);

        // Act
        var result = await _personalTrainingController.Delete(personalTrainingId);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task Delete_ShouldReturnNotFoundWhenPersonalTrainingDoesNotExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(personalTrainingId))
            .ReturnsAsync((PersonalTraining?)null);

        // Act
        var result = await _personalTrainingController.Delete(personalTrainingId);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Delete_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.Delete(personalTrainingId))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _personalTrainingController.Delete(personalTrainingId);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task Delete_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.Delete(personalTrainingId))
            .ReturnsAsync(personalTraining);

        // Act
        await _personalTrainingController.Delete(personalTrainingId);

        // Assert
        _mockRepository.Verify(r => r.Delete(personalTrainingId), Times.Once);
    }
}