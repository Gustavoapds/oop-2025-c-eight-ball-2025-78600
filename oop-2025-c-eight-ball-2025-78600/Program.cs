Console.WriteLine("Hello, World!");

Random random = new();

// List 1: Movies
List<string> movies = new()
{
    "The Shawshank Redemption",
    "The Godfather",
    "The Dark Knight",
    "Pulp Fiction",
    "Forrest Gump",
    "Inception",
    "Fight Club",
    "The Matrix",
    "Interstellar",
    "The Lord of the Rings: The Return of the King"
};

// List 2: Rainbow colors
List<string> rainbowColors = new()
{
    "Red",
    "Orange",
    "Yellow",
    "Green",
    "Blue",
    "Indigo",
    "Violet"
};

// List 3: Vegetables
List<string> vegetables = new()
{
    "Carrot",
    "Broccoli",
    "Spinach",
    "Potato",
    "Tomato",
    "Cucumber",
    "Onion",
    "Garlic",
    "Lettuce",
    "Peas"
};

// Pick a random movie
int randomMovieIndex = random.Next(movies.Count);
string randomMovie = movies[randomMovieIndex];

// Pick a random color
int randomColorIndex = random.Next(rainbowColors.Count);
string randomColor = rainbowColors[randomColorIndex];

// Pick a random vegetable
int randomVegIndex = random.Next(vegetables.Count);
string randomVegetable = vegetables[randomVegIndex];

Console.WriteLine($"Randomly selected movie: {randomMovie}");
Console.WriteLine($"Randomly selected color: {randomColor}");
Console.WriteLine($"Randomly selected vegetable: {randomVegetable}");
