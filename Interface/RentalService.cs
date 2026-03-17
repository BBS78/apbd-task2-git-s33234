namespace APBD_TASK2.Interface
{
    public interface RentalService
    {
        public void RentEquipment(int idUser, int idEquipment);
        public void ReturnEquipment(int idUser, int idEquipment);
    }
}