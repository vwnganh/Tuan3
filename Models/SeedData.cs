using Microsoft.EntityFrameworkCore;
using _31241025843_VuongThiAnh.Data;

namespace _31241025843_VuongThiAnh.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

        // 1. Nạp 4 thể loại (vượt mức tối thiểu 3 thể loại)
        var genreNames = new[]
        {
            "Hành động & Phiêu lưu",
            "Khoa học viễn tưởng",
            "Tình cảm & Tâm lý",
            "Hoạt hình & Gia đình"
        };

        foreach (var gName in genreNames)
        {
            if (!context.Genres.Any(g => g.Name == gName))
            {
                context.Genres.Add(new Genre { Name = gName });
            }
        }
        context.SaveChanges();

        var gAction = context.Genres.First(g => g.Name == "Hành động & Phiêu lưu").ID;
        var gSciFi = context.Genres.First(g => g.Name == "Khoa học viễn tưởng").ID;
        var gRomance = context.Genres.First(g => g.Name == "Tình cảm & Tâm lý").ID;
        var gAnimation = context.Genres.First(g => g.Name == "Hoạt hình & Gia đình").ID;

        // 2. Nạp 6 phim tự biên soạn khớp tên 6 file ảnh trong wwwroot/images
        var movies = new List<Movie>
        {
            new Movie
            {
                Title = "Bão Lửa Thành Phố Ngầm",
                Rated = 4,
                Price = 129000,
                Summary = "Đặc nhiệm trẻ truy tìm đường dây công nghệ ngầm giữa lòng đô thị trước giờ G.",
                ReleaseDate = new DateTime(2025, 3, 15),
                PicturePath = "/images/image-1.jpg",
                GenreID = gAction
            },
            new Movie
            {
                Title = "Chân Trời Ngân Hà 2099",
                Rated = 3,
                Price = 149000,
                Summary = "Phi hành đoàn trạm vũ trụ nhận tín hiệu lạ từ hành tinh băng giá ngoài rìa thiên hà.",
                ReleaseDate = new DateTime(2025, 7, 20),
                PicturePath = "/images/image-2.jpg",
                GenreID = gSciFi
            },
            new Movie
            {
                Title = "Mùa Hè Dưới Tán Bằng Lăng",
                Rated = 2,
                Price = 99000,
                Summary = "Hai người bạn cũ tình cờ gặp lại ở thị trấn ven biển và học cách mở lòng sau nhiều năm xa cách.",
                ReleaseDate = new DateTime(2024, 6, 10),
                PicturePath = "/images/image-3.jpeg",
                GenreID = gRomance
            },
            new Movie
            {
                Title = "Xứ Sở Mây Hồng & Cậu Bé Gió",
                Rated = 2,
                Price = 89000,
                Summary = "Hành trình kỳ diệu của cậu bé giữ gió cùng linh vật nhỏ giải cứu khu vườn trên mây.",
                ReleaseDate = new DateTime(2025, 1, 25),
                PicturePath = "/images/image-4.webp",
                GenreID = gAnimation
            },
            new Movie
            {
                Title = "Mã Kích Không Gian X",
                Rated = 4,
                Price = 139000,
                Summary = "Một lập trình viên vô tình kích hoạt thuật toán thời gian và phải chạy đua sửa lỗi trước khi sụp đổ.",
                ReleaseDate = new DateTime(2025, 9, 5),
                PicturePath = "/images/image-5.jpg",
                GenreID = gSciFi
            },
            new Movie
            {
                Title = "Chuyến Tàu Đêm Cuối Thu",
                Rated = 3,
                Price = 109000,
                Summary = "Những cuộc gặp gỡ ngắn ngủi trên chuyến tàu đêm mang lại bước ngoặt bình yên cho từng nhân vật.",
                ReleaseDate = new DateTime(2024, 11, 18),
                PicturePath = "/images/image-6.jpg",
                GenreID = gRomance
            }
        };

        foreach (var m in movies)
        {
            if (!context.Movies.Any(x => x.Title == m.Title))
            {
                context.Movies.Add(m);
            }
        }
        context.SaveChanges();
    }
}