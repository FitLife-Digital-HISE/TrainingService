using System.Diagnostics;
using Clients;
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

      _logger.LogInformation(1, $"TrainingService responding from {ipaddr}");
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
   [Authorize]
   public async Task<ActionResult<TrainingSession?>> GetById(int id)
   {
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
   [Authorize]
   public async Task<ActionResult<IEnumerable<TrainingSession>>> GetAll()
   {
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
   [Authorize]
   public async Task<ActionResult<TrainingSession>> Create(TrainingSession trainingSession)
   {
      try
      {
         var personalTraining = await _personalTrainingRepository.GetById(
            trainingSession.PersonalTrainingId);

         if (personalTraining == null)
         {
            _logger.LogError(
               "Personal training with ID {Id} was not found",
               trainingSession.PersonalTrainingId);

            return NotFound("Personal training does not exist");
         }
         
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
   [Authorize]
   public async Task<IActionResult> Update(int id, TrainingSession trainingSession)
   {
      try
      {
         var personalTraining = await _personalTrainingRepository.GetById(
            trainingSession.PersonalTrainingId);

         if (personalTraining == null)
         {
            _logger.LogError(
               "Personal training with ID {Id} was not found",
               trainingSession.PersonalTrainingId);

            return NotFound("Personal training does not exist");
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
   [Authorize]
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