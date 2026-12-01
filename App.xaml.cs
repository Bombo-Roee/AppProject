using AppProject.Models;

namespace AppProject;

public partial class App : Application
{
	public AppUser? CurrentUser { get; set; } = null;

	public App()
	{
		InitializeComponent();

		MainPage = new NavigationPage(new Views.SignInPage());
	}
}
