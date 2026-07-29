using System;

enum Genre
{
    Fiction,
    NonFiction,
    Science
}
class Book
{
    private string password = "secret";
    internal int copiesInStock = 5;
    public string Title;
    public Genre Genre { get; set; }
}
class Program
{
    static void Main()
    {
        Book book = new Book();

        // Question 1
        // Console.WriteLine(book.password);
        // This does not compile because password is private.

        // Question 2
        Console.WriteLine(book.copiesInStock);

        // Question 3
        book.Title = "C# Basics";
        Console.WriteLine(book.Title);

        // Question 4
        book.Genre = Genre.Science;
        Console.WriteLine(book.Genre);

        // Question 5
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);

        //   Question 6
        int genreNumber = 1;
        Genre genre1 = (Genre)genreNumber;
        Console.WriteLine(genre1);

        // Question 7
        Genre genre2 = Genre.Fiction;
        string text = genre2.ToString();
        Console.WriteLine(text);

        // Question 8
        string genreText = "Science";
        Genre genre3 = (Genre)Enum.Parse(typeof(Genre), genreText);
        Console.WriteLine(genre3);

        //    Question 9
        string genreText2 = "Mystery";
        Genre genre4;
        if (Enum.TryParse(genreText2, out genre4))
        {
            Console.WriteLine(genre4);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}