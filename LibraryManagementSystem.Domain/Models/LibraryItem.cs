using LibraryManagementSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Domain.Models
{
    public abstract class LibraryItem : ISearchable
    {
        public int Id { get;}
        public string Title { get; private set; }
        public DateTime AddedDate { get;}

        public LibraryItem(int id, string title)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Id must be greater than zero.");

            ValidateTitle(title);
            Id = id;
            Title = title;
            AddedDate = DateTime.Now;
        }

        protected void ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.");
        }
        protected void UpdateTitle(string title) 
        {
            ValidateTitle(title);
            Title = title;
        }

        public abstract string GetInfo();
        public bool MatchesQuery(string query)
        {
            return this.Title.ToLower().Contains(query.ToLower());
        }

    }
}
