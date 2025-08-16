using MauiApp1.Models;
using MauiApp1.Services;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<YogaClass> YogaClasses { get; set; } = new ObservableCollection<YogaClass>();
        private readonly FirebaseService _firestoreService;
        private string currentUserEmail = "";

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
            _firestoreService = new FirebaseService();
            LoadYogaClasses();
        }

        private async void LoadYogaClasses()
        {
            try
            {
                var classes = await _firestoreService.GetYogaClassesAsync();
                YogaClasses.Clear();
                foreach (var item in classes)
                    YogaClasses.Add(item);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private async void OnChangeEmailClicked(object sender, EventArgs e)
        {
            var email = EmailEntry.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(email))
            {
                await DisplayAlert("Warning", "Enter Valid Mail", "OK");
                return;
            }
            currentUserEmail = email;
            CurrentEmailLabel.Text = $"Email hiện tại: {currentUserEmail}";
            await DisplayAlert("Thông báo", $"Email Changed: {currentUserEmail}", "OK");
        }

        private async void OnBookClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentUserEmail))
            {
                await DisplayAlert("Warning", "Enter Your Mail First Please", "OK");
                return;
            }

            if (sender is Button button && button.CommandParameter is YogaClass selectedClass)
            {
                var booking = new Booking
                {
                    Email = currentUserEmail,
                    ClassName = selectedClass.Type,
                    Day = selectedClass.Day,
                    Time = selectedClass.Time,
                    Price = selectedClass.Price
                };

                try
                {
                    await _firestoreService.SaveBookingAsync(booking);
                    await DisplayAlert("Booking", $"You Booked {selectedClass.Type} in {selectedClass.Day} at {selectedClass.Time}", "OK");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Lỗi", $"Cannot Book Something went wrong!: {ex.Message}", "OK");
                }
            }
        }

        private async void OnGoToMyBookingsClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentUserEmail))
            {
                await DisplayAlert("Warning", "Enter Your Email Please!.", "OK");
                return;
            }

            await Navigation.PushAsync(new Views.MyBookingsPage(currentUserEmail));
        }
    }
}
