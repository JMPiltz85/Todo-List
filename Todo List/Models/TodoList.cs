using Todo_List.Interface;

namespace Todo_List.Models
{
    public class TodoList : I_List
    {
        public List<Todo_Item> list { get; set; } = new List<Todo_Item>();
        public int newID { get; set; } = 1;

        public void AddItem(string description, int priority)
        {
            Todo_Item item = new Todo_Item(newID, description, priority);
            newID += 1;

            list.Add(item);

            SortList();
        }

        public void RemoveItem(int id)
        {
            Todo_Item? item = list.FirstOrDefault(m => m.ID == id);

            if (item != null)
            {
                list.Remove(item);
                SortList();
            }

        }

        public string GetMissingPriority()
        {
            string output = string.Empty;
            string message = "The missing priorities are: ";
            Todo_Item? item;
            int maxPriority = list.Max(m => m.Priority);

            for (int i = 1; i < maxPriority; i++)
            {
                //NOTE: checks to see if current priority in list
                item = list.FirstOrDefault(m => m.Priority == i);

                if (item == null && string.IsNullOrEmpty(output))
                    output = i.ToString();
                else if (item == null)
                    output += $",{i}";

            }

            if (!string.IsNullOrEmpty(output))
                message += output;
            else
                message = "There are currently no missing priority values";

                return message;
        }

        public void UpdatePriority(int id, int priority)
        {
            Todo_Item? item = list.FirstOrDefault(m => m.ID == id);

            if (item != null)
            {
                item.Priority = priority;
            }
        }
        

        private void SortList()
        {
            list.Sort(
                (firstObj, secondObj) =>
                {
                    return firstObj.Priority.CompareTo(secondObj.Priority);
                }
            );
        }

    }
}
