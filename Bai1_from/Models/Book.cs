using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bai1_from.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int GenreId { get; set; }
        public string Image { get; set; }
        public float Price { get; set; }
        public int TotalPages { get; set; }
        public string Sumary { get; set; }

        //danh sách các cuốn sách (nhớ using System.Collections.Generic)
        public List<Book> GetBookList()
        {
            List<Book> books = new List<Book>()
            {
                new Book()
                {
                    Id = 1,
                    Title = "Don Gian",
                    AuthorId = 1,
                    GenreId = 1,
                    Image = "/images/products/b1.jpg",
                    Price = 500000,
                    Sumary = "",
                    TotalPages = 250

                },

                new Book()
                {
                    Id = 2,
                    Title = "Tri An Thay Co",
                    AuthorId = 2,
                    GenreId = 2,
                    Image = "/images/products/b1.jpg",
                    Price = 300000,
                    Sumary = "",
                    TotalPages = 200
                },

                new Book()
                {
                    Id = 3,
                    Title = "Yeu Tren Tung Ngon Tay",
                    AuthorId = 3,
                    GenreId = 3,
                    Image = "/images/products/b1.jpg",
                    Price = 400000,
                    Sumary = "",
                    TotalPages = 150
                },

                new Book()
                {
                    Id = 4,
                    Title = "De Men Phuu Luu Ky",
                    AuthorId = 4,
                    GenreId = 4,
                    Image = "/images/products/b1.jpg",
                    Price = 600000,
                    Sumary = "",
                    TotalPages = 300

                }

            };

            return books;
        }
        
        //chi tiết một cuốn sách theo id
        public Book GetBookById(int id)
        {
            Book book = GetBookList().FirstOrDefault(b => b.Id == id);
            return book;
        }

        //SelectListItem Authors (using Microsoft.AspNetCore.Mvc.Rendering)
        public List<SelectListItem> Authors { get; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "1", Text = "Nguyen Viet Anh" },
            new SelectListItem { Value = "2", Text = "Tran Van Trinh" },
            new SelectListItem { Value = "3", Text = "Hoang Van Nghia" },
            new SelectListItem { Value = "4", Text = "Tu Anh Dung" }
        };

        //SelectListItem Genres
        public List<SelectListItem> Genres { get; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "1", Text = "Truyen Ngan" },
            new SelectListItem { Value = "2", Text = "Van hoc duong dai" },
            new SelectListItem { Value = "3", Text = "Tinh Cam" },
            new SelectListItem { Value = "4", Text = "Kinh Di" }
        };


    }
}
