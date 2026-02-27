using System;

namespace Interface;

public class Book : AbstractBook, Borrowable
{
    public void Borrow()
    {
        Console.WriteLine($"The book \"{GetTitle()}\" has been borrowed.");
    }

    public void ReturnBook()
    {
        Console.WriteLine($"The book \"{GetTitle()}\" has been returned.");
    }
}
