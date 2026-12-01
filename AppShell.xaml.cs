using AppProject.ViewModels;
using AppProject.Views;

namespace AppProject;

public partial class AppShell : Shell
{
	public AppShell() : this(new AppShellViewModel())
	{
	}

	public AppShell(AppShellViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;

		Routing.RegisterRoute(nameof(UserDetailsPage), typeof(UserDetailsPage));
		Routing.RegisterRoute(nameof(SignUpPage), typeof(SignUpPage));
		Routing.RegisterRoute(nameof(SignInPage), typeof(SignInPage));
	}
}
