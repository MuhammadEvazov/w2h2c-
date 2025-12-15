using System;

namespace Task3;

public class Author
{
    private string _name;

    private int _age;

    private string _nationality;

    public void GetName(string name)
    {
        _name = name;
    }

    public void GetAge(int age)
    {
        _age = age;
    }

    public void GetNationality(string nationality)
    {
        _nationality = nationality;
    }

    public void Introduce()
    {
        System.Console.WriteLine($"My name is {_name}. I am {_age} years old. I am {_nationality}");
    }

    public void CelebrateBirthday(int age)
    {
        _age = age;
        age++;
    }

    public Author()
    {
        
    }
    public Author(string name, int age)
    {
        _name = name;
        _age = age;
    }

    public Author(string name, int age, string nationality)
    {
        _name = name;
        _age = age;
        _nationality = nationality;
    }
}
