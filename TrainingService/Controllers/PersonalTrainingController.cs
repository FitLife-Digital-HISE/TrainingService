
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Models;
using TrainingService.Repositories;

namespace TrainingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonalTrainingController : ControllerBase
{
    private readonly IPersonalTrainingRepository _personalTrainingRepository;
    private readonly ILogger<PersonalTrainingController> _logger;

    public PersonalTrainingController(
        ILogger<PersonalTrainingController> logger,
        IPersonalTrainingRepository personalTrainingRepository)
    {
        _personalTrainingRepository = personalTrainingRepository;
        _logger = logger;

        var hostName = System.Net.Dns.GetHostName();
        var ips = System.Net.Dns.GetHostAddresses(hostName);
        var ipAddress = ips.First().MapToIPv4().ToString();

        _logger.LogInformation(
            "PersonalTrainingService responding from {IpAddress}",
            ipAddress);
    }

    [HttpGet("version")]
    public async Task<Dictionary<string, string>> GetVersion()
    {
        var properties = new Dictionary<string, string>();

        properties.Add("service", "Personal Training Service");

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
                "Could not resolve IP-address"
            );
        }

        return properties;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PersonalTraining?>> GetById(int id)
    {
        _logger.LogInformation("Getting personal training: {Id}", id);

        try
        {
            var personalTraining = await _personalTrainingRepository.GetById(id);

            if (personalTraining == null)
            {
                _logger.LogWarning(
                    "Personal training with ID {Id} was not found", id);
                return NotFound();
            }

            return Ok(personalTraining);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error getting personal training with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PersonalTraining>>> GetAll()
    {
        _logger.LogInformation("Getting all personal trainings");

        try
        {
            List<PersonalTraining> personalTrainings =
                await _personalTrainingRepository.GetAll();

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
    public async Task<ActionResult<PersonalTraining>> Create(
        PersonalTraining personalTraining)
    {
        try
        {
            PersonalTraining createdPersonalTraining =
                await _personalTrainingRepository.Create(personalTraining);

            _logger.LogInformation(
                "Personal training {Id} was created",
                createdPersonalTraining.Id);

            return Ok(createdPersonalTraining);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating personal training");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        PersonalTraining personalTraining)
    {
        _logger.LogInformation("Updating personal training: {Id}", id);

        try
        {
            if (id != personalTraining.Id)
            {
                _logger.LogWarning(
                    "ID in URL does not match personal training ID");
                return BadRequest("Id in URL doesn't match.");
            }

            PersonalTraining? updatedPersonalTraining =
                await _personalTrainingRepository.Update(id, personalTraining);

            if (updatedPersonalTraining == null)
            {
                _logger.LogWarning(
                    "Personal training with ID {Id} was not found", id);
                return NotFound();
            }

            _logger.LogInformation(
                "Personal training with ID {Id} was updated", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error updating personal training with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("Deleting personal training: {Id}", id);

        try
        {
            var deletedPersonalTraining =
                await _personalTrainingRepository.Delete(id);

            if (deletedPersonalTraining == null)
            {
                _logger.LogWarning(
                    "Personal training with ID {Id} was not found", id);
                return NotFound();
            }

            _logger.LogInformation(
                "Personal training with ID {Id} was deleted", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error deleting personal training with ID {Id}", id);
            return BadRequest();
        }
    }
}
