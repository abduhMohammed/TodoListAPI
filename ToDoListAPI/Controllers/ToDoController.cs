using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDoListAPI.DTO;
using ToDoListAPI.Models;
using ToDoListAPI.Repository;

namespace ToDoListAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        ToDoRepository repository;
        public ToDoController(ToDoRepository repository)
        {
            this.repository = repository; 
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetAll()
        {
            List<ToDo> toDos = repository.SelectAll();

            if (toDos.Count == 0)
                return NotFound();
            else
            {
                List<ToDoDTO> toDoDTOs = new List<ToDoDTO>();   
                
                foreach(ToDo toDo in toDos)
                {
                    ToDoDTO toDoDTO = new ToDoDTO()
                    {
                        id = toDo.id,
                        Title = toDo.title,
                        Description = toDo.description,
                        IsCompleted = toDo.IsCompleted,
                        DueDate = toDo.DueDate
                    };

                    toDoDTOs.Add(toDoDTO);
                }
                return Ok(toDoDTOs);
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetById(int id) 
        {
            ToDo todo = repository.SelectById(id);

            if(todo.id != id) return BadRequest();
            if(todo == null) 
                return NotFound();
            else
            {
                ToDoDTO todoDTO = new ToDoDTO()
                {
                    id = todo.id,
                    Title = todo.title,
                    Description = todo.description,
                    IsCompleted = todo.IsCompleted,
                    DueDate = todo.DueDate
                };

                return Ok(todoDTO);
            }

        }

        [HttpPost]
        public IActionResult Add([FromBody]ToDoDTO toDoDTO)
        {
            if(toDoDTO == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();

            ToDo toDo = new ToDo()
            {
                id = toDoDTO.id,
                title = toDoDTO.Title,
                description = toDoDTO.Description,
                IsCompleted = toDoDTO.IsCompleted,
                DueDate = toDoDTO.DueDate
            };

            repository.Add(toDo);
            repository.Save();

            return Created("ay7age", toDoDTO);
        }

        [HttpPut("{id}")]
        public IActionResult Edit(int id, [FromBody]ToDoDTO toDoDTO)
        {
            if(toDoDTO == null) return BadRequest();

            var existingToDo = repository.SelectById(id);
            if(existingToDo == null) return NotFound();

            if (!ModelState.IsValid) return BadRequest();

            existingToDo.id = toDoDTO.id;
            existingToDo.title = toDoDTO.Title;
            existingToDo.description = toDoDTO.Description;
            existingToDo.IsCompleted = toDoDTO.IsCompleted;
            existingToDo.DueDate = toDoDTO.DueDate;

            repository.Update(existingToDo);
            repository.Save();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            ToDo toDo = repository.SelectById(id);
            
            if (toDo == null) return NotFound();
            if(toDo.id == id) return BadRequest();
            if(!ModelState.IsValid) return BadRequest();

            repository.Delete(toDo);
            repository.Save();

            return NoContent();
        }


    }
}
