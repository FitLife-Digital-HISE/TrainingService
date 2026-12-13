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
public sealed class GetPersonalTraining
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
    }

    // GetById tests

    [TestMethod]
    public async Task GetById_ShouldReturnOkWhenPersonalTrainingExists()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(personalTrainingId))
            .ReturnsAsync(personalTraining);

        // Act
        var result = await _personalTrainingController.GetById(personalTrainingId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task GetById_ShouldReturnPersonalTraining()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(personalTrainingId))
            .ReturnsAsync(personalTraining);

        // Act
        var result = await _personalTrainingController.GetById(personalTrainingId);

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(personalTraining, okResult.Value);
    }

    [TestMethod]
    public async Task GetById_ShouldReturnNotFoundWhenPersonalTrainingDoesNotExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(personalTrainingId))
            .ReturnsAsync((PersonalTraining?)null);

        // Act
        var result = await _personalTrainingController.GetById(personalTrainingId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task GetById_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(personalTrainingId))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _personalTrainingController.GetById(personalTrainingId);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task GetById_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetById(personalTrainingId))
            .ReturnsAsync(personalTraining);

        // Act
        await _personalTrainingController.GetById(personalTrainingId);

        // Assert
        _mockRepository.Verify(r => r.GetById(personalTrainingId), Times.Once);
    }

    // GetAll tests

    [TestMethod]
    public async Task GetAll_ShouldReturnOkWhenPersonalTrainingsExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<PersonalTraining> { personalTraining });

        // Act
        var result = await _personalTrainingController.GetAll();

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnAllPersonalTrainings()
    {
        // Arrange
        var personalTrainings = new List<PersonalTraining> { personalTraining };

        _mockRepository.Setup(r => r.GetAll()).ReturnsAsync(personalTrainings);

        // Act
        var result = await _personalTrainingController.GetAll();

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);

        var returnedPersonalTrainings = okResult.Value as List<PersonalTraining>;

        Assert.IsNotNull(returnedPersonalTrainings);

        CollectionAssert.AreEqual(
            personalTrainings,
            returnedPersonalTrainings);
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnOkWithEmptyListWhenNoPersonalTrainingsExist()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<PersonalTraining>());

        // Act
        var result = await _personalTrainingController.GetAll();

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);

        var returnedPersonalTrainings = okResult.Value as List<PersonalTraining>;

        Assert.IsNotNull(returnedPersonalTrainings);
        Assert.AreEqual(0, returnedPersonalTrainings.Count);
    }

    [TestMethod]
    public async Task GetAll_ShouldReturnBadRequestWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll())
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _personalTrainingController.GetAll();

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(BadRequestResult));
    }

    [TestMethod]
    public async Task GetAll_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAll())
            .ReturnsAsync(new List<PersonalTraining>());

        // Act
        await _personalTrainingController.GetAll();

        // Assert
        _mockRepository.Verify(r => r.GetAll(), Times.Once);
    }
}