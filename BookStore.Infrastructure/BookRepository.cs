using System;
using BookStore.Application.Repositories;
using BookStore.Domain;

namespace BookStore.Infrastructure
{
    public class BookRepository : IBookRepository
    {
        private readonly BookStoreDbContext _context;
        public BookRepository(BookStoreDbContext context)
        {
            _context = context;
        }
        public void Add(Book book)
        {
            _context.Add(book);
            _context.SaveChanges();
        }

        public IEnumerable<Book> GetAll()
        {
            return _context.Books.ToList();
        }
    }
}
