using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TrainingService.Models;
using TrainingService.Repositories;

namespace TrainingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingController : ControllerBase
{
   private ITrainingRepository _trainingRepository;

   public TrainingController(ITrainingRepository trainingRepository)
   {
      _trainingRepository = trainingRepository;
   }
   
   [HttpGet("version")]
   public IActionResult GetVersion()
   {
      var version = FileVersionInfo
         .GetVersionInfo(typeof(Program).Assembly.Location)
         .ProductVersion;

      return Ok(new
      {
         Service = "TrainingService",
         Version = version
      });
   }

   [HttpGet("{id}")]
   public async Task<ActionResult<TrainingSession?>> GetById(int id)
   {
      try
      {
         var trainingSession = await _trainingRepository.GetById(id);
         if (trainingSession == null)
         {
            return NotFound();
         }

         return Ok(trainingSession);
      }
      catch (Exception ex)
      {
         Console.WriteLine(ex.Message);
         return BadRequest();
      }
   }
   [HttpGet]
   public async Task<ActionResult<IEnumerable<TrainingSession>>> GetAll()
   {
      List<TrainingSession> trainingSessions = await _trainingRepository.GetAll();
      return Ok(trainingSessions);
   }
   
   [HttpPost]
   public async Task<ActionResult<TrainingSession>> Create(TrainingSession trainingSession)
   {
      TrainingSession createdTrainingSession = await _trainingRepository.Create(trainingSession);

      return Ok(createdTrainingSession);
   }
   
   [HttpPut("{id}")]
   public async Task<IActionResult> Update(int id, TrainingSession trainingSession)
   {
      if (id != trainingSession.Id)
      {
         return BadRequest("Id in URL doesn't match.");
      }

      TrainingSession? updatedTrainingSession = await _trainingRepository.Update(id, trainingSession);

      if (updatedTrainingSession == null)
      {
         return NotFound();
      }

      return NoContent();
   }
   
   [HttpDelete("{id}")]
   public async Task<IActionResult> Delete(int id)
   {
      var deletedTrainingSession = await _trainingRepository.Delete(id);

      if (deletedTrainingSession == null)
      {
         return NotFound();
      }

      return NoContent();
   }
   
   
      
}