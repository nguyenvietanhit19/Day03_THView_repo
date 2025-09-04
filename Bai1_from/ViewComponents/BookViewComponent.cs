using Microsoft.AspNetCore.Mvc;
using Bai1_from.Models;

namespace Bai1_from.ViewComponents
{
    public class BookViewComponent : ViewComponent
    {
        protected Book book = new Book();
        public IViewComponentResult Invoke()
        {
            var books = book.GetBookList();
            return View(books);
        }
    }
}
