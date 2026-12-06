
using System.Diagnostics;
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

    public TrainingDataController(
        ILogger<TrainingDataController> logger,
        ITrainingDataRepository trainingDataRepository)
    {
        _trainingDataRepository = trainingDataRepository;
        _logger = logger;

        var hostName = System.Net.Dns.GetHostName();
        var ips = System.Net.Dns.GetHostAddresses(hostName);
        var ipAddress = ips.First().MapToIPv4().ToString();

        _logger.LogInformation(
            "TrainingDataService responding from {IpAddress}",
            ipAddress);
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
    public async Task<ActionResult<TrainingData?>> GetById(int id)
    {
        _logger.LogInformation("Getting training data: {Id}", id);

        try
        {
            var trainingData = await _trainingDataRepository.GetById(id);

            if (trainingData == null)
            {
                _logger.LogWarning(
                    "Training data with ID {Id} was not found", id);
                return NotFound();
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
    public async Task<ActionResult<IEnumerable<TrainingData>>> GetAll()
    {
        _logger.LogInformation("Getting all training data");

        try
        {
            List<TrainingData> trainingData =
                await _trainingDataRepository.GetAll();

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
    public async Task<ActionResult<TrainingData>> Create(
        TrainingData trainingData)
    {
        try
        {
            TrainingData createdTrainingData =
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
    public async Task<IActionResult> Update(
        int id,
        TrainingData trainingData)
    {
        _logger.LogInformation("Updating training data: {Id}", id);

        try
        {
            if (id != trainingData.Id)
            {
                _logger.LogWarning(
                    "ID in URL does not match training data ID");
                return BadRequest("Id in URL doesn't match.");
            }

            TrainingData? updatedTrainingData =
                await _trainingDataRepository.Update(id, trainingData);

            if (updatedTrainingData == null)
            {
                _logger.LogWarning(
                    "Training data with ID {Id} was not found", id);
                return NotFound();
            }

            _logger.LogInformation(
                "Training data with ID {Id} was updated", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error updating training data with ID {Id}", id);
            return BadRequest();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("Deleting training data: {Id}", id);

        try
        {
            var deletedTrainingData =
                await _trainingDataRepository.Delete(id);

            if (deletedTrainingData == null)
            {
                _logger.LogWarning(
                    "Training data with ID {Id} was not found", id);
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
