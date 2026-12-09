using System.Net;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace UserDirectory;

public partial class MainWindow : Window
{
    private readonly UsersApiClient _api = new();

    public MainWindow() => InitializeComponent();

    private async void Load_Click(object? sender, RoutedEventArgs e)
    {
        LoadButton.IsEnabled = false;
        StatusText.Text = "Завантаження…";

        try
        {
            var users = await _api.GetUsersAsync();
            UserList.ItemsSource = users;
            UserList.SelectedIndex = users.Length > 0 ? 0 : -1;
            CountText.Text = $"Отримано користувачів: {users.Length}";
            StatusText.Text = "Дані успішно завантажено.";
        }
        catch (HttpRequestException error) when (error.StatusCode is { } statusCode)
        {
            StatusText.Text = statusCode == HttpStatusCode.NotFound
                ? "Помилка HTTP 404. Дані не знайдено."
                : $"Помилка HTTP {(int)statusCode}. Спробуйте ще раз.";
        }
        catch (Exception error) when (error is HttpRequestException or IOException)
        {
            StatusText.Text = "Не вдалося підключитися до сервера.";
        }
        catch (OperationCanceledException)
        {
            StatusText.Text = "Сервер не відповів вчасно. Спробуйте ще раз.";
        }
        catch (JsonException)
        {
            StatusText.Text = "Сервер повернув некоректні дані.";
        }
        finally
        {
            LoadButton.IsEnabled = true;
        }
    }

    private void UserList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var user = UserList.SelectedItem as DirectoryUser;
        SelectionHint.IsVisible = user is null;
        ContactDetails.IsVisible = user is not null;
        NameText.Text = user?.Name;
        EmailText.Text = user?.Email;
        CityText.Text = user?.Address.City;
    }
}
