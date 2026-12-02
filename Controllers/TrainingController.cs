using Microsoft.AspNetCore.Mvc;
using TrainingService.Models;

namespace TrainingService.Controllers;

public class TrainingController : ControllerBase
{
   private TrainingRepository _trainingRepository;

   [HttpGet("{id}")]
   public async Task<ActionResult<TrainingSession>> GetById(int id)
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