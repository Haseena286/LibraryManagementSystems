using LibraryManagementSystems.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace LibraryManagementSystems.Controllers
{
    public class LibraryController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);

        // 🔐 LOGIN (GET)
        public ActionResult Login()
        {
            return View();
        }

        // 🔐 LOGIN (POST)
        [HttpPost]
        public ActionResult Login(User user)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Users WHERE Email=@Email AND Password=@Password", con);

            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.HasRows)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Message = "Invalid Login";
            con.Close();
            return View();
        }

        // 📝 REGISTER (GET)
        public ActionResult Register()
        {
            return View();
        }

        // 📝 REGISTER (POST)
        [HttpPost]
        public ActionResult Register(User user)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Users(Name,Email,Password) VALUES(@Name,@Email,@Password)", con);

            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);

            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("Login");
        }

        // 📘 SHOW BOOKS
        public ActionResult Index()
        {
            List<Book> books = new List<Book>();

            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Books", con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                books.Add(new Book
                {
                    BookId = Convert.ToInt32(dr["BookId"]),
                    Title = dr["Title"].ToString(),
                    Author = dr["Author"].ToString(),
                    Category = dr["Category"].ToString(),
                    Quantity = Convert.ToInt32(dr["Quantity"])
                });
            }

            con.Close();

            return View(books);
        }

        // ➕ ADD BOOK (GET)
        public ActionResult Create()
        {
            return View();
        }

        // ➕ ADD BOOK (POST)
        [HttpPost]
        public ActionResult Create(Book b)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Books (Title, Author, Category, Quantity) VALUES (@Title,@Author,@Category,@Quantity)", con);

            cmd.Parameters.AddWithValue("@Title", b.Title);
            cmd.Parameters.AddWithValue("@Author", b.Author);
            cmd.Parameters.AddWithValue("@Category", b.Category);
            cmd.Parameters.AddWithValue("@Quantity", b.Quantity);

            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("Index");
        }

        // 🔄 ISSUE BOOK
        public ActionResult Issue(int bookId)
        {
            SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO IssueBooks(UserId, BookId, IssueDate) VALUES (1, @BookId, GETDATE())", con);

            cmd.Parameters.AddWithValue("@BookId", bookId);
            cmd.ExecuteNonQuery();

            SqlCommand update = new SqlCommand(
                "UPDATE Books SET Quantity = Quantity - 1 WHERE BookId = @BookId", con);

            update.Parameters.AddWithValue("@BookId", bookId);
            update.ExecuteNonQuery();

            con.Close();

            // ✅ ADD THIS
            TempData["msg"] = "📘 Book Issued Successfully!";

            return RedirectToAction("Index");
        }


        // 🔁 RETURN BOOK
        public ActionResult Return(int bookId)
        {
            SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE IssueBooks SET ReturnDate = GETDATE() WHERE BookId = @BookId AND ReturnDate IS NULL", con);

            cmd.Parameters.AddWithValue("@BookId", bookId);
            cmd.ExecuteNonQuery();

            SqlCommand update = new SqlCommand(
                "UPDATE Books SET Quantity = Quantity + 1 WHERE BookId = @BookId", con);

            update.Parameters.AddWithValue("@BookId", bookId);
            update.ExecuteNonQuery();

            con.Close();

            // ✅ ADD THIS
            TempData["msg"] = "🔁 Book Returned Successfully!";

            return RedirectToAction("Index");
        }
    }
}