namespace Infrastructure.Interfaces;

public interface IMovieService
{
    int AddMovie(Movie movie);
    List<Movie> GetAllMovies();
    Movie? GetByIdMovie(int id);
    int UpdateMovie(Movie movie);
    int DeleteMovie(int id);
}
