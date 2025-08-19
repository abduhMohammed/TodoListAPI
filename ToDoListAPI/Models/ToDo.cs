using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToDoListAPI.Models
{
    public class ToDo
    {
        public int id { get; set; }

        public string title { get; set; }

        public string description { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime createdAt { get; set; } = DateTime.Now;
        
        public DateTime? DueDate { get; set; }
    }
}