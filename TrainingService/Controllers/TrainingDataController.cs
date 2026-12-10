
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
    private readonly ILogger<TrainingDataController> _logger;
    private readonly ITrainingSessionRepository _trainingSessionRepository;

    public TrainingDataController(
        ILogger<TrainingDataController> logger,
        ITrainingDataRepository trainingDataRepository,
        ITrainingSessionRepository trainingSessionRepository)
    {
        _trainingDataRepository = trainingDataRepository;
        _trainingSessionRepository = trainingSessionRepository;
        _logger = logger;

        var hostName = System.Net.Dns.GetHostName();
        var ips = System.Net.Dns.GetHostAddresses(hostName);
        var ipAddress = ips.First().MapToIPv4().ToString();
        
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
                "Could not resolve IP-address"
            );
        }

        return properties;
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<TrainingData?>> GetById(int id)
    {
        try
        {
            var trainingData = await _trainingDataRepository.GetById(id);

            if (trainingData == null)
            {
                _logger.LogWarning("Training data with ID {Id} was not found", id);
                return NotFound();
            }
            return Ok(trainingData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting training data with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<TrainingData>>> GetAll()
    {
        try
        {
            List<TrainingData> trainingData = await _trainingDataRepository.GetAll();

            _logger.LogInformation("Retrieved {Count} training data records", trainingData.Count);

            return Ok(trainingData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting training data");
            return BadRequest();
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<TrainingData>> Create(TrainingData trainingData)
    {
        try
        {
            var trainingSession = await _trainingSessionRepository.GetById(
                trainingData.TrainingSessionId);

            if (trainingSession == null)
            {
                _logger.LogError(
                    "Training session with ID {Id} was not found",
                    trainingData.TrainingSessionId);

                return NotFound("Training session does not exist");
            }
            
            TrainingData createdTrainingData = await _trainingDataRepository.Create(trainingData);
            _logger.LogInformation("Training data {Id} was created", createdTrainingData.Id);
            return Ok(createdTrainingData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating training data");
            return StatusCode(500);
        }
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, TrainingData trainingData)
    {
        try
        {
            var trainingSession = await _trainingSessionRepository.GetById(
                trainingData.TrainingSessionId);

            if (trainingSession == null)
            {
                _logger.LogError(
                    "Training session with ID {Id} was not found",
                    trainingData.TrainingSessionId);

                return NotFound("Training session does not exist");
            }
            
            TrainingData? updatedTrainingData = await _trainingDataRepository.Update(id, trainingData);

            if (updatedTrainingData == null)
            {
                _logger.LogError("Training data with ID {Id} was not found", id);
                return NotFound();
            }

            _logger.LogInformation("Training data with ID {Id} was updated", id);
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
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deletedTrainingData = await _trainingDataRepository.Delete(id);

            if (deletedTrainingData == null)
            {
                _logger.LogWarning("Training data with ID {Id} was not found", id);
                return NotFound();
            }
            _logger.LogInformation("Training data with ID {Id} was deleted", id);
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
