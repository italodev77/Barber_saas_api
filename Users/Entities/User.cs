using System.ComponentModel.DataAnnotations;

namespace barber_saas.Users.Entities;

public class User
{
    [Key]
    public int UserId { get; set; }
    [Required]
    public string name { get; set; } 
    [Required]
    public string email { get; set; }
    [Required]
    public string hashPassword { get; set; }
}