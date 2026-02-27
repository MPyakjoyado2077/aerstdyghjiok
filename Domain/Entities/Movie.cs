
public class Movie
{
    public int Id{get;set;}
    public string Title{get;set;}=string.Empty;
    public string Director{get;set;}=string.Empty;
    public int Year{get;set;}

    public void AddMovie(Movie movie)
    {
        throw new NotImplementedException();
    }

    public object GetByIdMovie(int a)
    {
        throw new NotImplementedException();
    }
}