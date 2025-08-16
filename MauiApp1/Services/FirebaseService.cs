using MauiApp1.Models;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MauiApp1.Services
{
    public class FirebaseService
    {
        private readonly HttpClient _httpClient;
        private readonly string _projectId = "universalyogaapp-2bf57";
        private readonly string _baseUrl;

        public FirebaseService()
        {
            _httpClient = new HttpClient();
            _baseUrl = $"https://firestore.googleapis.com/v1/projects/{_projectId}/databases/(default)/documents";
        }

        public async Task<List<YogaClass>> GetYogaClassesAsync()
        {
            var url = $"{_baseUrl}/yoga_classes";
            var response = await _httpClient.GetFromJsonAsync<FirestoreResponse>(url);

            if (response?.Documents == null)
                return new List<YogaClass>();

            return response.Documents.Select(doc => new YogaClass
            {
                Id = doc.Name.Split('/').Last(),
                Capacity = GetIntValue(doc.Fields, "capacity"),
                Day = GetStringValue(doc.Fields, "day"),
                Description = GetStringValue(doc.Fields, "description"),
                Duration = GetIntValue(doc.Fields, "duration"),
                Price = GetDoubleValue(doc.Fields, "price"),
                Time = GetStringValue(doc.Fields, "time"),
                Type = GetStringValue(doc.Fields, "type")
            }).ToList();
        }
        public async Task<List<Booking>> GetUserBookingsAsync(string userEmail)
        {
            var url = $"{_baseUrl}/bookings";  // lưu ý chữ thường
            var response = await _httpClient.GetFromJsonAsync<FirestoreResponse>(url);

            if (response?.Documents == null)
                return new List<Booking>();

            return response.Documents
                .Where(doc => doc.Fields.ContainsKey("Email") && doc.Fields["Email"].StringValue == userEmail)
                .Select(doc => new Booking
                {
                    Id = doc.Name.Split('/').Last(),
                    Email = doc.Fields["Email"].StringValue,
                    ClassName = doc.Fields["ClassName"].StringValue,
                    Day = doc.Fields["Day"].StringValue,
                    Time = doc.Fields["Time"].StringValue,
                    Price = doc.Fields.ContainsKey("Price") ? doc.Fields["Price"].DoubleValue ?? 0 : 0
                })
                .ToList();
        }

        public async Task SaveBookingAsync(Booking booking)
        {
            var url = $"{_baseUrl}/bookings?documentId={Guid.NewGuid()}";

            var body = new
            {
                fields = new Dictionary<string, object>
                {
                    ["Email"] = new { stringValue = booking.Email },
                    ["ClassName"] = new { stringValue = booking.ClassName },
                    ["Day"] = new { stringValue = booking.Day },
                    ["Time"] = new { stringValue = booking.Time },
                    ["Price"] = new { doubleValue = booking.Price }
                }
            };

            var response = await _httpClient.PostAsJsonAsync(url, body);
            response.EnsureSuccessStatusCode();
        }
        public async Task DeleteBookingAsync(string bookingId)
        {
            if (string.IsNullOrEmpty(bookingId))
                throw new ArgumentException("Booking ID cannot be null or empty");

            var url = $"{_baseUrl}/bookings/{bookingId}";

            var response = await _httpClient.DeleteAsync(url);

            response.EnsureSuccessStatusCode();
        }


        private int GetIntValue(Dictionary<string, FirestoreValue> fields, string key)
        {
            if (fields != null && fields.ContainsKey(key))
            {
                var val = fields[key];
                if (!string.IsNullOrEmpty(val.IntegerValue) && int.TryParse(val.IntegerValue, out int i))
                    return i;
                if (val.DoubleValue.HasValue)
                    return (int)val.DoubleValue.Value;
                if (!string.IsNullOrEmpty(val.StringValue) && int.TryParse(val.StringValue, out i))
                    return i;
            }
            return 0;
        }

        private double GetDoubleValue(Dictionary<string, FirestoreValue> fields, string key)
        {
            if (fields != null && fields.ContainsKey(key))
            {
                var val = fields[key];
                if (val.DoubleValue.HasValue)
                    return val.DoubleValue.Value;
                if (!string.IsNullOrEmpty(val.StringValue) && double.TryParse(val.StringValue, out double d))
                    return d;
                if (!string.IsNullOrEmpty(val.IntegerValue) && double.TryParse(val.IntegerValue, out d))
                    return d;
            }
            return 0;
        }

        private string GetStringValue(Dictionary<string, FirestoreValue> fields, string key)
        {
            if (fields != null && fields.ContainsKey(key))
                return fields[key].StringValue ?? "";
            return "";
        }
    }
}
