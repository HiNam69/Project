using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace LibraryFullApp
{
    // ======== MODEL ========
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int Quantity { get; set; }
    }

    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }

    // ======== DB CONTEXT ========
    public class LibraryContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Loan> Loans => Set<Loan>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Chỉnh chuỗi kết nối SQL Server của bạn tại đây
            options.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=LibraryFullApp;Trusted_Connection=True;");
        }
    }

    // ======== CHƯƠNG TRÌNH CHÍNH ========
    public class Program
    {
        static User? currentUser;

        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            using var db = new LibraryContext();
            db.Database.EnsureCreated(); // tạo DB nếu chưa có

            while (true)
            {
                Console.Clear();
                if (currentUser == null) GuestMenu(db);
                else UserMenu(db);
            }
        }

        // ----- Menu -----
        static void GuestMenu(LibraryContext db)
        {
            WriteColor("=== QUẢN LÝ THƯ VIỆN ===", ConsoleColor.Cyan);
            WriteColor("1. Đăng ký", ConsoleColor.Green);
            WriteColor("2. Đăng nhập", ConsoleColor.Yellow);
            WriteColor("0. Thoát", ConsoleColor.Red);
            Console.Write("Chọn: ");
            switch (Console.ReadLine())
            {
                case "1": Register(db); break;
                case "2": Login(db); break;
                case "0": Environment.Exit(0); break;
            }
        }

        static void UserMenu(LibraryContext db)
        {
            WriteColor($"\nXin chào: {currentUser!.Username}", ConsoleColor.Magenta);
            WriteColor("1. Đăng xuất", ConsoleColor.DarkYellow);
            WriteColor("2. Thêm sách", ConsoleColor.Green);
            WriteColor("3. Sửa sách", ConsoleColor.Blue);
            WriteColor("4. Xóa sách", ConsoleColor.Red);
            WriteColor("5. Danh sách sách", ConsoleColor.Cyan);
            WriteColor("6. Mượn sách", ConsoleColor.DarkCyan);
            WriteColor("7. Trả sách", ConsoleColor.DarkGreen);
            WriteColor("0. Thoát", ConsoleColor.Red);
            Console.Write("Chọn: ");
            switch (Console.ReadLine())
            {
                case "1": currentUser = null; Notify("Đã đăng xuất", ConsoleColor.DarkYellow); Pause(); break;
                case "2": AddBook(db); break;
                case "3": EditBook(db); break;
                case "4": DeleteBook(db); break;
                case "5": ListBooks(db); break;
                case "6": BorrowBook(db); break;
                case "7": ReturnBook(db); break;
                case "0": Environment.Exit(0); break;
            }
        }

        // ----- Đăng ký / Đăng nhập -----
        static void Register(LibraryContext db)
        {
            Console.Write("Tên đăng nhập: ");
            var u = Console.ReadLine() ?? "";
            if (db.Users.Any(x => x.Username == u))
            { Notify("Tên đã tồn tại!", ConsoleColor.Red); Pause(); return; }

            Console.Write("Mật khẩu: ");
            var p = Console.ReadLine() ?? "";
            db.Users.Add(new User { Username = u, Password = p });
            db.SaveChanges();
            Notify("Đăng ký thành công!", ConsoleColor.Green);
            Pause();
        }

        static void Login(LibraryContext db)
        {
            Console.Write("User: ");
            var u = Console.ReadLine() ?? "";
            Console.Write("Pass: ");
            var p = Console.ReadLine() ?? "";
            var user = db.Users.FirstOrDefault(x => x.Username == u && x.Password == p);
            if (user == null) { Notify("Sai thông tin!", ConsoleColor.Red); Pause(); }
            else { currentUser = user; Notify("Đăng nhập thành công!", ConsoleColor.Green); Pause(); }
        }

        // ----- Sách -----
        static void AddBook(LibraryContext db)
        {
            Console.Write("Tiêu đề: ");
            var t = Console.ReadLine() ?? "";
            Console.Write("Tác giả: ");
            var a = Console.ReadLine() ?? "";
            Console.Write("Số lượng: ");
            if (!int.TryParse(Console.ReadLine(), out int q))
            { Notify("Số lượng không hợp lệ!", ConsoleColor.Red); Pause(); return; }

            db.Books.Add(new Book { Title = t, Author = a, Quantity = q });
            db.SaveChanges();
            Notify("Đã thêm sách", ConsoleColor.Green);
            Pause();
        }

        static void EditBook(LibraryContext db)
        {
            Console.Write("ID sách cần sửa: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            { Notify("ID không hợp lệ!", ConsoleColor.Red); Pause(); return; }
            var b = db.Books.Find(id);
            if (b == null) { Notify("Không tìm thấy sách!", ConsoleColor.Red); Pause(); return; }

            Console.Write($"Tiêu đề mới ({b.Title}): ");
            var t = Console.ReadLine();
            Console.Write($"Tác giả mới ({b.Author}): ");
            var a = Console.ReadLine();
            Console.Write($"Số lượng mới ({b.Quantity}): ");
            var qStr = Console.ReadLine();
            if (!int.TryParse(qStr, out int q)) q = b.Quantity;

            b.Title = string.IsNullOrWhiteSpace(t) ? b.Title : t;
            b.Author = string.IsNullOrWhiteSpace(a) ? b.Author : a;
            b.Quantity = q;
            db.SaveChanges();
            Notify("Đã cập nhật sách", ConsoleColor.Green);
            Pause();
        }

        static void DeleteBook(LibraryContext db)
        {
            Console.Write("ID sách cần xóa: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            { Notify("ID không hợp lệ!", ConsoleColor.Red); Pause(); return; }
            var b = db.Books.Find(id);
            if (b == null) { Notify("Không tìm thấy sách!", ConsoleColor.Red); Pause(); return; }
            db.Books.Remove(b);
            db.SaveChanges();
            Notify("Đã xóa sách", ConsoleColor.Green);
            Pause();
        }

        static void ListBooks(LibraryContext db)
        {
            Console.WriteLine("\nDanh sách sách:");
            foreach (var b in db.Books)
                Console.WriteLine($"{b.Id} - {b.Title} ({b.Author}) SL: {b.Quantity}");
            Pause();
        }

        // ----- Mượn / Trả -----
        static void BorrowBook(LibraryContext db)
        {
            Console.Write("ID sách mượn: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            { Notify("ID không hợp lệ!", ConsoleColor.Red); Pause(); return; }
            var book = db.Books.Find(id);
            if (book == null || book.Quantity <= 0)
            { Notify("Không có hoặc hết sách", ConsoleColor.Red); Pause(); return; }

            book.Quantity--;
            db.Loans.Add(new Loan { UserId = currentUser!.Id, BookId = id, BorrowDate = DateTime.Now });
            db.SaveChanges();
            Notify("Đã mượn sách!", ConsoleColor.Green);
            Pause();
        }

        static void ReturnBook(LibraryContext db)
        {
            Console.Write("Nhập ID phiếu mượn: ");
            if (!int.TryParse(Console.ReadLine(), out int loanId))
            { Notify("ID không hợp lệ!", ConsoleColor.Red); Pause(); return; }
            var loan = db.Loans.Include(l => l.Book)
                               .FirstOrDefault(l => l.Id == loanId && l.UserId == currentUser!.Id);
            if (loan == null || loan.ReturnDate != null)
            { Notify("Không tìm thấy hoặc đã trả", ConsoleColor.Red); Pause(); return; }

            loan.ReturnDate = DateTime.Now;
            loan.Book.Quantity++;
            int overdue = (loan.ReturnDate.Value - loan.BorrowDate).Days - 7;
            decimal fine = overdue > 0 ? overdue * 1000 : 0;
            db.SaveChanges();
            Notify($"Đã trả sách. Tiền phạt: {fine} đ", ConsoleColor.DarkYellow);
            Pause();
        }

        // ----- Helper -----
        static void WriteColor(string txt, ConsoleColor c)
        {
            var old = Console.ForegroundColor;
            Console.ForegroundColor = c;
            Console.WriteLine(txt);
            Console.ForegroundColor = old;
        }
        static void Notify(string txt, ConsoleColor c)
        {
            WriteColor("\n" + txt + "\n", c);
        }
        static void Pause()
        {
            Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
            Console.ReadKey();
        }
    }
}
