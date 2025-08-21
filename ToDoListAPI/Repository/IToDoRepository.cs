using ToDoListAPI.Models;

namespace ToDoListAPI.Repository
{
    public interface IToDoRepository
    {
        public List<ToDo> SelectAll();

        public ToDo SelectById(int id);

        public void Add(ToDo toDo);

        public void Update(ToDo toDo);

        public void Delete(ToDo toDo);

        public void Save();
    }
}