using ContactsApi.DTOs;
using ContactsApi.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace ContactsApi.Tests;

/// <summary>
/// Integration tests for Contacts API.
/// </summary>
public class ContactsControllerTests :
    IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ContactsControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    /// <summary>
    /// Tests contact creation.
    /// </summary>
    [Fact]
    public async Task CreateContact()
    {
        var dto = new ContactDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@doe.com"
        };

        var response = await _client.PostAsJsonAsync("/api/contacts", dto);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var contact = await response.Content.ReadFromJsonAsync<Contact>();
        Assert.True(contact!.Id > 0);
        Assert.Equal("John", contact!.FirstName);
        Assert.Equal("Doe", contact!.LastName);
        Assert.Equal("john@doe.com", contact!.Email);
    }

    /// <summary>
    /// Tests get all contacts.
    /// </summary>
    [Fact]
    public async Task GetContacts()
    {
        var response = await _client.GetAsync("/api/contacts");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    /// Tests delete contact.
    /// </summary>
    [Fact]
    public async Task DeleteContact()
    {
        var dto = new ContactDto
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@smith.com"
        };

        var create = await _client.PostAsJsonAsync("/api/contacts", dto);
        var created = await create.Content.ReadFromJsonAsync<Contact>();

        var delete = await _client.DeleteAsync($"/api/contacts/{created!.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
    }
}