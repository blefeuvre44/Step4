using System.ComponentModel.DataAnnotations;

namespace ContactsApi.DTOs;

/// <summary>
/// Data Transfer Object used for creating and updating contacts.
/// </summary>
public class ContactDto
{
    /// <summary>
    /// Contact first name.
    /// </summary>
    [Required]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Contact last name.
    /// </summary>
    [Required]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Contact email.
    /// </summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}