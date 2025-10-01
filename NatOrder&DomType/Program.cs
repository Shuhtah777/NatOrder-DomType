using System;
using System.Collections.Generic;
using System.Text;

class Book : IComparable<Book>
{
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    // --- IComparable<Book> ---
    public int CompareTo(Book? other)
    {
        if (other == null) return 1;

        int byAuthor = string.Compare(Author, other.Author, StringComparison.Ordinal);
        if (byAuthor != 0) return byAuthor;

        int byTitle = string.Compare(Title, other.Title, StringComparison.Ordinal);
        if (byTitle != 0) return byTitle;

        return Year.CompareTo(other.Year);
    }

    // --- Equals/GetHashCode ---
    public override bool Equals(object? obj)
    {
        if (obj is Book other)
        {
            // Логічна рівність: тільки Title + Author
            return string.Equals(Title, other.Title, StringComparison.Ordinal)
                && string.Equals(Author, other.Author, StringComparison.Ordinal);
        }
        return false;
    }

    public override int GetHashCode()
    {
        // Узгодження з Equals — тільки Title+Author
        return HashCode.Combine(Title, Author);
    }

    public override string ToString()
    {
        return $"{Author} - \"{Title}\" ({Year})";
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        List<Book> books = new List<Book>
        {
            new Book("Кобзар", "Шевченко", 1840),
            new Book("Майстер і Маргарита", "Булгаков", 1967),
            new Book("Війна і мир", "Толстой", 1869),
            new Book("Герой нашого часу", "Лермонтов", 1840),
            new Book("Мертві душі", "Гоголь", 1842),
            new Book("Кобзар", "Шевченко", 1860) // інший рік, але Equals=true для першої
        };

        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Початковий список ===");
        books.ForEach(b => Console.WriteLine(b));

        // --- Сортування ---
        books.Sort();
        Console.WriteLine("\n=== Після Sort() ===");
        books.ForEach(b => Console.WriteLine(b));

        // --- BinarySearch ---
        var searchTarget1 = new Book("Кобзар", "Шевченко", 1840); // існуючий
        int index1 = books.BinarySearch(searchTarget1);
        Console.WriteLine($"\nBinarySearch(існуючий): {index1}");

        var searchTarget2 = new Book("Лісова пісня", "Леся Українка", 1911); // неіснуючий
        int index2 = books.BinarySearch(searchTarget2);
        Console.WriteLine($"BinarySearch(неіснуючий): {index2}"); // <0
    }
}
