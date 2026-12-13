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

    private PersonalTraining existingPersonalTraining = new PersonalTraining(
        1,
        PersonalTraining.PtStatus.Pending,
        3,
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
                        new Claim("UserId", "2"),
                        new Claim(ClaimTypes.Role, "Coach")
                    }, "TestAuth"))
            }
        };

        _mockRepository
            .Setup(r => r.GetById(personalTrainingId))
            .ReturnsAsync(existingPersonalTraining);
    }

    [TestMethod]
    public async Task Update_ShouldReturnNoContentWhenPersonalTrainingIsUpdated()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Update(personalTrainingId, existingPersonalTraining))
            .ReturnsAsync(existingPersonalTraining);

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
            .Setup(r => r.GetById(personalTrainingId))
            .ReturnsAsync((PersonalTraining?)null);

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    [TestMethod]
    public async Task Update_ShouldReturnForbidWhenCoachDoesNotOwnPersonalTraining()
    {
        // Arrange
        existingPersonalTraining.CoachId = 5;

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(ForbidResult));

        _mockRepository.Verify(
            r => r.Update(It.IsAny<int>(), It.IsAny<PersonalTraining>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnBadRequestWhenIdDoesNotMatch()
    {
        // Arrange
        personalTraining.Id = 5;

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
    public async Task Update_ShouldReturnBadRequestWhenStatusIsPending()
    {
        // Arrange
        personalTraining.Status = PersonalTraining.PtStatus.Pending;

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
    public async Task Update_ShouldOnlyUpdateStatus()
    {
        // Arrange
        personalTraining.MemberId = 10;
        personalTraining.CoachId = 20;
        personalTraining.Location = "Another Fitness Center";
        personalTraining.DaysPerWeek = 5;

        _mockRepository
            .Setup(r => r.Update(personalTrainingId, existingPersonalTraining))
            .ReturnsAsync(existingPersonalTraining);

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));

        Assert.AreEqual(3, existingPersonalTraining.MemberId);
        Assert.AreEqual(2, existingPersonalTraining.CoachId);
        Assert.AreEqual("Fitness Center", existingPersonalTraining.Location);
        Assert.AreEqual(3, existingPersonalTraining.DaysPerWeek);

        Assert.AreEqual(
            PersonalTraining.PtStatus.Accepted,
            existingPersonalTraining.Status);

        _mockRepository.Verify(
            r => r.Update(
                personalTrainingId,
                It.Is<PersonalTraining>(p =>
                    p.MemberId == 3 &&
                    p.CoachId == 2 &&
                    p.Location == "Fitness Center" &&
                    p.DaysPerWeek == 3 &&
                    p.Status == PersonalTraining.PtStatus.Accepted)),
            Times.Once
        );
    }

    [TestMethod]
    public async Task Update_ShouldReturnInternalServerErrorWhenRepositoryThrowsException()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Update(personalTrainingId, existingPersonalTraining))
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
    public async Task Update_ShouldAllowCoachToRejectPersonalTraining()
    {
        // Arrange
        personalTraining.Status = PersonalTraining.PtStatus.Rejected;

        _mockRepository
            .Setup(r => r.Update(personalTrainingId, existingPersonalTraining))
            .ReturnsAsync(existingPersonalTraining);

        // Act
        var result = await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));

        Assert.AreEqual(
            PersonalTraining.PtStatus.Rejected,
            existingPersonalTraining.Status);

        _mockRepository.Verify(
            r => r.Update(
                personalTrainingId,
                It.Is<PersonalTraining>(p =>
                    p.Status == PersonalTraining.PtStatus.Rejected)),
            Times.Once
        );
    }

    [TestMethod]
    public async Task Update_ShouldCallRepositoryOnce()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.Update(personalTrainingId, existingPersonalTraining))
            .ReturnsAsync(existingPersonalTraining);

        // Act
        await _personalTrainingController.Update(
            personalTrainingId, personalTraining);

        // Assert
        _mockRepository.Verify(
            r => r.Update(personalTrainingId, existingPersonalTraining),
            Times.Once
        );
    }
}