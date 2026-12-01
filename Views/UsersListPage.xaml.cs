using AppProject.Models;
using AppProject.Services;

namespace AppProject.Views;

public partial class UsersListPage : ContentPage
{
    private readonly DBMokup _db = new();

    public List<AppUser> Users { get; private set; }

    public UsersListPage()
    {
        InitializeComponent();
        Users = _db.GetAllUsers();
        BindingContext = this;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Users = _db.GetAllUsers();
        OnPropertyChanged(nameof(Users));
    }

    private async void OnUserSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is AppUser selectedUser)
        {
            if (sender is CollectionView cv)
                cv.SelectedItem = null;

            var parameters = new Dictionary<string, object>
            {
                { "user", selectedUser }
            };

            await Shell.Current.GoToAsync(nameof(UserDetailsPage), parameters);
        }
    }
}
