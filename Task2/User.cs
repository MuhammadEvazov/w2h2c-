using System;

namespace Task2;

public class User
{
    public string FirstName;

    public string LastName;

    public string UserName;

    public string Password;

    public bool IsLoggedIn;


    public void Login(string username, string password)
    {
        if (Password == password && UserName == username)
        {
            IsLoggedIn = true;
            System.Console.WriteLine("User logged in Successfully");
        }

        else
        {
            IsLoggedIn = false;
            System.Console.WriteLine("Your password pr username is incorrect");
        }

    }

    public void Logout()
    {
        IsLoggedIn = false;
    }

    public string GetFullInfo()
    {
        return $"{FirstName} {LastName} - {IsLoggedIn}";
    }
    
}
