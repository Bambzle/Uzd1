public class Book
{
    public string Title { get; }
    public string Author { get; }
    public bool IsBorrowed { get; private set; }

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
        IsBorrowed = false;
    }

    public bool Borrow()
    {
        if (IsBorrowed)
            return false;

        IsBorrowed = true;
        return true;
    }

    public bool Return()
    {
        if (!IsBorrowed)
            return false;

        IsBorrowed = false;
        return true;
    }
}

public class BookPrinter
{
    public void Print(Book book)
    {
        string status = book.IsBorrowed ? "izsniegta" : "brīva";
        Console.WriteLine($"{book.Title} ({book.Author}) - {status}");
    }
}

// Paskaidrojums:
// IsBorrowed ir ar private set, jo tā stāvokli drīkst mainīt tikai pati Book klase
// caur Borrow() un Return() metodēm. Tas nodrošina enkapsulāciju un neļauj
// ārējam kodam vienkārši mainīt grāmatas stāvokli bez loģikas pārbaudes.
// Book un BookPrinter ir atsevišķas klases pēc Single Responsibility (S) SOLID principa:
// Book klase ir atbildīga TIKAI par grāmatas datu un stāvokļa pārvaldību,
// bet BookPrinter klase ir atbildīga TIKAI par informācijas izvadi.
// Tas padara kodu elastīgāku, testējamāku un vieglāk uzturējamu.