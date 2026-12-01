using AppProject.Models;

namespace AppProject.Views;

[QueryProperty(nameof(ReceivedIntParam), "intParam")]
[QueryProperty(nameof(ReceivedStringParam), "stringParam")]
[QueryProperty(nameof(ReceivedUser), "user")]
public partial class FirstPage : ContentPage
{
    private int _receivedIntParam = 5;
    private string _receivedStringParam = "Default String";
    private AppUser? _receivedUser;

    public int ReceivedIntParam
    {
        get => _receivedIntParam;
        set
        {
            if (_receivedIntParam != value)
            {
                _receivedIntParam = value;
                OnPropertyChanged();
            }
        }
    }

    public string ReceivedStringParam
    {
        get => _receivedStringParam;
        set
        {
            if (_receivedStringParam != value)
            {
                _receivedStringParam = value;
                OnPropertyChanged();
            }
        }
    }

    public AppUser? ReceivedUser
    {
        get => _receivedUser;
        set
        {
            if (_receivedUser != value)
            {
                _receivedUser = value;
                if (_receivedUser != null)
                {
                    ReceivedStringParam = $"{_receivedUser.FirstName} {_receivedUser.LastName} ({_receivedUser.UserEmail})";
                }
                OnPropertyChanged();
            }
        }
    }

    public FirstPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        if (Shell.Current.Navigation.NavigationStack.Count > 1)
            await Shell.Current.GoToAsync("..");
        else
            await Shell.Current.GoToAsync("//MainPage");
    }
}
