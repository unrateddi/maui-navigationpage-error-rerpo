namespace MauiNavigationSample;

public partial class SecondPage : ContentPage
{
    public SecondPage()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        if (App.UseAppShell)
            await Shell.Current.GoToAsync("..", true);
        else
            await Navigation.PopAsync();
    }
}