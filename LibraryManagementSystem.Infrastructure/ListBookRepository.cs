using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace LibraryManagementSystem.Infrastructure
{
    public class ListBookRepository : IBookRepository
    {
        private readonly List<Book> _books = new();
        bool IBookRepository.Add(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));
            if (!_books.Exists(x=> x.Id == book.Id))
            {
                _books.Add(book);
                return true;
            }
            return false;
        }

        bool IBookRepository.Delete(int bookId)
        {
            var book = _books.Find(x => x.Id == bookId);
            if (book != null)
            {
                _books.Remove(book);
                return true;
            }
            return false;
        }

        Book? IBookRepository.FindById(int bookId)
        {
            return _books.Find(x => x.Id == bookId);
        }

        IReadOnlyList<Book> IBookRepository.GetAll()
        {
            return _books.ToList();
        }

        bool IBookRepository.Update(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            int index = _books.FindIndex(x => x.Id == book.Id);

            if (index == -1)
                return false;

            _books[index] = book;
            return true;
        }

        public bool Exists(string title,string author,int publicationYear)
        {
            return (_books.Exists(x => (x.Title == title && x.Author == author && x.PublicationYear == publicationYear)));
        }
    }
}
