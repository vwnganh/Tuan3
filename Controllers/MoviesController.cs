using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241025843_VuongThiAnh.Data;
using _31241025843_VuongThiAnh.Extension;
using _31241025843_VuongThiAnh.Models;

namespace _31241025843_VuongThiAnh.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly EmailServiceNew _emailService;

        public MoviesController(
            ApplicationDbContext context,
            IWebHostEnvironment env,
            UserManager<IdentityUser> userManager,
            EmailServiceNew emailService)
        {
            _context = context;
            _env = env;
            _userManager = userManager;
            _emailService = emailService;
        }

        // Lưu file ảnh vào wwwroot/images, trả về đường dẫn để lưu trong CSDL
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext)) return null;
            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);
            var fileName = Guid.NewGuid().ToString("N") + ext;
            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);
            return "/images/" + fileName;
        }

        public ActionResult AddToCart(int id)
        {
            // Kiểm tra Id movie tồn tại hay không
            var movie = _context.Movies.Where(x => x.ID == id).FirstOrDefault();
            if (movie == null)
            {
                return RedirectToAction("Index");
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            // Kiểm tra sản phẩm đã có trong giỏ chưa
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == id).FirstOrDefault();
            if (chiTietHoaDon == null)
            {
                chiTietHoaDon = new ChiTietHoaDon();
                chiTietHoaDon.MaMovie = id;
                chiTietHoaDon.MovieObj = movie;
                chiTietHoaDon.SoLuong = 1;
                hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
            }
            else
            {
                chiTietHoaDon.SoLuong++;
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
            return RedirectToAction(nameof(Checkout));
        }

        [HttpGet]
        public IActionResult BookScreening(int id, string cinemaName, string showtime)
        {
            var cinema = CinemaLocationViewModel.Locations.FirstOrDefault(location =>
                string.Equals(location.Name, cinemaName, StringComparison.Ordinal));
            if (cinema == null || !CinemaLocationViewModel.Showtimes.Contains(showtime))
            {
                return BadRequest();
            }

            var movie = _context.Movies.FirstOrDefault(item => item.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            var order = HttpContext.Session.Get<HoaDon>("HoaDon");
            var line = order.ChiTietHoaDons.FirstOrDefault(item => item.MaMovie == id);
            if (line == null)
            {
                line = new ChiTietHoaDon
                {
                    MaMovie = id,
                    MovieObj = movie,
                    SoLuong = 1
                };
                order.ChiTietHoaDons.Add(line);
            }
            else
            {
                line.SoLuong++;
            }

            order.TongTien = order.ChiTietHoaDons.Sum(item => item.SoLuong * item.MovieObj.Price);
            HttpContext.Session.Set("HoaDon", order);
            return RedirectToAction(
                nameof(Checkout),
                new { cinemaName = cinema.Name, showtime, movieId = id });
        }

        public ActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == maMovies).FirstOrDefault();
            if (chiTietHoaDon != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
            return View("AddToCart", hoaDon);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCart(int maMovies, int soLuong)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            var chiTiet = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == maMovies);
            if (chiTiet == null)
            {
                return RedirectToAction(nameof(Index));
            }

            if (soLuong < 1)
            {
                ViewBag.CartError = "Số lượng vé phải ít nhất là 1.";
                return View("AddToCart", hoaDon);
            }

            chiTiet.SoLuong = soLuong;
            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set("HoaDon", hoaDon);
            return View("AddToCart", hoaDon);
        }

        public async Task<ActionResult> Checkout(string cinemaName, string showtime, int? movieId)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (hoaDon.ChiTietHoaDons.Count == 0)
            {
                TempData["CheckoutMessage"] = "Giỏ hàng đang trống. Vui lòng chọn phim trước khi đặt vé.";
                return RedirectToAction(nameof(Index));
            }

            var booking = CreateCheckoutViewModel(hoaDon);
            var selectedTicket = booking.Tickets.FirstOrDefault(ticket => ticket.MovieId == movieId);
            if (selectedTicket != null
                && CinemaLocationViewModel.Locations.Any(cinema =>
                    string.Equals(cinema.Name, cinemaName, StringComparison.Ordinal))
                && CinemaLocationViewModel.Showtimes.Contains(showtime))
            {
                selectedTicket.CinemaName = cinemaName;
                selectedTicket.Showtime = showtime;
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                booking.Email = user?.Email;
            }

            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Checkout(BookingCheckoutViewModel booking)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (hoaDon.ChiTietHoaDons.Count == 0)
            {
                TempData["CheckoutMessage"] = "Giỏ hàng đang trống. Vui lòng chọn phim trước khi đặt vé.";
                return RedirectToAction(nameof(Index));
            }

            booking.Tickets ??= new List<BookingMovieSelectionViewModel>();
            var cartMovieIds = hoaDon.ChiTietHoaDons.Select(x => x.MaMovie).ToHashSet();
            var submittedMovieIds = booking.Tickets.Select(x => x.MovieId).ToArray();
            if (submittedMovieIds.Length != cartMovieIds.Count
                || submittedMovieIds.Distinct().Count() != submittedMovieIds.Length
                || submittedMovieIds.Any(id => !cartMovieIds.Contains(id)))
            {
                ModelState.AddModelError(string.Empty, "Danh sách phim đã thay đổi. Vui lòng kiểm tra lại giỏ hàng.");
            }

            var movies = await _context.Movies
                .Where(movie => cartMovieIds.Contains(movie.ID))
                .ToDictionaryAsync(movie => movie.ID);

            decimal total = 0m;
            for (var index = 0; index < booking.Tickets.Count; index++)
            {
                var ticket = booking.Tickets[index];
                if (!cartMovieIds.Contains(ticket.MovieId))
                {
                    continue;
                }

                var cartItem = hoaDon.ChiTietHoaDons.First(item => item.MaMovie == ticket.MovieId);
                if (!movies.TryGetValue(ticket.MovieId, out var movie))
                {
                    ModelState.AddModelError(string.Empty, "Một phim trong giỏ không còn khả dụng. Vui lòng kiểm tra lại giỏ hàng.");
                    continue;
                }

                cartItem.MovieObj = movie;
                ticket.MovieTitle = movie.Title;
                ticket.BasePrice = movie.Price;

                if (ticket.Quantity >= 1 && ticket.Quantity <= BookingCheckoutViewModel.AvailableSeats.Count)
                {
                    cartItem.SoLuong = ticket.Quantity;
                }

                var hasTicketType = BookingCheckoutViewModel.TicketSurcharges.TryGetValue(ticket.TicketType ?? string.Empty, out var surcharge);
                if (!hasTicketType)
                {
                    ModelState.AddModelError($"Tickets[{index}].TicketType", "Vui lòng chọn loại vé hợp lệ.");
                }

                if (!CinemaLocationViewModel.Locations.Any(cinema =>
                    string.Equals(cinema.Name, ticket.CinemaName, StringComparison.Ordinal)))
                {
                    ModelState.AddModelError($"Tickets[{index}].CinemaName", "Vui lòng chọn một rạp chiếu hợp lệ.");
                }

                if (!BookingCheckoutViewModel.Showtimes.Contains(ticket.Showtime))
                {
                    ModelState.AddModelError($"Tickets[{index}].Showtime", "Vui lòng chọn một suất chiếu.");
                }
                else if (ticket.ShowtimeDate.Date == DateTime.Today
                    && TimeSpan.TryParseExact(ticket.Showtime, @"hh\:mm", CultureInfo.InvariantCulture, out var showtime)
                    && showtime <= DateTime.Now.TimeOfDay)
                {
                    ModelState.AddModelError($"Tickets[{index}].Showtime", "Suất chiếu đã qua. Vui lòng chọn suất khác hoặc ngày khác.");
                }

                if (ticket.ShowtimeDate.Date < DateTime.Today)
                {
                    ModelState.AddModelError($"Tickets[{index}].ShowtimeDate", "Ngày chiếu không thể ở trong quá khứ.");
                }

                ticket.SelectedSeats ??= new List<string>();
                var seatsAreValid = ticket.SelectedSeats.All(seat =>
                    BookingCheckoutViewModel.AvailableSeats.Contains(seat, StringComparer.Ordinal));
                var seatsAreUnique = ticket.SelectedSeats.Distinct(StringComparer.Ordinal).Count() == ticket.SelectedSeats.Count;
                if (!seatsAreValid || !seatsAreUnique)
                {
                    ModelState.AddModelError($"Tickets[{index}].SelectedSeats", "Danh sách ghế có lựa chọn không hợp lệ hoặc bị trùng.");
                }

                if (ticket.Quantity >= 1
                    && ticket.Quantity <= BookingCheckoutViewModel.AvailableSeats.Count
                    && ticket.SelectedSeats.Count != ticket.Quantity)
                {
                    ModelState.AddModelError($"Tickets[{index}].SelectedSeats", $"Vui lòng chọn đúng {ticket.Quantity} ghế.");
                }

                if (hasTicketType && ticket.Quantity > 0)
                {
                    total += (movie.Price + surcharge) * ticket.Quantity;
                }
            }

            booking.Total = total;
            if (ModelState.IsValid)
            {
                hoaDon.TongTien = booking.Total;
                HttpContext.Session.Set("HoaDon", hoaDon);

                var order = new HoaDon { NgayLap = DateTime.Now, TongTien = hoaDon.TongTien };
                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    order.ChiTietHoaDons.Add(new ChiTietHoaDon { MaMovie = ct.MaMovie, SoLuong = ct.SoLuong });
                }

                _context.HoaDons.Add(order);
                var detail = new ShippingDetail
                {
                    Name = booking.Name,
                    Mobile = booking.Mobile,
                    Email = booking.Email,
                    Address = booking.Address
                };
                _context.ShippingDetails.Add(detail);
                await _context.SaveChangesAsync();

                var bookingCode = $"VAC-{order.NgayLap:yyyy}-{order.MaHoaDon:D6}";
                var emailBody = BuildBookingConfirmationEmail(bookingCode, order, booking);
                var emailResult = await _emailService.SendOrderConfirmationAsync(
                    booking.Email,
                    $"Xác nhận đặt vé {bookingCode} - Vương Anh Cinema",
                    emailBody);

                HttpContext.Session.Remove("HoaDon");
                ViewBag.BookingCode = bookingCode;
                ViewBag.EmailSent = emailResult.Succeeded;
                ViewBag.EmailStatusMessage = emailResult.Message;
                ViewBag.RecipientEmail = booking.Email;
                return View("CheckoutCompleted");
            }

            return View(booking);
        }

        private static BookingCheckoutViewModel CreateCheckoutViewModel(HoaDon hoaDon)
        {
            var booking = new BookingCheckoutViewModel();
            foreach (var item in hoaDon.ChiTietHoaDons)
            {
                booking.Tickets.Add(new BookingMovieSelectionViewModel
                {
                    MovieId = item.MaMovie,
                    MovieTitle = item.MovieObj.Title,
                    BasePrice = item.MovieObj.Price,
                    Quantity = item.SoLuong,
                    ShowtimeDate = DateTime.Today.AddDays(1),
                    TicketType = "Thường"
                });
            }

            booking.Total = booking.Tickets.Sum(ticket => ticket.BasePrice * ticket.Quantity);
            return booking;
        }

        private static string BuildBookingConfirmationEmail(
            string bookingCode,
            HoaDon order,
            BookingCheckoutViewModel booking)
        {
            Func<string, string> encode = System.Net.WebUtility.HtmlEncode;
            var body = new StringBuilder()
                .AppendLine("<div style=\"font-family:Arial,sans-serif;color:#20242c;max-width:680px;margin:auto\">")
                .AppendLine("<h1 style=\"color:#9b702a\">Vương Anh Cinema</h1>")
                .AppendLine("<p>Cảm ơn bạn đã đặt vé. Thông tin xác nhận của bạn:</p>")
                .AppendLine("<table style=\"border-collapse:collapse;width:100%\">")
                .AppendLine($"<tr><td><strong>Mã đặt vé</strong></td><td>{encode(bookingCode)}</td></tr>")
                .AppendLine($"<tr><td><strong>Thời gian đặt</strong></td><td>{order.NgayLap:dd/MM/yyyy HH:mm}</td></tr>")
                .AppendLine("</table>")
                .AppendLine("<h2>Vé đã chọn</h2>")
                .AppendLine("<table style=\"border-collapse:collapse;width:100%\" border=\"1\" cellpadding=\"8\">")
                .AppendLine("<thead><tr><th align=\"left\">Phim</th><th>Rạp chiếu</th><th>Ngày chiếu</th><th>Suất chiếu</th><th>Ghế</th><th>Loại vé</th><th>Số lượng</th><th>Thành tiền</th></tr></thead><tbody>");

            foreach (var ticket in booking.Tickets)
            {
                var surcharge = BookingCheckoutViewModel.TicketSurcharges[ticket.TicketType];
                var subtotal = (ticket.BasePrice + surcharge) * ticket.Quantity;
                var seats = string.Join(", ", ticket.SelectedSeats.OrderBy(seat => seat, StringComparer.Ordinal));
                body.AppendLine(
                    $"<tr><td>{encode(ticket.MovieTitle)}</td><td>{encode(ticket.CinemaName)}</td><td>{ticket.ShowtimeDate:dd/MM/yyyy}</td><td>{encode(ticket.Showtime)}</td><td>{encode(seats)}</td><td>{encode(ticket.TicketType)} (+{surcharge:N0} ₫/vé)</td><td align=\"center\">{ticket.Quantity}</td><td align=\"right\">{subtotal:N0} ₫</td></tr>");
            }

            body.AppendLine("</tbody></table>")
                .AppendLine($"<p style=\"font-size:18px\"><strong>Tổng thanh toán: {booking.Total:N0} ₫</strong></p>")
                .AppendLine("<h2>Thông tin người nhận</h2>")
                .AppendLine($"<p>{encode(booking.Name)}<br/>{encode(booking.Mobile)}<br/>{encode(booking.Email)}<br/>{encode(booking.Address)}</p>")
                .AppendLine("<p><strong>Lưu ý:</strong> Vui lòng kiểm tra kỹ thông tin đặt vé. Yêu cầu đổi hoặc hủy vé được xử lý theo quy định của rạp.</p>")
                .AppendLine("<p>Vương Anh Cinema</p></div>");

            return body.ToString();
        }

        public async Task<IActionResult> Manage()
        {
            var movies = await _context.Movies
                .Include(movie => movie.GenreObj)
                .OrderBy(movie => movie.Title)
                .ToListAsync();
            return View(movies);
        }

        // GET: Movies
        public async Task<IActionResult> Index(string searchString, int? genreId)
        {
            var movies = _context.Movies
                .Include(movie => movie.GenreObj)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var normalizedSearch = searchString.Trim();
                movies = movies.Where(movie => movie.Title.Contains(normalizedSearch));
            }

            if (genreId.HasValue)
            {
                movies = movies.Where(movie => movie.GenreID == genreId.Value);
            }

            var genres = await _context.Genres
                .OrderBy(genre => genre.Name)
                .ToListAsync();
            ViewData["CurrentSearch"] = searchString;
            ViewData["SelectedGenreId"] = genreId;
            ViewData["Genres"] = new SelectList(genres, "ID", "Name", genreId);

            return View(await movies.OrderBy(movie => movie.Title).ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                // Không upload thì dùng ảnh mặc định
                movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/no-image.jpg";
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Manage));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var newPath = await SaveImageAsync(movie.PictureUpload);
                    if (newPath != null)
                        movie.PicturePath = newPath;
                    else if (string.IsNullOrEmpty(movie.PicturePath))
                        movie.PicturePath = "/images/no-image.jpg";

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Manage));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Manage));
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}