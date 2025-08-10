using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public string? Description { get; set; }

        public Book() { }
        public Book(int id, string title, string author, string isbn, DateTime publicationDate, int totalCopies, int availableCopies, string? description = null)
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
    }
}
