using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TrainingService.Controllers;
using TrainingService.Models;
using TrainingService.Repositories;
using Clients;
using Models;
using Moq;

namespace TrainingServiceTests;

[TestClass]
public sealed class CreatePersonalTraining
{
    private Mock<IPersonalTrainingRepository> _mockRepository;
    private Mock<ILogger<PersonalTrainingController>> _mockLogger;
    private Mock<IUserServiceClient> _mockUserServiceClient;
    private PersonalTrainingController _personalTrainingController;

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

    // Setup for all tests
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
                        new Claim("UserId", "3"),
                        new Claim(ClaimTypes.Role, "Member")
                    }, "TestAuth"))
            }
        };

        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(2))
            .ReturnsAsync(coach);

        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(3))
            .ReturnsAsync(member);
    }

    [TestMethod]
    public async Task Create_ShouldReturnCreatedWhenPersonalTrainingIsCreated()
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
    public async Task Create_ShouldReturnNotFoundWhenCoachDoesNotExist()
    {
        // Arrange
        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(2))
            .ReturnsAsync((User)null);

        // Act
        var result = await _personalTrainingController.Create(personalTraining);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(
            r => r.Create(It.IsAny<PersonalTraining>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Create_ShouldReturnBadRequestWhenUserIsNotCoach()
    {
        // Arrange
        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(2))
            .ReturnsAsync(member);

        // Act
        var result = await _personalTrainingController.Create(personalTraining);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(
            r => r.Create(It.IsAny<PersonalTraining>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Create_ShouldReturnNotFoundWhenMemberDoesNotExist()
    {
        // Arrange
        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(3))
            .ReturnsAsync((User)null);

        // Act
        var result = await _personalTrainingController.Create(personalTraining);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));

        _mockRepository.Verify(
            r => r.Create(It.IsAny<PersonalTraining>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Create_ShouldReturnBadRequestWhenUserIsNotMember()
    {
        // Arrange
        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(3))
            .ReturnsAsync(coach);

        // Act
        var result = await _personalTrainingController.Create(personalTraining);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));

        _mockRepository.Verify(
            r => r.Create(It.IsAny<PersonalTraining>()),
            Times.Never
        );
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
    public async Task Create_ShouldReturnInternalServerErrorWhenUserServiceThrowsException()
    {
        // Arrange
        _mockUserServiceClient
            .Setup(c => c.GetUserAsync(2))
            .ThrowsAsync(new Exception("UserService error"));

        // Act
        var result = await _personalTrainingController.Create(personalTraining);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(StatusCodeResult));

        var statusCodeResult = result.Result as StatusCodeResult;

        Assert.IsNotNull(statusCodeResult);
        Assert.AreEqual(500, statusCodeResult.StatusCode);

        _mockRepository.Verify(
            r => r.Create(It.IsAny<PersonalTraining>()),
            Times.Never
        );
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