using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Models;
using TrainingService.Repositories;

namespace TrainingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingSessionController : ControllerBase
{
    private readonly ITrainingSessionRepository _trainingSessionRepository;
    private readonly IPersonalTrainingRepository _personalTrainingRepository;
    private readonly ILogger<TrainingSessionController> _logger;

    public TrainingSessionController(
        ILogger<TrainingSessionController> logger,
        ITrainingSessionRepository trainingSessionRepository,
        IPersonalTrainingRepository personalTrainingRepository)
    {
        _trainingSessionRepository = trainingSessionRepository;
        _personalTrainingRepository = personalTrainingRepository;
        _logger = logger;

        var hostName = System.Net.Dns.GetHostName();
        var ips = System.Net.Dns.GetHostAddresses(hostName);
        var ipaddr = ips.First().MapToIPv4().ToString();

        _logger.LogInformation(
            "TrainingService responding from {IpAddress}", ipaddr);
    }

    [HttpGet("version")]
    public async Task<Dictionary<string, string>> GetVersion()
    {
        var properties = new Dictionary<string, string>();

        properties.Add("service", "Training Service");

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
    public async Task<ActionResult<TrainingSession?>> GetById(int id)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Forbid();
            }

            var trainingSession =
                await _trainingSessionRepository.GetById(id);

            if (trainingSession == null)
            {
                return NotFound();
            }

            var personalTraining =
                await _personalTrainingRepository.GetById(
                    trainingSession.PersonalTrainingId);

            if (personalTraining == null)
            {
                return NotFound();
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

            return Ok(trainingSession);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error getting training session with ID {Id}", id);

            return BadRequest();
        }
    }

    [HttpGet]
    [Authorize(Roles = "Member,Coach,Admin")]
    public async Task<ActionResult<IEnumerable<TrainingSession>>> GetAll()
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

            trainingSessions = trainingSessions
                .Where(s => personalTrainingIds.Contains(s.PersonalTrainingId))
                .ToList();

            _logger.LogInformation(
                "Retrieved {Count} training sessions",
                trainingSessions.Count);

            return Ok(trainingSessions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting training sessions");
            return BadRequest();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Coach,Admin")]
    public async Task<ActionResult<TrainingSession>> Create(
        TrainingSession trainingSession)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var coachId))
            {
                return Forbid();
            }

            var personalTraining =
                await _personalTrainingRepository.GetById(
                    trainingSession.PersonalTrainingId);

            if (personalTraining == null)
            {
                return NotFound("Personal training does not exist");
            }

            if (!User.IsInRole("Admin") && personalTraining.CoachId != coachId)
            {
                return Forbid();
            }

            var createdTrainingSession =
                await _trainingSessionRepository.Create(trainingSession);

            _logger.LogInformation(
                "Training session {Id} was created",
                createdTrainingSession.Id);

            return Ok(createdTrainingSession);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating training session");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Coach,Admin")]
    public async Task<IActionResult> Update(
        int id, TrainingSession trainingSession)
    {
        try
        {
            if (id != trainingSession.Id)
            {
                return BadRequest("Training session ID mismatch");
            }

            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var coachId))
            {
                return Forbid();
            }

            var existingTrainingSession =
                await _trainingSessionRepository.GetById(id);

            if (existingTrainingSession == null)
            {
                return NotFound();
            }

            var personalTraining =
                await _personalTrainingRepository.GetById(
                    existingTrainingSession.PersonalTrainingId);

            if (personalTraining == null)
            {
                return NotFound("Personal training does not exist");
            }

            if (!User.IsInRole("Admin") && personalTraining.CoachId != coachId)
            {
                return Forbid();
            }

            trainingSession.PersonalTrainingId =
                existingTrainingSession.PersonalTrainingId;

            var updatedTrainingSession =
                await _trainingSessionRepository.Update(id, trainingSession);

            if (updatedTrainingSession == null)
            {
                return NotFound();
            }

            _logger.LogInformation(
                "Training session with ID {Id} was updated", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error updating training session with ID {Id}", id);

            return BadRequest();
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Coach,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var coachId))
            {
                return Forbid();
            }

            var existingTrainingSession =
                await _trainingSessionRepository.GetById(id);

            if (existingTrainingSession == null)
            {
                return NotFound();
            }

            var personalTraining =
                await _personalTrainingRepository.GetById(
                    existingTrainingSession.PersonalTrainingId);

            if (personalTraining == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && personalTraining.CoachId != coachId)
            {
                return Forbid();
            }

            var deletedTrainingSession =
                await _trainingSessionRepository.Delete(id);

            if (deletedTrainingSession == null)
            {
                return NotFound();
            }

            _logger.LogInformation(
                "Training session with ID {Id} was deleted", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error deleting training session with ID {Id}", id);

            return BadRequest();
        }
    }
}