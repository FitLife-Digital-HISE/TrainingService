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
    [Authorize]
    public async Task<ActionResult<PersonalTraining?>> GetById(int id)
    {
        try
        {
            var personalTraining = await _personalTrainingRepository.GetById(id);

            if (personalTraining == null)
            {
                _logger.LogWarning("Personal training with ID {Id} was not found", id);
                return NotFound();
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
    [Authorize]
    public async Task<ActionResult<IEnumerable<PersonalTraining>>> GetAll()
    {
        try
        {
            List<PersonalTraining> personalTrainings = await _personalTrainingRepository.GetAll();

            _logger.LogInformation("Retrieved {Count} personal trainings", personalTrainings.Count);
            return Ok(personalTrainings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting personal trainings");
            return BadRequest();
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<PersonalTraining>> Create(PersonalTraining personalTraining)
    {
        try
        {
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
    [Authorize]
    public async Task<IActionResult> Update(int id, PersonalTraining personalTraining)
    {
        try
        {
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

            PersonalTraining? updatedPersonalTraining =
                await _personalTrainingRepository.Update(id, personalTraining);

            if (updatedPersonalTraining == null)
            {
                _logger.LogError("Personal training with ID {Id} was not found", id);
                return NotFound();
            }

            _logger.LogInformation("Personal training with ID {Id} was updated", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating personal training with ID {Id}", id);
            return StatusCode(500);
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deletedPersonalTraining = await _personalTrainingRepository.Delete(id);

            if (deletedPersonalTraining == null)
            {
                _logger.LogWarning("Personal training with ID {Id} was not found", id);
                return NotFound();
            }

            _logger.LogInformation("Personal training with ID {Id} was deleted", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting personal training with ID {Id}", id);
            return BadRequest();
        }
    }
}
