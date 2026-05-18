using Model;
using Npgsql;
namespace DataBaseSQL
{
    public class DataBase
    {
        NpgsqlConnection connection= new NpgsqlConnection(APIKEY.API.Connect);
        public DataBase()
        {
        }
        public async Task AddtoDB(Result result)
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
        }
        public async Task DeletefromDB(string title)
        {

            var sql = "DELETE FROM public.\"Favorites\" WHERE title = @title";
            using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@title", title);

                await connection.OpenAsync();
                int rowsAffected = await command.ExecuteNonQueryAsync();
                await connection.CloseAsync();
                if (rowsAffected == 0)
                {
                    Console.WriteLine("Запис із такою назвою не знайдено.");
                }
            }
        }

    }
}
