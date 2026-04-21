using System.ComponentModel.DataAnnotations;

namespace APBD_TASK5.Models;

public class Reservation
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    
    [Required]
    [MinLength(1)]
    public string OrganizerName { get; set; }
    [Required]
    [MinLength(1)]
    public string Topic { get; set; }
    
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    
    public TimeOnly EndTime { get; set; }
    public string Status { get; set; }
}