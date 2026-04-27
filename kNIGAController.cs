using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class kNIGAController : Controller
    {
        private static List<Book> books = new List<Book>();
        static int newId = 1;
        // GET: kNIGA
        public ActionResult Index()
        {
            return View(books);
        }
        public ActionResult ViewBags()
        {
            ViewBag.Book = books;
            return View();
        }
        public ActionResult Details(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null) return HttpNotFound();
            return View(book);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Book newBook)
        {
            newBook.Id = newId;
            newId++;
            books.Add(newBook);
            return RedirectToAction("Index");
        }
    }

}