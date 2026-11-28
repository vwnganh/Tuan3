using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace _31241025843_VuongThiAnh.Models;

public class BookingCheckoutViewModel
{
    [Required]
    [Display(Name = "Họ và tên")]
    public string Name { get; set; }

    [Required]
    [Phone]
    [Display(Name = "Số điện thoại")]
    public string Mobile { get; set; }

    [Required]
    [EmailAddress]
    [Display(Name = "Email nhận mã vé")]
    public string Email { get; set; }

    [Required]
    [Display(Name = "Địa chỉ liên hệ")]
    public string Address { get; set; }

    public List<BookingMovieSelectionViewModel> Tickets { get; set; } = new();

    public decimal Total { get; set; }

    public static IReadOnlyList<string> Showtimes { get; } =
        new[] { "10:00", "13:45", "14:30", "17:20", "19:15", "19:30", "21:45", "22:00" };

    public static IReadOnlyDictionary<string, decimal> TicketSurcharges { get; } =
        new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["Thường"] = 0m,
            ["VIP"] = 20000m,
            ["Couple"] = 40000m
        };

    public static IReadOnlyList<string> AvailableSeats { get; } =
        Enumerable.Range(0, 6)
            .SelectMany(row => Enumerable.Range(1, 8)
                .Select(number => $"{(char)('A' + row)}{number.ToString(CultureInfo.InvariantCulture)}"))
            .ToArray();
}

public class BookingMovieSelectionViewModel
{
    public int MovieId { get; set; }

    [Range(1, 48)]
    [Display(Name = "Số lượng vé")]
    public int Quantity { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Ngày chiếu")]
    public DateTime ShowtimeDate { get; set; }

    [Display(Name = "Suất chiếu")]
    public string Showtime { get; set; }

    [Display(Name = "Rạp chiếu")]
    public string CinemaName { get; set; }

    [Display(Name = "Loại vé")]
    public string TicketType { get; set; }

    public List<string> SelectedSeats { get; set; } = new();

    public string MovieTitle { get; set; }

    public decimal BasePrice { get; set; }
}
