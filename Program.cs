

using APBD_TASK2.Database;

var db = Singleton.Instance;

var laptop1 = new Laptop("Laptop1", 16, 15);
db.EquipmentList.Add(laptop1);