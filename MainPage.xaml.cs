using AppProject.Models;

namespace AppProject;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		var currentUser = (Application.Current as App)?.CurrentUser;
		if (currentUser != null)
		{
			WelcomeLabel.Text = $"Welcome, {currentUser.FirstName} {currentUser.LastName}!";
		}
	}

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		count++;

		if (count == 1)
			CounterBtn.Text = $"Clicked {count} time";
		else
			CounterBtn.Text = $"Clicked {count} times";

		SemanticScreenReader.Announce(CounterBtn.Text);
	}

	private async void OnGoToFirstPageWithParamsClicked(object? sender, EventArgs e)
	{
		int id = 100;
		string str = "test_received";
		await Shell.Current.GoToAsync($"//FirstPage?intParam={id}&stringParam={str}");
	}

	private async void OnGoToFirstPageWithUserClicked(object? sender, EventArgs e)
	{
		var user = (Application.Current as App)?.CurrentUser ?? new AppUser
		{
			FirstName = "User",
			LastName = "Received",
			UserEmail = "user@mail.com"
		};

		var parameters = new Dictionary<string, object>
		{
			{ "user", user }
		};

		await Shell.Current.GoToAsync("//FirstPage", parameters);
	}

	private async void OnGoToSecondPageClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//SecondPage");
	}
}
