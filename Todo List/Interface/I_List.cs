namespace Todo_List.Interface
{
    public interface I_List
    {

        void AddItem(string description, int priority);

        void RemoveItem(int id);

        string GetMissingPriority();

        void UpdatePriority(int id, int priority);
    }
}
