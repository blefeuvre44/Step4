using ContactsApi.Models;

namespace ContactsApi.Services;

/// <summary>
/// Defines operations for managing contacts.
/// </summary>
public interface IContactRepository
{
    IEnumerable<Contact> GetAll(string? query, int page, int pageSize);
    Contact? GetById(int id);
    Contact Add(Contact contact);
    bool Update(int id, Contact contact);
    bool Delete(int id);
}