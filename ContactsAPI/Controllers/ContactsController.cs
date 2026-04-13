using Microsoft.AspNetCore.Mvc;
using ContactsApi.DTOs;
using ContactsApi.Models;
using ContactsApi.Services;

namespace ContactsApi.Controllers;

/// <summary>
/// Manages CRUD operations for contacts.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ContactsController : ControllerBase
{
    private readonly IContactRepository _repository;


    /// <summary>
    /// Constructor with dependency injection.
    /// </summary>
    public ContactsController(IContactRepository repository)
    {
        _repository = repository;
    }


    // GET /api/Contacts?q=term&page=1&pageSize=10
    /// <summary>
    /// Returns all contacts with optional search and pagination.
    /// </summary>
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var contacts = _repository.GetAll(q, page, pageSize);
        return Ok(contacts);
    }


    // GET /api/Contacts/{id}
    /// <summary>
    /// Returns a contact by id.
    /// </summary
    [HttpGet("{id:int}")]
    public ActionResult<Contact> GetById(int id)
    {
        var contact = _repository.GetById(id);

        if (contact is null)
            return NotFound();

        return Ok(contact);
    }

    // POST /api/Contacts
    /// <summary>
    /// Creates a new contact.
    /// </summary>
    [HttpPost]
    public ActionResult<Contact> Create(ContactDto dto)
    {
        var contact = new Contact
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email
        };

        var created = _repository.Add(contact);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/Contacts/{id}
    /// <summary>
    /// Updates an existing contact.
    /// </summary>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, ContactDto dto)
    {
        var contact = new Contact
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email
        };

        var success = _repository.Update(id, contact);

        if (!success)
            return NotFound();

        return Ok(contact);
    }

    // DELETE /api/Contacts/{id}
    /// <summary>
    /// Deletes a contact.
    /// </summary>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _repository.Delete(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}