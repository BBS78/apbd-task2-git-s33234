namespace APBD_TASK2.Models
{
    public abstract class Equipment
    {

        private static int _nextid = 1;

        public int IdEquipment { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }


        public EquipmentStatus Status { get; set; }

        public DataTime AddedDate { get; set; }

        protected Equipment(string name, string description = "", EquipmentStatus status, DataTime addedDate)
        {
            IdEquipment = _nextid++;
            Name = name;
            Description = description;
            Status = status;
            AddedDate = addedDate;
        }
    }
}