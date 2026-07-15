using LibraryManagementSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Domain.Models
{
    public class Book : LibraryItem,ISearchable
    {
        public string Author { get; private set; }
        public int PublicationYear { get; private set; }
        public string Genre { get; private set; }
        public bool IsAvailable { get; private set; }

        public Book(int id, string title, string author, int publicationYear , string genre) : base(id,  title )
        {
            ValidateAuthor(author);
            ValidatePublicationYear(publicationYear);
            ValidateGenre(genre);

            Author = author;
            PublicationYear = publicationYear;
            Genre = genre;
            IsAvailable = true;
        }

        public void Update(string title, string author, int publicationYear, string genre)
        {
            UpdateTitle(title);
            ValidateAuthor(author);
            ValidatePublicationYear(publicationYear);
            ValidateGenre(genre);

            Author = author;
            PublicationYear = publicationYear;
            Genre = genre;
        }
        public void Borrow()
        {
            if (!IsAvailable)
                throw new InvalidOperationException("Book is already borrowed.");

            IsAvailable = false;
        }
        public void Return()
        {
            if (IsAvailable)
                throw new InvalidOperationException("Book is not borrowed.");

            IsAvailable = true;
        }
        private void ValidateAuthor(string author)
        {
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("Author is required.");
        }
        private void ValidatePublicationYear(int publicationYear)
        {
            if (publicationYear > DateTime.Now.Year)
                throw new ArgumentException("Invalid publication year.");
        }
        private void ValidateGenre(string genre)
        {
            if (string.IsNullOrWhiteSpace(genre))
                throw new ArgumentException("Genre is required.");
        }

        public override string GetInfo()
        {
            return $"\nBook Info:\n\tid = {base.Id}\n\tTitle : {base.Title}\n\tAuthor : {Author}\n\tYear :{PublicationYear}\n\tGenre : {Genre}";
        }
        
    }
}
