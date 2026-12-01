using System.Windows.Input;
using AppProject.Views;

namespace AppProject.ViewModels;

public class AppShellViewModel : ViewModelBase
{
    public bool IsAdmin => (Application.Current as App)?.CurrentUser?.IsAdmin ?? false;

    public string CurrentUserDisplay
    {
        get
        {
            var user = (Application.Current as App)?.CurrentUser;
            if (user == null)
                return "Guest";

            var fullName = $"{user.FirstName} {user.LastName}".Trim();
            return string.IsNullOrEmpty(fullName) ? user.UserEmail : $"{fullName} ({user.UserEmail})";
        }
    }

    public ICommand LogoutCommand { get; }
    public ICommand AdminActionCommand { get; }

    public AppShellViewModel()
    {
        LogoutCommand = new Command(Logout);
        AdminActionCommand = new Command(OnAdminAction);
    }

    private void Logout()
    {
        if (Application.Current is App app)
        {
            app.CurrentUser = null;
            OnPropertyChanged(nameof(IsAdmin));
            OnPropertyChanged(nameof(CurrentUserDisplay));

            var signInNav = new NavigationPage(new SignInPage());
            if (app.Windows.Count > 0)
                app.Windows[0].Page = signInNav;
            else
                app.MainPage = signInNav;
        }
    }

    private async void OnAdminAction()
    {
        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync("//UsersListPage");
        }
    }
}
