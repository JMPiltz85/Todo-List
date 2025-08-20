namespace Todo_List.Interface
{
    public interface I_Item
    {

        int ID { get; set; }
        string Task { get; set; }
        int Priority { get; set; }
        void SetPriority(int _prior);

    }
}
