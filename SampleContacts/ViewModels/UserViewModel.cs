using System.ComponentModel.DataAnnotations;

namespace SampleContacts.ViewModels;

/// <summary>
/// View model representing User.
/// </summary>
public record UserViewModel(
    [property: Required]
    [property: MaxLength(255)]
    [property: EmailAddress]
    string Email,
    
    [property: Required]
    [property: MaxLength(255)]
    string Password
);