using Dapper;
using DapperStudentApp;
using Microsoft.Data.Sqlite;
//using System.Net.WebSockets;
//using System.Transactions;
//using System.Xml.Linq;

var path = DatabasePath.dbPath;
Console.WriteLine(File.Exists(path) ? "File found" : "File missing");

using var connection = new SqliteConnection($"Data Source={path}");
connection.Open();

Console.WriteLine("Connected");


while (true)
{
    var sqlSelect = "Select * from People";

    var res = await connection.QueryAsync<People>(sqlSelect);

    if (res != null)
    {
        foreach (People p in res)
        {
            Console.WriteLine($"Name: {p.Name} ----- Age: {p.Age}");
            Console.WriteLine("\n");
        }
    }

    var sqlInsert = "Insert into People(Age, Name) VALUES (@Age, @Name)";

    int NewAge;
    while (true)
    {
        Console.WriteLine("Enter Age: ");
        string? ageInput = Console.ReadLine();

        if (int.TryParse(ageInput, out NewAge))
        {
            break;
        }
        else
        {
            Console.WriteLine("Invalid input");
        }
    }


    Console.WriteLine("Enter Name: ");
    string? NewName = Console.ReadLine();

    var person = new People()
    {
        Age = NewAge,
        Name = NewName ?? ""
    };

    var rowsAffected = await connection.ExecuteAsync(sqlInsert, person);


    Console.WriteLine("Do you want to add another entry? y/n");
    char ans = (char)Console.Read();
    if (ans == 'n')
    {
        break;
    }
}
connection.Close();
