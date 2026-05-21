using Model;
using Npgsql;
using neCURSACH.Services;
namespace DataBaseSQL
{
    public class DataBase
    {
        NpgsqlConnection connection= new NpgsqlConnection(APIKEY.API.Connect);
        MovieTMDB movieTMDB = new MovieTMDB();
        public DataBase()
        {
        }
        public async Task<bool> AddtoDB(Result result)
        {
            try
            {
                var sql = "INSERT INTO public.\"Favorites\" (title, overview, release_date, vote_average) " +
              "VALUES (@title, @overview, @release_date, @vote_average)";
                NpgsqlCommand command = new NpgsqlCommand(sql, connection);
                command.Parameters.AddWithValue("@title", result.title);
                command.Parameters.AddWithValue("@overview", result.overview);
                command.Parameters.AddWithValue("@release_date", result.release_date);
                command.Parameters.AddWithValue("@vote_average", result.vote_average);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                await connection.CloseAsync();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> DeletefromDB(string title)
        {
            try
            {
                var sql = "DELETE FROM public.\"Favorites\" WHERE title = @title";
                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    var details = await movieTMDB.GetDetails(title);
                    var name = details.title;
                    command.Parameters.AddWithValue("@title", name);

                    await connection.OpenAsync();
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    await connection.CloseAsync();                    
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
