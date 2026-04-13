namespace ContactsApi.Models;

/// <summary>
/// Represents a contact entity.
/// </summary>
public class Contact
{
    /// <summary>
    /// Contact unique identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Contact first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Contact last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Contact email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;
}