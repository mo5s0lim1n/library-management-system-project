using LibraryManagementSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Domain.Interfaces
{
    public interface IBookRepository
    {
        bool Add(Book book);
        bool Update(Book book);
        bool Delete(int bookId);
        Book? FindById(int bookId);
        IReadOnlyList<Book> GetAll();
        bool Exists(string title, string author, int publicationYear);

    }
}
