

namespace APBD_Task2.Models
{
    public class Laptop : Equipment
    {
        public int RamGb { get; set; }

        public int ScreenSizeInch { get; set; }

        public Laptop(string name, int ramgb, int screen) : base(name){ 
                RamGb = ramgb;
                ScreenSizeInch = screen;
        }
    }
}