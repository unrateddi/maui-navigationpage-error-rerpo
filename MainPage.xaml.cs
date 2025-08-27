namespace MauiNavigationSample
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object? sender, EventArgs e)
        {
            if (App.UseAppShell)
                await Shell.Current.GoToAsync(nameof(SecondPage));
            else
                await Navigation.PushAsync(new SecondPage());
        }
    }
}
