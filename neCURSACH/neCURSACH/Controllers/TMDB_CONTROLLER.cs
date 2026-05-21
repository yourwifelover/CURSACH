using Microsoft.AspNetCore.Mvc;
using neCURSACH.Services;
using Model;
using Memory;

using System.Threading.Tasks;

namespace neCURSACH.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TMDB_ : ControllerBase
    {
        private readonly ILogger<TMDB_> _logger;
        private MovieTMDB service = new MovieTMDB();
        Storage storage = new Storage();

        public TMDB_(ILogger<TMDB_> logger)
        {
            _logger = logger;
        }

        [HttpGet("PopularMovies")]
        public async Task<ActionResult<MainOne>> PopularMovies(int page)
        {
            try
            {
                var result = await service.PopularMovies(page);
                return StatusCode(200, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error, something wrong");
            }
        }


        [HttpGet("RandomRecentMovie")]
        public async Task<ActionResult<MainOne>> RandomRecentMovie()
        {
            try
            {
                var result = await service.RandomMovie();
                return StatusCode(200, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error, something wrong");
            }
        }

        [HttpGet("TopRated")]
        public async Task<ActionResult<MainOne>> TopRatedMovies(int count)
        {
            try
            {
                var result = await service.TopRated(count);
                return StatusCode(200, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error, something wrong");
            }
        }


        [HttpGet("SearchByGenre")]
        public async Task<ActionResult<List<Result>>> SearchByGenre(string genre)
        {
            try
            {
                var result = await service.SearchByGenre(genre);
                return StatusCode(200, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error, something wrong");
            }
        }


        [HttpGet("Search")]
        public async Task<ActionResult<MainOne>> SearchMovies(string query)
        {
            try
            {
                var result = await service.FindMovie(query);
                return StatusCode(200, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error, something wrong");
            }
        }
        // POST, PUT, DELETE
        [HttpPost("Favorite")]
        public async Task<ActionResult> Favorite(string name)
        {

            try
            {

                storage.Save(name);
                return StatusCode(201, "Movie added to favorites successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error, something wrong");
            }
        }


        [HttpDelete("Delete")]
        public ActionResult DeleteMovie(string name)
        {
            try
            {
                storage.Delete(name);
                return StatusCode(204, "Movie deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error, something wrong");
            }
        }
        [HttpPut("Update")]
        public ActionResult UpdateMovie(string name, Details updatedMovie)
        {
            try
            {
                storage.Update(name, updatedMovie);
                return StatusCode(204, "Movie updated successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error, something wrong");
            }
        }
    }
}