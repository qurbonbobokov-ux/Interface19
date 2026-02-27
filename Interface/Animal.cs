using System;

public abstract class Animal
{
    private string name=" ";

    public void SetName(string name)
    {
        this.name = name;
    }

    public string GetName()
    {
        return name;
    }

    public abstract void Eat();
}