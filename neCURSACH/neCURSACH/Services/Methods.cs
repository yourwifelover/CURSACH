using APIKEY;
using Model;
using Newtonsoft.Json;


namespace neCURSACH.Services
{
    public class MovieTMDB
    {

        private readonly HttpClient client = new HttpClient();  
        private readonly API api = new API();
        public string apiKey;
        Result results = new Result();
        public MovieTMDB()
        {
            apiKey = api.apiKey;
        }
        

        public async Task<MainOne> PopularMovies(int page)
        {
            try
            {
                var response = await client.GetAsync($"https://api.themoviedb.org/3/movie/popular?api_key={apiKey}&page={page}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<MainOne>(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching popular movies: {ex.Message}");
                return null;
            }
        }
        public async Task<Result> GetDetails(string name)
        {
            try
            {
                var response = await client.GetAsync($"https://api.themoviedb.org/3/search/movie?api_key={apiKey}&query={name}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                var searchresult = JsonConvert.DeserializeObject<MainOne>(content);
                var movie = searchresult.results[0];


                return new Result
                (
                    movie.title,
                    movie.overview,
                    movie.release_date,
                    movie.vote_average
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching movie details: {ex.Message}");
                return null;
            }
        }

        public async Task<string> FindMovie(string name)
        {
            try
            {
                var response = await client.GetAsync($"https://api.themoviedb.org/3/search/movie?api_key={apiKey}&query={name}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                var searchresult = JsonConvert.DeserializeObject<MainOne>(content);
                var title = searchresult.results[0].title;
                var details = await GetDetails(name);
                var overview = details.overview;
                var movie = $"{title}: " +
                    $"{overview}";
                return movie;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error finding movie: {ex.Message}");
                return null;
            }
        }


        public async Task<Result> RandomMovie()
        {
            try
            {
                var randomPage = new Random().Next(1, 500); 
                var response = await client.GetAsync($"https://api.themoviedb.org/3/discover/movie?api_key={apiKey}&page={randomPage}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                var movies = JsonConvert.DeserializeObject<MainOne>(content);

                var randomIndex = new Random().Next(0, movies.results.Length);
                return movies.results[randomIndex]; ;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching new random movie: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Result>> TopRated(int num_of_thebestt_ones)
        {
            try
            {
                var response = await client.GetAsync($"https://api.themoviedb.org/3/movie/top_rated?api_key={apiKey}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                var movies = JsonConvert.DeserializeObject<MainOne>(content);
                var list = new List<Result>();
                for (int i = 0; i < num_of_thebestt_ones; i++)
                {
                    list.Add(movies.results[i]);

                }
                return list;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching top rated movies: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Result>> SearchByGenre(string genre)
        {
            try
            {
                int id = 0;

                var genres = new Dictionary<string, int>
            {
                { "Action", 28 },
                { "Adventure", 12 },
                { "Animation", 16 },
                { "Comedy", 35 },//
                { "Crime", 80 },
                { "Documentary", 99 },
                { "Drama", 18 },
                { "Family", 10751 },
                { "Fantasy", 14 },
                { "History", 36 },
                { "Horror", 27 },
                { "Music", 10402 },
                { "Mystery", 9648 },
                { "Romance", 10749 },
                { "Science Fiction", 878 },
                { "TV Movie", 10770 },
                { "Thriller", 53 }
            };
                if (genres.ContainsKey(genre))
                    id = genres[genre];
                var response = await client.GetAsync($"https://api.themoviedb.org/3/discover/movie?api_key={apiKey}&with_genres={id}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                var movies = JsonConvert.DeserializeObject<MainOne>(content);
                List<Result> list = new List<Result>();
                for (int i = 0; i < movies.results.Count(); i++)
                {
                    list.Add(movies.results[i]);
                }
                return list;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching movies by genre: {ex.Message}");
                return null;
            }
        }
    }
}
