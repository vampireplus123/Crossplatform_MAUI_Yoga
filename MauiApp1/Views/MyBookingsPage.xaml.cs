using MauiApp1.Models;
using MauiApp1.Services;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;

namespace MauiApp1.Views
{
    public partial class MyBookingsPage : ContentPage
    {
        public ObservableCollection<Booking> UserBookings { get; set; } = new ObservableCollection<Booking>();
        private readonly FirebaseService _firestoreService;
        private string _userEmail;

        public MyBookingsPage(string userEmail)
        {
            InitializeComponent();
            BindingContext = this;
            _firestoreService = new FirebaseService();
            _userEmail = userEmail;

            LoadBookings();
        }

        private async void LoadBookings()
        {
            try
            {
                var bookings = await _firestoreService.GetUserBookingsAsync(_userEmail);
                UserBookings.Clear();
                foreach (var b in bookings)
                    UserBookings.Add(b);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load bookings: {ex.Message}", "OK");
            }
        }

        private async void OnCancelBookingClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Booking booking)
            {
                bool confirmed = await DisplayAlert("Confirm", $"Bạn có chắc muốn huỷ đặt lớp {booking.ClassName}?", "Yes", "No");
                if (!confirmed) return;

                try
                {
                    await _firestoreService.DeleteBookingAsync(booking.Id);
                    UserBookings.Remove(booking);  // Xoá luôn trên UI
                    await DisplayAlert("Info", "Đã huỷ booking thành công.", "OK");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"Không thể huỷ booking: {ex.Message}", "OK");
                }
            }
        }
    }
}