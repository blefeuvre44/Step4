using System.Collections.Concurrent;
using ContactsApi.Models;

namespace ContactsApi.Services;

/// <summary>
/// In-memory contact repository using thread-safe storage.
/// </summary>
public class InMemoryContactRepository : IContactRepository
{
    private readonly ConcurrentDictionary<int, Contact> _contacts = new();
    private int _idCounter = 0;


    /// <summary>
    /// Returns all contacts with optional search and pagination.
    /// </summary>
    public IEnumerable<Contact> GetAll(string? query, int page, int pageSize)
    {
        var result = _contacts.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var q = query.ToLower();
            result = result.Where(c =>
                c.FirstName.ToLower().Contains(q) ||
                c.LastName.ToLower().Contains(q) ||
                c.Email.ToLower().Contains(q));
        }

        return result
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
    }


    /// <summary>
    /// Returns a contact by its id.
    /// </summary>
    public Contact? GetById(int id)
    {
        _contacts.TryGetValue(id, out var contact);
        return contact;
    }

    /// <summary>
    /// Adds a new contact
    /// </summary>
    public Contact Add(Contact contact)
    {
        contact.Id = Interlocked.Increment(ref _idCounter);
        _contacts[contact.Id] = contact;
        return contact;
    }

    /// <summary>
    /// Updates an existing contact.
    /// </summary>
    public bool Update(int id, Contact contact)
    {
        if (!_contacts.ContainsKey(id))
            return false;

        contact.Id = id;
        _contacts[id] = contact;
        return true;
    }

    /// <summary>
    /// Deletes a contact by id.
    /// </summary>
    public bool Delete(int id)
    {
        return _contacts.TryRemove(id, out _);
    }
}