using Infrastructure.Interfaces;
using Infrastructure.Services;

var movieservice=new MovieService();
while (true)
{
    Console.WriteLine("Add new Movie :1");
    Console.WriteLine("Get all Movie :2");
    Console.WriteLine("Get movie by id Movie :3");
    Console.WriteLine("Update Movie :5");
    Console.WriteLine("Delete Movie :");
    Console.WriteLine("Exit :0");

int choice = Convert.ToInt32(Console.ReadLine());
switch (choice)
{
    case 1:
        
        AddMovie();
        break;
    case 2:
        GetAllMovies();
        break;
    case 3:
        GetMovieById();
        break;
    case 0:
        return;
    default:
        System.Console.WriteLine("Enter correct num");
}
}


void AddMovie()
{
    var movie = new Movie();
    Console.WriteLine("Enter your title");

    string a = Convert.ToString(Console.ReadLine());

    Console.WriteLine("Enter your director");

    string b = Convert.ToString(Console.ReadLine());

    Console.WriteLine("Enter your year");
    int v = Convert.ToInt32(Console.ReadLine());
    movie.AddMovie(movie);
    Console.WriteLine("create succesfull");
}

void GetAllMovies()
{
    var movies = movieservice.GetAllMovies();
    foreach (var item in movies)
    {
        Console.WriteLine($"{item.Id} {item.Title} {item.Director} {item.Year}");
    }
}
void GetMovieById()
{
    System.Console.WriteLine("Enter your id");
    int a = Convert.ToInt32(Console.ReadLine());
    var item = movieservice.GetByIdMovie(a);
    Console.WriteLine($"{item.Id} {item.Title} {item.Director} {item.Year}");
}
