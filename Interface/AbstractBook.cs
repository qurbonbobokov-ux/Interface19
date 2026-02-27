using System;

namespace Interface;

public abstract class AbstractBook : Readable
{
    private string title =" ";
    private string author = " ";

    public void SetTitle(string title)
    {
        this.title = title;
    }

    public void SetAuthor(string author)
    {
        this.author = author;
    }

    public string GetTitle()
    {
        return title;
    }

    public string GetAuthor()
    {
        return author;
    }

    public void Read()
    {
        Console.WriteLine($"The book \"{title}\" by {author} is being read.");
    }
}
