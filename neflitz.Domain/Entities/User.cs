namespace neflitz.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; } = String.Empty;
    
    public string PasswordHashed { get; set; } = String.Empty;
}