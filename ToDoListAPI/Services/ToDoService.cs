using Microsoft.AspNetCore.Mvc;
using ToDoListAPI.DTO;
using ToDoListAPI.Models;
using ToDoListAPI.Repository;

namespace ToDoListAPI.Services
{
    public class ToDoService
    {
        ToDoRepository repository;
        public ToDoService(ToDoRepository repository)
        {
            this.repository = repository;
        }

        public List<ToDoDTO> GetAll()
        {
            List<ToDo> toDos = repository.SelectAll();

            if (toDos.Count == 0)
                return new List<ToDoDTO>();
            else
            {
                List<ToDoDTO> toDoDTOs = new List<ToDoDTO>();

                foreach (ToDo toDo in toDos)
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
                return toDoDTOs;
            }
        }

        public ToDoDTO? GetById(int id) 
        {
            ToDo? todo = repository.SelectById(id);

            if (todo == null) return null;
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

                return todoDTO;
            }
        }

        public ToDoDTO Add(ToDoDTO toDoDTO)
        {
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

            return new ToDoDTO
            {
                id = toDo.id,
                Title = toDo.title,
                Description = toDo.description,
                IsCompleted = toDo.IsCompleted,
                DueDate = toDo.DueDate
            };
        }

        public string Edit(int id, ToDoDTO toDoDTO)
        {
            if (toDoDTO == null) return " ";

            var existingToDo = repository.SelectById(id);
            if (existingToDo == null) return " ";

            if (existingToDo.title == toDoDTO.Title &&
            existingToDo.description == toDoDTO.Description &&
            existingToDo.IsCompleted == toDoDTO.IsCompleted &&
            existingToDo.DueDate == toDoDTO.DueDate)
            {
                return "NoChanges";
            }

            existingToDo.title = toDoDTO.Title;
            existingToDo.description = toDoDTO.Description;
            existingToDo.IsCompleted = toDoDTO.IsCompleted;
            existingToDo.DueDate = toDoDTO.DueDate;

            repository.Update(existingToDo);
            repository.Save();

            return "Updated";
        }
        
        public bool Delete(int id)
        {
            var toDo = repository.SelectById(id);
            if (toDo == null) return false;

            repository.Delete(toDo);
            repository.Save();

            return true;
        }
    }
}