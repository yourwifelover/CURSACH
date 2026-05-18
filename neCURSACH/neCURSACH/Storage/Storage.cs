using Newtonsoft.Json;
using Model;
using DataBaseSQL;
using neCURSACH.Services;
namespace Memory;

public class Storage
{
    string path = "movies.json";
    public Storage() { }
    DataBase dataBase = new DataBase();
    Result result = new Result();
    MovieTMDB service = new MovieTMDB();
    public List<Result> GetAll() 
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            var movies = JsonConvert.DeserializeObject<List<Result>>(json);
            if(movies == null)                
                movies = new List<Result>();            
            return movies;
        }
        else 
        {             
            var movies = new List<Result>();
            return movies;
        }
    }
    public async Task Save(string movie) 
    {
        var details = await service.GetDetails(movie);
        result.title = details.title;
        result.overview = details.overview;
        result.release_date = details.release_date;
        result.vote_average = details.vote_average;
        await dataBase.AddtoDB(result);
    }
    public async Task Delete(string name) 
    {    
        await dataBase.DeletefromDB(name);
        
        
    }
    public async Task Update(string name, Details updatedMovie)
    { 
        var movies = GetAll();
        var movieToUpdate = movies.FirstOrDefault(m=> m.title==name);

        if (movieToUpdate != null)
        {
            movieToUpdate.title = updatedMovie.title;

            movieToUpdate.overview = updatedMovie.overview;
            string json = JsonConvert.SerializeObject(movies);
            File.WriteAllText(path, json);
        }       
    }



}
