using Microsoft.AspNetCore.Mvc;
using TP_Modul9_Movie.Models;

namespace TP_Modul9_Movie.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private static List<Movie> movies = InitializeMovies();

        private static List<Movie> InitializeMovies()
        {
            return new List<Movie>
            {
                new Movie
                {
                    Title = "The Shawshank Redemption",
                    Director = "Frank Darabont",
                    Stars = new List<string> { "Tim Robbins", "Morgan Freeman", "Bob Gunton", "William Sadler" },
                    Description = "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency."
                },
                new Movie
                {
                    Title = "The Godfather",
                    Director = "Francis Ford Coppola",
                    Stars = new List<string> { "Marlon Brando", "Al Pacino", "James Caan", "Diane Keaton" },
                    Description = "The aging patriarch of an organized crime dynasty in postwar New York City transfers control of his clandestine empire to his reluctant youngest son."
                },
                new Movie
                {
                    Title = "The Dark Knight",
                    Director = "Christopher Nolan",
                    Stars = new List<string> { "Christian Bale", "Heath Ledger", "Aaron Eckhart", "Michael Caine" },
                    Description = "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice."
                }
            };
        }

        // GET: api/Movies
        [HttpGet]
        public ActionResult<IEnumerable<Movie>> GetMovies()
        {
            return Ok(movies);
        }

        // GET: api/Movies/{id}
        [HttpGet("{id}")]
        public ActionResult<Movie> GetMovie(int id)
        {
            if (id < 0 || id >= movies.Count)
            {
                return NotFound();
            }
            return Ok(movies[id]);
        }

        // POST: api/Movies
        [HttpPost]
        public ActionResult<Movie> PostMovie(Movie movie)
        {
            movies.Add(movie);
            return CreatedAtAction(nameof(GetMovie), new { id = movies.Count - 1 }, movie);
        }

        // DELETE: api/Movies/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteMovie(int id)
        {
            if (id < 0 || id >= movies.Count)
            {
                return NotFound();
            }
            movies.RemoveAt(id);
            return NoContent();
        }
    }
}
