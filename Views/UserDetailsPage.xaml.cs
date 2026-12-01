using AppProject.Models;

namespace AppProject.Views;

[QueryProperty(nameof(SelectedUser), "user")]
public partial class UserDetailsPage : ContentPage
{
    private AppUser? _selectedUser;

    public AppUser? SelectedUser
    {
        get => _selectedUser;
        set
        {
            if (_selectedUser != value)
            {
                _selectedUser = value;
                OnPropertyChanged();
            }
        }
    }

    public UserDetailsPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        if (Shell.Current.Navigation.NavigationStack.Count > 1)
            await Shell.Current.GoToAsync("..");
        else
            await Shell.Current.GoToAsync("//UsersListPage");
    }
}
