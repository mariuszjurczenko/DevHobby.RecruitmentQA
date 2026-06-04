namespace DevHobby.RecruitmentQA;

public class UserServiceBad
{
    public void Register(string email, string password)
    {
        // Walidacja
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Invalid email");

        // Hashowanie 
        var hash = Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(password)));

        // Zapis
        Console.WriteLine($"INSERT INTO Users (Email, PasswordHash) VALUES ('{email}', '{hash}')");

        // Wysyłka 
        Console.WriteLine($"SMTP: Welcome email sent to {email}");
    }
}

public class UserRegistrationService(
    UserValidator validator,
    IPasswordHasher hasher,
    IUserRepository repository,
    IWelcomeEmailSender emailSender)
{
    public async Task RegisterAsync(RegisterUserCommand cmd)
    {
        validator.Validate(cmd);

        if (repository.Exists(cmd.Email))
            throw new InvalidOperationException($"User '{cmd.Email}' already exists.");

        var hash = hasher.Hash(cmd.Password);
        repository.Save(cmd.Email, hash);

        await emailSender.SendAsync(cmd.Email);
    }
}

public record RegisterUserCommand(string Email, string Password);

public class UserValidator
{
    public void Validate(RegisterUserCommand cmd)
    {
        if (string.IsNullOrWhiteSpace(cmd.Email) || !cmd.Email.Contains('@'))
            throw new ArgumentException("Invalid email format");
        if (cmd.Password.Length < 8)
            throw new ArgumentException("Password too short");
    }
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

// TYLKO DO DEMONSTRACJI SRP — NIE używaj SHA256 do haseł w produkcji!
// SHA256 jest szybki → podatny na brute-force, brak soli → rainbow tables.
// W produkcji: Microsoft.AspNetCore.Identity.PasswordHasher<T> (PBKDF2 + salt)
// lub biblioteka BCrypt.Net-Next.
public class Sha256PasswordHasher : IPasswordHasher
{
    public string Hash(string password) =>
        Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(password)));

    public bool Verify(string password, string hash)
        => Hash(password) == hash;
}

public interface IUserRepository
{
    void Save(string email, string passwordHash);
    bool Exists(string email);
}

public interface IWelcomeEmailSender
{
    Task SendAsync(string email);
}
