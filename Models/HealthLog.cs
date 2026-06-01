using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalHealthTracker.Models;

public class HealthLog
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string UserId { get; set; } = string.Empty;
    
    [ForeignKey("UserId")]
    public virtual ApplicationUser? User { get; set; }
    
    [Required]
    public DateTime LogDate { get; set; }
    
    // Core metrics
    public int Calories { get; set; }
    public int Steps { get; set; }
    public double SleepHours { get; set; }
    
    // Additional recommended metrics
    public int WaterIntakeMl { get; set; }
    public int HeartRateBpm { get; set; }
    public double WeightKg { get; set; } 
}
