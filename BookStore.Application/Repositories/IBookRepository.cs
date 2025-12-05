using System;
using BookStore.Domain;

namespace BookStore.Application.Repositories
{
    public interface IBookRepository
    {
        void Add(Book book);
        IEnumerable<Book> GetAll();
    }
}
