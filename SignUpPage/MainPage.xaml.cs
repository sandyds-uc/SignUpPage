namespace SignUpPage
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            UsernameEntry.Text = string.Empty; 
            EmailEntry.Text = string.Empty;
            PasswordEntry.Text = string.Empty;
            ConfirmPasswordEntry.Text = string.Empty;
            ErrorMsg.IsVisible = false;
            ErrorMsg.Text = string.Empty;
        }
        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text;
            string email = EmailEntry.Text;
            string password = PasswordEntry.Text;
            string confirmPassword = ConfirmPasswordEntry.Text;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ErrorMsg.Text = "You are missing required information dodo bird!";
                ErrorMsg.IsVisible = true;
                return;
            }
            if (password != confirmPassword)
            {
                ErrorMsg.Text = "Hey! Knucklehead! Those passwords don't match!";
                ErrorMsg.IsVisible = true;
                return;
            }
            ErrorMsg.IsVisible = false;
            await Shell.Current.GoToAsync($"{ nameof(ProfilePage)}?username={username}&email={email}");
        }
    }
}
