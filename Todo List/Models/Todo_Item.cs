using Todo_List.Interface;
using System.ComponentModel.DataAnnotations;

namespace Todo_List.Models
{
    public class Todo_Item: I_Item
    {
        int _id;
        string _task;
        int _priority;

        [Key]
        public int ID 
        {
            get { return _id; }
            set { _id = value; }
        }

        [Required]
        public string Task
        {
            get { return _task; }
            set { _task = value; }
        }

        [Required]
        public int Priority
        {
            get { return _priority; }
            set { _priority = value > 0 ? value : 0; }
        }

        public Todo_Item()
        {
            _id = 0;
            _task = "";
            _priority = 0;
        }

        public Todo_Item(int id, string task, int prior)
        {
            _id = id;
            _task = task;
            _priority = prior;
        }

        public void SetPriority(int _prior)
        {
            if(_prior > 0)
                _priority = _prior;
            else
                _priority = 0;
        }

    }
}
