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
        {
            return false;
        }
        
        IsBorrowed = true;
        return true;
    }

    public bool Return()
    {
        if (!IsBorrowed)
        {
            return false;
        }
        
        IsBorrowed = false;
        return true;
    }
}

// Paskaidrojums: IsBorrowed ir ar private set, jo tikai Book klase pati var mainît grâmatas stâvokli
// (vai tâ ir izsniegta vai brîva). Tas nodroðina enkapsulâciju - ârçjais kods nevar tieði mainît
// grâmatas stâvokli, bet tikai izsaukt Borrow() un Return() metodes, kas apstrâdâ loìiku.
// 
// Book un BookPrinter ir atseviðías klases, jo tâs pilda atðíirîgas atbildîbas
// (Single Responsibility Principle - SOLID S). Book ir atbildîga par grâmatas datu uzglabâðanu
// un stâvokïa pârvaldîðanu, bet BookPrinter ir atbildîga tikai par grâmatas informâcijas izvadi.
// Tas padara kodu elastîgâku un vieglâk uzturçjamu.