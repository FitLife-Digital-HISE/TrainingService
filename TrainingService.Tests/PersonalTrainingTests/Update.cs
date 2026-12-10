
using Clients;
using Models;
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
    private Mock<IUserServiceClient> _mockUserServiceClient;
    private PersonalTrainingController _personalTrainingController;

    private int personalTrainingId = 1;

    private PersonalTraining personalTraining = new PersonalTraining(
        1,
        PersonalTraining.PtStatus.Accepted,
        3,
        2,
        3,
        new DateOnly(2026, 12, 3),
        new DateOnly(2027, 1, 3),
        "Fitness Center"
    );

    private User coach = new User(
        2,
        "Peter Jensen",
        "peter@test.dk",
        "12345678",
        "hashedpassword",
        Roles.Coach
    );

    private User member = new User(
        3,
        "Maria Jensen",
        "maria@test.dk",
        "12345678",
        "hashedpassword",
        Roles.Member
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

        // Default valid users
        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(2))
            .ReturnsAsync(coach);

        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(3))
            .ReturnsAsync(member);
    }

    [TestMethod]
    public async Task Update_ShouldReturnNoContentWhenPersonalTrainingIsUpdated()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Update(personalTrainingId, personalTraining))
            .ReturnsAsync(personalTraining);

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnNotFoundWhenPersonalTrainingDoesNotExist()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Update(personalTrainingId, personalTraining))
            .ReturnsAsync((PersonalTraining?)null);

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnNotFoundWhenCoachDoesNotExist()
    {
        // Arrange
        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(2))
            .ReturnsAsync((User)null);

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<PersonalTraining>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnBadRequestWhenUserIsNotCoach()
    {
        // Arrange
        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(2))
            .ReturnsAsync(member);

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<PersonalTraining>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnNotFoundWhenMemberDoesNotExist()
    {
        // Arrange
        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(3))
            .ReturnsAsync((User)null);

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<PersonalTraining>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnBadRequestWhenUserIsNotMember()
    {
        // Arrange
        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(3))
            .ReturnsAsync(coach);

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<PersonalTraining>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnInternalServerErrorWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Update(personalTrainingId, personalTraining))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(StatusCodeResult));

        var statusCodeResult = result as StatusCodeResult;

        Assert.IsNotNull(statusCodeResult);
        Assert.AreEqual(500, statusCodeResult.StatusCode);
    }

    [TestMethod]
    public async Task Update_ShouldReturnInternalServerErrorWhenUserServiceThrowsException()
    {
        // Arrange
        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(2))
            .ThrowsAsync(new Exception("UserService error"));

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(StatusCodeResult));

        var statusCodeResult = result as StatusCodeResult;

        Assert.IsNotNull(statusCodeResult);
        Assert.AreEqual(500, statusCodeResult.StatusCode);

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<PersonalTraining>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Update_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Update(personalTrainingId, personalTraining))
            .ReturnsAsync(personalTraining);

        // Act
        await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        _mockRepository.Verify(
            r => r.Update(personalTrainingId, personalTraining),
            Times.Once
        );
    }
}
