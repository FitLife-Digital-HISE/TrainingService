using Microsoft.AspNetCore.Mvc;
using TrainingService.Models;
using TrainingService.Repositories;

namespace TrainingService.Controllers;

public class TrainingController : ControllerBase
{
   private TrainingRepository _trainingRepository;

   public TrainingController(TrainingRepository trainingRepository)
   {
      _trainingRepository = trainingRepository;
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
      
      
      
}