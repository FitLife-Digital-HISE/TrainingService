using System.Diagnostics;
using Clients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using TrainingService.Models;
using TrainingService.Repositories;

namespace TrainingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonalTrainingController : ControllerBase
{
    private readonly IPersonalTrainingRepository _personalTrainingRepository;
    private readonly ILogger<PersonalTrainingController> _logger;
    private readonly IUserServiceClient _userServiceClient;

    public PersonalTrainingController(
        ILogger<PersonalTrainingController> logger,
        IPersonalTrainingRepository personalTrainingRepository,
        IUserServiceClient userServiceClient)
    {
        _personalTrainingRepository = personalTrainingRepository;
        _logger = logger;
        _userServiceClient = userServiceClient;

        var hostName = System.Net.Dns.GetHostName();
        var ips = System.Net.Dns.GetHostAddresses(hostName);
        var ipAddress = ips.First().MapToIPv4().ToString();

        _logger.LogInformation("PersonalTrainingService responding from {IpAddress}", ipAddress);
    }

    [HttpGet("version")]
    public async Task<Dictionary<string, string>> GetVersion()
    {
        var properties = new Dictionary<string, string>();

        properties.Add("service", "Personal Training Service");

        var version = FileVersionInfo.GetVersionInfo(typeof(Program).Assembly.Location).ProductVersion;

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
                "Could not resolve IP-address"
            );
        }
        return properties;
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Member,Coach,Admin")]
    public async Task<ActionResult<PersonalTraining?>> GetById(int id)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Forbid();
            }

            var personalTraining = await _personalTrainingRepository.GetById(id);

            if (personalTraining == null)
            {
                _logger.LogWarning("Personal training with ID {Id} was not found", id);
                return NotFound();
            }

            if (User.IsInRole("Member") && personalTraining.MemberId != userId)
            {
                return Forbid();
            }

            if (User.IsInRole("Coach") && personalTraining.CoachId != userId)
            {
                return Forbid();
            }

            return Ok(personalTraining);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting personal training with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpGet]
    [Authorize(Roles = "Member,Coach,Admin")]
    public async Task<ActionResult<IEnumerable<PersonalTraining>>> GetAll()
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Forbid();
            }

            List<PersonalTraining> personalTrainings =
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

            _logger.LogInformation(
                "Retrieved {Count} personal trainings",
                personalTrainings.Count);

            return Ok(personalTrainings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting personal trainings");
            return BadRequest();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Member,Admin")]
    public async Task<ActionResult<PersonalTraining>> Create(PersonalTraining personalTraining)
    {
        try
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var memberId))
            {
                return Forbid();
            }

            if (!User.IsInRole("Admin"))
            {
                personalTraining.MemberId = memberId;
            }
            personalTraining.Status = PersonalTraining.PtStatus.Pending;
            
            var coach = await _userServiceClient.GetUserAsync(personalTraining.CoachId);

            if (coach == null)
            {
                _logger.LogError("Coach with ID {Id} was not found", personalTraining.CoachId);
                return NotFound("Coach does not exist");
            }

            if (coach.Role != Roles.Coach)
            {
                _logger.LogError("User with ID {Id} is not a coach", personalTraining.CoachId);
                return BadRequest("User is not a coach");
            }
            
            var member = await _userServiceClient.GetUserAsync(personalTraining.MemberId);

            if (member == null)
            {
                _logger.LogError("Member with ID {Id} was not found", personalTraining.MemberId);
                return NotFound("Member does not exist");
            }

            if (member.Role != Roles.Member)
            {
                _logger.LogError("User with ID {Id} is not a member", personalTraining.MemberId);
                return BadRequest("User is not a member");
            }
            PersonalTraining createdPersonalTraining = await _personalTrainingRepository.Create(personalTraining);

            _logger.LogInformation("Personal training {Id} was created", createdPersonalTraining.Id);
            return Ok(createdPersonalTraining);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating personal training");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Coach,Admin")]
    public async Task<IActionResult> Update(int id, PersonalTraining personalTraining)
    {
        try
        {
            personalTraining.Id = id;

            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var coachId))
            {
                return Forbid();
            }

            var existingPersonalTraining =
                await _personalTrainingRepository.GetById(id);

            if (existingPersonalTraining == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && existingPersonalTraining.CoachId != coachId)
            {
                return Forbid();
            }

            if (personalTraining.Status != PersonalTraining.PtStatus.Accepted &&
                personalTraining.Status != PersonalTraining.PtStatus.Rejected)
            {
                return BadRequest("Invalid status");
            }

            existingPersonalTraining.Status = personalTraining.Status;
            existingPersonalTraining.Location = personalTraining.Location;
            existingPersonalTraining.DaysPerWeek = personalTraining.DaysPerWeek;

            var updatedPersonalTraining =
                await _personalTrainingRepository.Update(
                    id, existingPersonalTraining);

            if (updatedPersonalTraining == null)
            {
                return NotFound();
            }

            _logger.LogInformation(
                "Personal training with ID {Id} was updated", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error updating personal training with ID {Id}", id);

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

            var existingPersonalTraining =
                await _personalTrainingRepository.GetById(id);

            if (existingPersonalTraining == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Member") &&
                existingPersonalTraining.MemberId != userId)
            {
                return Forbid();
            }

            if (User.IsInRole("Coach") &&
                existingPersonalTraining.CoachId != userId)
            {
                return Forbid();
            }

            var deletedPersonalTraining =
                await _personalTrainingRepository.Delete(id);

            if (deletedPersonalTraining == null)
            {
                return NotFound();
            }

            _logger.LogInformation(
                "Personal training with ID {Id} was deleted", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error deleting personal training with ID {Id}", id);

            return BadRequest();
        }
    }
}
