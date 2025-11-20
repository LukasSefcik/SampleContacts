namespace SampleContacts.Models;

public record User(
    int Id,
    string Email,
    string PasswordHash,
    bool IsAdmin = false
);
