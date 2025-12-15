using Task2;

System.Console.WriteLine("Enter your FirstName: ");
string firstname = Console.ReadLine();

System.Console.WriteLine("Enter your LastName: ");
string lastname = Console.ReadLine();

System.Console.WriteLine("Enter your UserName: ");
string username = Console.ReadLine();

System.Console.WriteLine("Enter your Password: ");
string password = Console.ReadLine();




User user1 = new User()
{
    FirstName = firstname,
    LastName = lastname,
    UserName = username,
    Password = password
};

user1.Login("Gordon", "Gor2112");

System.Console.WriteLine(user1.GetFullInfo());


