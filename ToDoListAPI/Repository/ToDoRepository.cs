using Microsoft.EntityFrameworkCore;
using ToDoListAPI.Models;

namespace ToDoListAPI.Repository 
{
    public class ToDoRepository : IToDoRepository
    {
        AppDbContext db;
        public ToDoRepository(AppDbContext db)
        {
            this.db = db;
        }

        //CRUD Operation
        public List<ToDo> SelectAll()
        {
            return db.Todos.ToList();
        }

        public ToDo SelectById(int id)
        {
            return db.Todos.Find(id);
        }

        public void Add(ToDo toDo)
        {
            db.Todos.Add(toDo);
        }

        public void Update(ToDo toDo)
        {
            db.Todos.Update(toDo);
        }

        public void Delete(ToDo toDo)
        {
            db.Todos.Remove(toDo);
        }

        public void Save()
        {
            db.SaveChanges();
        }
    }
}
