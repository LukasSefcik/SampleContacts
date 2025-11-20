using System.ComponentModel.DataAnnotations;

namespace SampleContacts.ViewModels;

/// <summary>
/// View model representing person.
/// </summary>
public record PersonViewModel(
    [property: Required]
    [property: MaxLength(50)]
    string FirstName,
    
    [property: MaxLength(50)] 
    string LastName,
    
    [property: MaxLength(255)]
    [property: EmailAddress]
    string Email
);