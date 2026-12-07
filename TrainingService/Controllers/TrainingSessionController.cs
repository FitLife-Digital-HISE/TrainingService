using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TrainingService.Models;
using TrainingService.Repositories;

namespace TrainingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingSessionController : ControllerBase
{
   private ITrainingSessionRepository _trainingSessionRepository;
   private readonly ILogger<TrainingSessionController> _logger;

   public TrainingSessionController(ILogger<TrainingSessionController> logger, ITrainingSessionRepository trainingSessionRepository)
   {
      _trainingSessionRepository = trainingSessionRepository;
      _logger = logger;
      
      var hostName = System.Net.Dns.GetHostName();
      var ips = System.Net.Dns.GetHostAddresses(hostName);
      var _ipaddr = ips.First().MapToIPv4().ToString();
      _logger.LogInformation(1, $"TrainingService responding from {_ipaddr}");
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
            "Could not resolve IP-address"
         );
      }

      return properties;
   }

   [HttpGet("{id:int}")]
   public async Task<ActionResult<TrainingSession?>> GetById(int id)
   {
      _logger.LogInformation("Getting training session: {Id}", id);
      try
      {
         var trainingSession = await _trainingSessionRepository.GetById(id);
         if (trainingSession == null)
         {
            _logger.LogWarning("Training session with ID {Id} was not found", id);
            return NotFound();
         }

         return Ok(trainingSession);
      }
      catch (Exception ex)
      {
         _logger.LogError(ex, "Error getting training session with ID {Id}", id);
         return BadRequest();
      }
   }
   [HttpGet]
   public async Task<ActionResult<IEnumerable<TrainingSession>>> GetAll()
   {
      _logger.LogInformation("Getting all training sessions");
      try
      {
         List<TrainingSession> trainingSessions = await _trainingSessionRepository.GetAll();

         _logger.LogInformation("Retrieved {Count} training sessions", trainingSessions.Count);
         return Ok(trainingSessions);
      }
      catch (Exception ex)
      {
         _logger.LogError(ex, "Error getting training sessions");
         return BadRequest();
      }
   }
   
   [HttpPost]
   public async Task<ActionResult<TrainingSession>> Create(TrainingSession trainingSession)
   {
      try
      {
         TrainingSession createdTrainingSession = await _trainingSessionRepository.Create(trainingSession);

         _logger.LogInformation("Training session {Id} was created", createdTrainingSession.Id);

         return Ok(createdTrainingSession);
      }
      catch (Exception ex)
      {
         _logger.LogError(ex, "Error creating training session");
         return StatusCode(500);
      }
   }
   
   [HttpPut("{id:int}")]
   public async Task<IActionResult> Update(int id, TrainingSession trainingSession)
   {
      _logger.LogInformation("Updating training session: {Id}", id);
      try
      {
         if (id != trainingSession.Id)
         {
            _logger.LogWarning("ID in URL does not match training session ID");
            return BadRequest("Id in URL doesn't match.");
         }

         TrainingSession? updatedTrainingSession = await _trainingSessionRepository.Update(id, trainingSession);

         if (updatedTrainingSession == null)
         {
            _logger.LogWarning("Training session with ID {Id} was not found", id);
            return NotFound();
         }

         _logger.LogInformation("Training session with ID {Id} was updated", id);
         return NoContent();
      }
      catch (Exception ex)
      {
         _logger.LogError(ex, "Error updating training session with ID {Id}", id);
         return BadRequest();
      }
   }
   
   [HttpDelete("{id:int}")]
   public async Task<IActionResult> Delete(int id)
   {
      _logger.LogInformation("Deleting training session: {Id}", id);
      try
      {
         var deletedTrainingSession = await _trainingSessionRepository.Delete(id);

         if (deletedTrainingSession == null)
         {
            _logger.LogWarning("Training session with ID {Id} was not found", id);
            return NotFound();
         }

         _logger.LogInformation("Training session with ID {Id} was deleted", id);
         return NoContent();
      }
      catch (Exception ex)
      {
         _logger.LogError(ex, "Error deleting training session with ID {Id}", id);
         return BadRequest();
      }
   }
   
      
}