using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Models;
using TrainingService.Repositories;

namespace TrainingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingDataController : ControllerBase
{
    private readonly ITrainingDataRepository _trainingDataRepository;
    private readonly ITrainingSessionRepository _trainingSessionRepository;
    private readonly IPersonalTrainingRepository _personalTrainingRepository;
    private readonly ILogger<TrainingDataController> _logger;

    public TrainingDataController(
        ILogger<TrainingDataController> logger,
        ITrainingDataRepository trainingDataRepository,
        ITrainingSessionRepository trainingSessionRepository,
        IPersonalTrainingRepository personalTrainingRepository)
    {
        _trainingDataRepository = trainingDataRepository;
        _trainingSessionRepository = trainingSessionRepository;
        _personalTrainingRepository = personalTrainingRepository;
        _logger = logger;

        var hostName = System.Net.Dns.GetHostName();
        var ips = System.Net.Dns.GetHostAddresses(hostName);
        var ipAddress = ips.First().MapToIPv4().ToString();

        _logger.LogInformation(
            "TrainingDataService responding from {IpAddress}", ipAddress);
    }

    [HttpGet("version")]
    public async Task<Dictionary<string, string>> GetVersion()
    {
        var properties = new Dictionary<string, string>();

        properties.Add("service", "Training Data Service");

        var version = FileVersionInfo.GetVersionInfo(
            typeof(Program).Assembly.Location
        ).ProductVersion;

        properties.Add("version", version ?? "Unknown");

        try
        {
            var hostName = System.Net.Dns.GetHostName();
            var ips = await System.Net.Dns.GetHostAddressesAsync(hostName);
            var ipAddress = ips.First().MapToIPv4().ToString();

            properties.Add("hosted-at-address", ipAddress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not resolve IP-address");

            properties.Add(
                "hosted-at-address",
                "Could not resolve IP-address");
        }

        return properties;
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Member,Coach,Admin")]
    public async Task<ActionResult<TrainingData?>> GetById(int id)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Forbid();
            }

            var trainingData =
                await _trainingDataRepository.GetById(id);

            if (trainingData == null)
            {
                return NotFound();
            }

            var trainingSession =
                await _trainingSessionRepository.GetById(
                    trainingData.TrainingSessionId);

            if (trainingSession == null)
            {
                return NotFound("Training session does not exist");
            }

            var personalTraining =
                await _personalTrainingRepository.GetById(
                    trainingSession.PersonalTrainingId);

            if (personalTraining == null)
            {
                return NotFound("Personal training does not exist");
            }

            if (User.IsInRole("Member") &&
                personalTraining.MemberId != userId)
            {
                return Forbid();
            }

            if (User.IsInRole("Coach") &&
                personalTraining.CoachId != userId)
            {
                return Forbid();
            }

            return Ok(trainingData);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error getting training data with ID {Id}", id);

            return BadRequest();
        }
    }

    [HttpGet]
    [Authorize(Roles = "Member,Coach,Admin")]
    public async Task<ActionResult<IEnumerable<TrainingData>>> GetAll()
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Forbid();
            }

            var personalTrainings =
                await _personalTrainingRepository.GetAll();

            if (User.IsInRole("Member"))
            {
                personalTrainings = personalTrainings
                    .Where(p => p.MemberId == userId)
                    .ToList();
            }
            else if (User.IsInRole("Coach"))
            {
                personalTrainings = personalTrainings
                    .Where(p => p.CoachId == userId)
                    .ToList();
            }

            var personalTrainingIds = personalTrainings
                .Select(p => p.Id)
                .ToList();

            var trainingSessions =
                await _trainingSessionRepository.GetAll();

            var trainingSessionIds = trainingSessions
                .Where(s => personalTrainingIds.Contains(s.PersonalTrainingId))
                .Select(s => s.Id)
                .ToList();

            var trainingData =
                await _trainingDataRepository.GetAll();

            trainingData = trainingData
                .Where(d => trainingSessionIds.Contains(d.TrainingSessionId))
                .ToList();

            _logger.LogInformation(
                "Retrieved {Count} training data records",
                trainingData.Count);

            return Ok(trainingData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting training data");
            return BadRequest();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Member,Coach,Admin")]
    public async Task<ActionResult<TrainingData>> Create(
        TrainingData trainingData)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Forbid();
            }

            var trainingSession =
                await _trainingSessionRepository.GetById(
                    trainingData.TrainingSessionId);

            if (trainingSession == null)
            {
                return NotFound("Training session does not exist");
            }

            var personalTraining =
                await _personalTrainingRepository.GetById(
                    trainingSession.PersonalTrainingId);

            if (personalTraining == null)
            {
                return NotFound("Personal training does not exist");
            }

            if (User.IsInRole("Member") &&
                personalTraining.MemberId != userId)
            {
                return Forbid();
            }

            if (User.IsInRole("Coach") &&
                personalTraining.CoachId != userId)
            {
                return Forbid();
            }

            var createdTrainingData =
                await _trainingDataRepository.Create(trainingData);

            _logger.LogInformation(
                "Training data {Id} was created",
                createdTrainingData.Id);

            return Ok(createdTrainingData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating training data");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Member,Coach,Admin")]
    public async Task<IActionResult> Update(
        int id, TrainingData trainingData)
    {
        try
        {
            if (id != trainingData.Id)
            {
                return BadRequest("Training data ID mismatch");
            }

            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Forbid();
            }

            var existingTrainingData =
                await _trainingDataRepository.GetById(id);

            if (existingTrainingData == null)
            {
                return NotFound();
            }

            var trainingSession =
                await _trainingSessionRepository.GetById(
                    existingTrainingData.TrainingSessionId);

            if (trainingSession == null)
            {
                return NotFound("Training session does not exist");
            }

            var personalTraining =
                await _personalTrainingRepository.GetById(
                    trainingSession.PersonalTrainingId);

            if (personalTraining == null)
            {
                return NotFound("Personal training does not exist");
            }

            if (User.IsInRole("Member") &&
                personalTraining.MemberId != userId)
            {
                return Forbid();
            }

            if (User.IsInRole("Coach") &&
                personalTraining.CoachId != userId)
            {
                return Forbid();
            }

            trainingData.TrainingSessionId =
                existingTrainingData.TrainingSessionId;

            var updatedTrainingData =
                await _trainingDataRepository.Update(id, trainingData);

            if (updatedTrainingData == null)
            {
                return NotFound();
            }

            _logger.LogInformation(
                "Training data with ID {Id} was updated", id);

            return Ok(updatedTrainingData);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error updating training data with ID {Id}", id);

            return StatusCode(500);
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Member,Coach,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Forbid();
            }

            var existingTrainingData =
                await _trainingDataRepository.GetById(id);

            if (existingTrainingData == null)
            {
                return NotFound();
            }

            var trainingSession =
                await _trainingSessionRepository.GetById(
                    existingTrainingData.TrainingSessionId);

            if (trainingSession == null)
            {
                return NotFound("Training session does not exist");
            }

            var personalTraining =
                await _personalTrainingRepository.GetById(
                    trainingSession.PersonalTrainingId);

            if (personalTraining == null)
            {
                return NotFound("Personal training does not exist");
            }

            if (User.IsInRole("Member") &&
                personalTraining.MemberId != userId)
            {
                return Forbid();
            }

            if (User.IsInRole("Coach") &&
                personalTraining.CoachId != userId)
            {
                return Forbid();
            }

            var deletedTrainingData =
                await _trainingDataRepository.Delete(id);

            if (deletedTrainingData == null)
            {
                return NotFound();
            }

            _logger.LogInformation(
                "Training data with ID {Id} was deleted", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error deleting training data with ID {Id}", id);

            return BadRequest();
        }
    }
}