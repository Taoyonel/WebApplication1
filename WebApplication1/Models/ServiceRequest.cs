namespace SkillHub.Models;

public class ServiceRequest
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public int RequesterId { get; set; }
    public int ProviderId { get; set; }
    public string Message { get; set; }
    public string Status { get; set; } 
    public DateTime DateSent { get; set; }
    public int Rating { get; set; } 

}