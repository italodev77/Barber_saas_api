namespace barber_saas.Users.DTOS;

public class UserResponseDTO
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}