using Dapper;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class MovieService : IMovieService
{
    private const string con =
        @$"Host=localhost; Port=5432; Username=postgres; Database=adonethome4; Password=12345";

    public int AddMovie(Movie movie)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        var cmd = "Insert into movies(title,director,year) Values(@title,@director,@year)";
        int comand = connection.Execute(cmd, movie);
        return comand;
    }

    public int DeleteMovie(int id)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        var cmd = @$"delete from movies Where id=@id";
        int result = connection.Execute(cmd, new { id });
        return result;
    }

    public List<Movie> GetAllMovies()
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        var cmd = @$"select * from movies";
        var results = connection.Query<Movie>(cmd).ToList();
        return results;
    }

    public Movie? GetByIdMovie(int id)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        var cmd = @$"select * from movies Where id = @id";
        var result = connection.QuerySingle<Movie>(cmd, new { id });
        return result;
    }

    public int UpdateMovie(Movie movie)
    {
        using var connection = new NpgsqlConnection(con);
        connection.Open();
        var cmd = @$"Update movies Set title=@title; director=@director; year=@year;";
        int result = connection.Execute(cmd, movie);
        return result;
    }
}
