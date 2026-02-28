using System;
using Microsoft.Maui.Controls;
namespace SignUpPage;
[QueryProperty(nameof(Username), "username")]
[QueryProperty(nameof(Email), "email")]
public partial class ProfilePage : ContentPage
{
	public string Username { get; set; }
	public string Email { get; set; }
	public ProfilePage()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();
		UsernameLabel.Text = Username;
		EmailLabel.Text = Email;
    }
	private async void OnSignOutClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//MainPage");
	}
}