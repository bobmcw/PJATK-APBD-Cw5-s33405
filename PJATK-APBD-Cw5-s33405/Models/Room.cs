namespace PJATK_APBD_Cw5_s33405.Models;

public class Room(string name, int buildingCode, int floor, int capacity, bool hasProjector )
{
   private static int _idGenerator = 0;
   public int Id { get; } = _idGenerator++;
   public string Name { get; set; } = name;
   public int BuildingCode { get; set; } = buildingCode;
   public int Floor { get; set; } = floor;
   public int Capacity { get; set; } = capacity;
   public bool HasProjector { get; set; } = hasProjector;
   public bool IsActive { get; set; } = true;

}