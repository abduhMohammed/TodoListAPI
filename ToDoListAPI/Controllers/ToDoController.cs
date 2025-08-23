using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ToDoListAPI.DTO;
using ToDoListAPI.Models;
using ToDoListAPI.Repository;
using ToDoListAPI.Services;

namespace ToDoListAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        ToDoService doService;
        public ToDoController(ToDoService doService)
        {
            this.doService = doService;
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetAll()
        {
            List<ToDoDTO> todos = doService.GetAll();
            return Ok(todos);
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetById(int id)
        {
            ToDoDTO? todo = doService.GetById(id);
            if (todo == null) return NotFound();
            return Ok(todo);
        }

        [HttpPost]
        public IActionResult Add([FromBody] ToDoDTO toDoDTO)
        {
            if (toDoDTO == null) return BadRequest("Todo cannot be null");
            if (!ModelState.IsValid) return BadRequest();

            var Created = doService.Add(toDoDTO);

            return CreatedAtAction("GetById", new { id = Created.id }, Created);
        }


        [HttpPut("{id}")]
        public IActionResult Edit(int id, [FromBody] ToDoDTO toDoDTO)
        {
            if (!ModelState.IsValid) return BadRequest();

            var updated = doService.Edit(id, toDoDTO);
            if (updated == "NotFound") return NotFound();
            if (updated == "NoChanges") return Ok(new { message = "No changes were made to the Todo" });

            return Ok(new { message = "Todo updated successfully" });
        }

        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            var deleted = doService.Delete(id);
            if(!deleted) return NotFound();

            return NoContent();
        }
    }
}
