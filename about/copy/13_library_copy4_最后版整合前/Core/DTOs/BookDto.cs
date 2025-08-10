using _13_library.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public string? Description { get; set; }

        public BookDto() { }
        public BookDto(int id, string title, string author, string isbn, DateTime publicationDate, int totalCopies, int availableCopies, string? description = null)
        {
            Id = id;
            Title = title;
            Author = author;
            ISBN = isbn;
            PublicationDate = publicationDate;
            TotalCopies = totalCopies;
            AvailableCopies = availableCopies;
            Description = description;
        }

        //public string PublicationDateString => PublicationDate.ToString("yyyy-MM-dd");
        //public string AvailabilityStatus => IsAvailable ? "可借阅" : "不可借阅";

        // Entity转DTO
        public static BookDto FromEntity(Book book)
        {
            if (book == null) return null;
            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublicationDate = book.PublicationDate,
                TotalCopies = book.TotalCopies,
                AvailableCopies = book.AvailableCopies,
                Description = book.Description
            };
        }

        // DTO转Entity
        public Book ToEntity()
        {
            return new Book
            {
                Id = this.Id,
                Title = this.Title,
                Author = this.Author,
                ISBN = this.ISBN,
                PublicationDate = this.PublicationDate,
                TotalCopies = this.TotalCopies,
                AvailableCopies = this.AvailableCopies,
                Description = this.Description
            };
        }
    }

}
