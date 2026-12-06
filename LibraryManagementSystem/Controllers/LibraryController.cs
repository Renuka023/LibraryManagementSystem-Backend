using AutoMapper;
using LibraryManagementSystem.Application.DTOs;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        private readonly IMapper mapper;
        private readonly IConfiguration configuration;

        public LibraryController(AppDbContext dbContext, IMapper mapper, IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.mapper = mapper;
            this.configuration = configuration;
        }
        [HttpGet("books")]
        public IActionResult GetBooks()
        {
            try
            {
                var books = dbContext.Books.ToList();
                var result = mapper.Map<List<BookDto>>(books);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("books/{id}")]
        public IActionResult GetBookById(int id)
        {
            var result = new BookDto();
            try
            {
                var book = dbContext.Books.FirstOrDefault(x => x.Id == id);
                if (book == null)
                {
                    return NotFound("No book found");
                }
                result = mapper.Map<BookDto>(book);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok(result);
        }
        [HttpPost("books")]
        public IActionResult CreateBook([FromBody] BookDto dto)
        {
            var book = new Book();
            try
            {
                 book = mapper.Map<Book>(dto);
                dbContext.Books.Add(book);
                dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            //return Ok(dto);
            return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
        }
        [HttpPut("books/{id}")]
        public IActionResult UpdateBook(int id, [FromBody] BookDto dto)
        {
            var book = dbContext.Books.FirstOrDefault(x => x.Id == id);
            if (book == null)
            {
                return NotFound("No book found");
            }
            mapper.Map(dto, book);
            dbContext.SaveChanges();
            return Ok(book);
        }
       
        [HttpDelete("Books/{id}")]
          public IActionResult DeleteBook(int id)
        {
            try
            {
                var book = dbContext.Books.FirstOrDefault(b => b.Id == id);

                if (book == null)
                {
                    return NotFound("Record details not found");
                }

                dbContext.Books.Remove(book);
                dbContext.SaveChanges();

                return Ok("Record deleted successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
