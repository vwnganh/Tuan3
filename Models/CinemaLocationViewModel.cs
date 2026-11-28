namespace _31241025843_VuongThiAnh.Models;

public sealed class CinemaLocationViewModel
{
    public string Name { get; init; }
    public string District { get; init; }
    public string Address { get; init; }
    public string ReferenceDistance { get; init; }
    public string Format { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }

    public static IReadOnlyList<CinemaLocationViewModel> Locations { get; } =
        new[]
        {
            new CinemaLocationViewModel
            {
                Name = "Vương Anh Cinema - Quận 1",
                District = "Quận 1",
                Address = "Phố đi bộ Nguyễn Huệ, P. Bến Nghé, Quận 1, TP. Hồ Chí Minh",
                ReferenceDistance = "1,2 km",
                Format = "2D Phụ đề",
                Latitude = 10.7731,
                Longitude = 106.7030
            },
            new CinemaLocationViewModel
            {
                Name = "Vương Anh Cinema - Sư Vạn Hạnh Q10",
                District = "Quận 10",
                Address = "Vạn Hạnh Mall, 11 Sư Vạn Hạnh, P. 12, Quận 10, TP. Hồ Chí Minh",
                ReferenceDistance = "2,5 km",
                Format = "IMAX",
                Latitude = 10.7720,
                Longitude = 106.6678
            },
            new CinemaLocationViewModel
            {
                Name = "Vương Anh Cinema - Bình Thạnh",
                District = "Bình Thạnh",
                Address = "Landmark 81, 720A Điện Biên Phủ, P. 22, Bình Thạnh, TP. Hồ Chí Minh",
                ReferenceDistance = "4,1 km",
                Format = "3D",
                Latitude = 10.7950,
                Longitude = 106.7218
            },
            new CinemaLocationViewModel
            {
                Name = "Vương Anh Cinema - Thủ Đức",
                District = "TP. Thủ Đức",
                Address = "Vincom Thủ Đức, 216 Võ Văn Ngân, P. Bình Thọ, TP. Thủ Đức",
                ReferenceDistance = "8,7 km",
                Format = "2D Phụ đề",
                Latitude = 10.8506,
                Longitude = 106.7717
            }
        };

    public static IReadOnlyList<string> Showtimes { get; } =
        new[] { "10:00", "13:45", "17:20", "19:30", "22:00" };
}
