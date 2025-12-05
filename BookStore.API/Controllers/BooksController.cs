using System;
using BookStore.Application.Repositories;
using BookStore.Domain;
using Microsoft.AspNetCore.Mvc;


namespace BookStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _repository;
        public BooksController(IBookRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Book>> Get()
        {
            var books = _repository.GetAll();

            return Ok(books);
        }

        [HttpPost]
        public ActionResult Post(Book book)
        {
            _repository.Add(book);
            return Ok(book);
        }
    }
}
