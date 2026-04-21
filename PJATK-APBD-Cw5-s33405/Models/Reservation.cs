using PJATK_APBD_Cw5_s33405.Enums;

namespace PJATK_APBD_Cw5_s33405.Models;

public class Reservation(int roomId, string organizationName, string topic, DateTime date, int startHour, int endHour, Status status)
{
    private static int _idGenerator = 0;
    public int Id { get; set; } = ++_idGenerator;
    public int RoomId { get; set; } = roomId;
    public string OrganizationName { get; set; } = organizationName;
    public string Topic { get; set; } = topic;
    public DateTime Date { get; set; } = date;
    public int StartHour { get; set; } = startHour;
    public int EndHour { get; set; } = endHour;
    public Status Status { get; set; } = status;

}