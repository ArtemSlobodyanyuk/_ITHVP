using System.Net.Http.Json;
using System.Text.Json;

namespace UserDirectory;

internal sealed class UsersApiClient
{
    private const string UsersUrl = "https://jsonplaceholder.typicode.com/users";
    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(10) };

    public async Task<DirectoryUser[]> GetUsersAsync()
    {
        using var response = await Client.GetAsync(UsersUrl).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var users = await response.Content.ReadFromJsonAsync<DirectoryUser[]>().ConfigureAwait(false);
        if (users is null || users.Any(user =>
            string.IsNullOrWhiteSpace(user?.Name) ||
            string.IsNullOrWhiteSpace(user.Email) ||
            string.IsNullOrWhiteSpace(user.Address?.City)))
        {
            throw new JsonException("Очікувався список користувачів з іменами, email і містами.");
        }

        return users;
    }
}
