using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Application
{
    public class BookService
    {
        private readonly IBookRepository _repository;
        private int _id = 0;
        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public void Add(string title, string author, int publicationYear, string genre)
        {
            if (_repository.Exists(title, author, publicationYear))
                throw new InvalidOperationException("Book already exists.");

            Book book = new Book(++_id,title,author,publicationYear,genre);

            _repository.Add(book);

        }
        public bool Delete (int bookId)
        {
            if(bookId <= 0)
                throw new ArgumentOutOfRangeException(nameof(bookId));
            
            var book = _repository.FindById(bookId);
            if (book?.IsAvailable == false)
                throw new InvalidOperationException("Can not delete unavailable book");

            return _repository.Delete(bookId);
        }

        public bool Update(int bookId,string title, string author, int publicationYear, string genre)
        {
            if (bookId <= 0)
                throw new ArgumentOutOfRangeException(nameof(bookId));
            var book = _repository.FindById(bookId);
            if (book == null)
                throw new InvalidOperationException("Book not found");
            book.Update(title, author, publicationYear, genre);

            return _repository.Update(book);
        }
        public Book? Search(int bookId) 
        {
            if(bookId <= 0)
                throw new ArgumentOutOfRangeException(nameof(bookId));
            return _repository.FindById(bookId);
        }
        public IReadOnlyList<Book> GetAll()
        {
            return _repository.GetAll();
        }
    }
}
