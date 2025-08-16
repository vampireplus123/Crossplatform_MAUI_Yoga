namespace MauiApp1.Views;

public partial class CartPage : ContentPage
{
    public CartPage()
    {
        InitializeComponent();
    }

    private async void OnConfirmBookingClicked(object sender, EventArgs e)
    {
        string email = emailEntry.Text;
        if (string.IsNullOrWhiteSpace(email))
        {
            await DisplayAlert("Error", "Please enter your email.", "OK");
            return;
        }

        // Ở đây bạn sẽ gọi FirebaseService để lưu booking
        await DisplayAlert("Success", "Your booking has been confirmed!", "OK");
    }
}