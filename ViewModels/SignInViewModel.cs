using System.Windows.Input;
using AppProject.Helpers;
using AppProject.Services;
using AppProject.Views;

namespace AppProject.ViewModels;

public class SignInViewModel : ViewModelBase
{
    #region Private Fields
    private readonly DBMokup _db;
    private string _userName = string.Empty;
    private string _password = string.Empty;
    private string _loginMessage = string.Empty;
    private bool _signInMessageVisible;
    private Color _signInMessageColor = Colors.Red;
    private bool _entryAsPassword;
    private string _passwordIconCode = string.Empty;
    #endregion

    #region Constructor
    public SignInViewModel()
    {
        _entryAsPassword = true;
        _passwordIconCode = FontHelper.CLOSED_EYE_ICON;
        _signInMessageVisible = false;
        _loginMessage = string.Empty;
        _signInMessageColor = Colors.Red;
        _db = new DBMokup();

        ShowPasswordCommand = new Command(TogglePassordButton);
        SignInCommand = new Command(SignIn, () =>
            !(string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(UserPassword)));
        NavigateToSignUpCommand = new Command(NavigateToSignUp);
    }
    #endregion

    #region Commands
    public ICommand ShowPasswordCommand { get; }
    public ICommand SignInCommand { get; }
    public ICommand NavigateToSignUpCommand { get; }
    #endregion

    #region Private Methods
    private void TogglePassordButton()
    {
        if (EntryAsPassword)
            PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
        else
            PasswordIconCode = FontHelper.OPEN_EYE_ICON;

        EntryAsPassword = !EntryAsPassword;
    }

    private void SignIn()
    {
        SignInMessageVisible = true;
        var user = _db.GetUser(UserName, UserPassword);
        if (user != null)
        {
            LoginMessage = AppMessages.SignInMessageSuccess;
            SignInMessageColor = Colors.Green;

            if (Application.Current is App app)
            {
                app.CurrentUser = user;
                var shell = new AppShell();
                if (app.Windows.Count > 0)
                    app.Windows[0].Page = shell;
                else
                    app.MainPage = shell;
            }
        }
        else
        {
            LoginMessage = AppMessages.SignMessageFail;
            SignInMessageColor = Colors.Red;
        }
    }

    private async void NavigateToSignUp()
    {
        if (Application.Current?.MainPage is NavigationPage navPage)
        {
            await navPage.PushAsync(new SignUpPage());
        }
        else if (Application.Current != null)
        {
            Application.Current.MainPage = new SignUpPage();
        }
    }
    #endregion

    #region Public Properties
    public string UserName
    {
        get => _userName;
        set
        {
            if (_userName != value)
            {
                _userName = value;
                OnPropertyChanged();
                (SignInCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string UserPassword
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
                (SignInCommand as Command)?.ChangeCanExecute();
            }
        }
    }

    public string LoginMessage
    {
        get => _loginMessage;
        set
        {
            if (_loginMessage != value)
            {
                _loginMessage = value;
                OnPropertyChanged();
            }
        }
    }

    public bool SignInMessageVisible
    {
        get => _signInMessageVisible;
        set
        {
            if (_signInMessageVisible != value)
            {
                _signInMessageVisible = value;
                OnPropertyChanged();
            }
        }
    }

    public Color SignInMessageColor
    {
        get => _signInMessageColor;
        set
        {
            if (_signInMessageColor != value)
            {
                _signInMessageColor = value;
                OnPropertyChanged();
            }
        }
    }

    public bool EntryAsPassword
    {
        get => _entryAsPassword;
        set
        {
            if (_entryAsPassword != value)
            {
                _entryAsPassword = value;
                OnPropertyChanged();
            }
        }
    }

    public string PasswordIconCode
    {
        get => _passwordIconCode;
        set
        {
            if (_passwordIconCode != value)
            {
                _passwordIconCode = value;
                OnPropertyChanged();
            }
        }
    }
    #endregion
}
