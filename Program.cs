using System;
using Microsoft.Data.Sqlite;

public class Program
{
    const string dbPath = "Movies.db";
    const string connectionString = $"Data Source={dbPath}";

    static void Main(string[] args)
    {
        SetupDatabase();
        MainMenu();
    }

    private static void MainMenu()
    {
        while (true)
        {
            Console.WriteLine("\n    MENU    ");
            Console.WriteLine("1. Реєстрація користувача");
            Console.WriteLine("2. Перегляд наявних юзерів");
            Console.WriteLine("0. Вихід");
            Console.Write("Вибір: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RegisterUser();
                    break;
                case "2":
                    ViewUsers();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невірний вибір!");
                    break;
            }
        }
    }

    private static void RegisterUser()
    {
        Console.Write("Введіть ім'я: ");
        string name = Console.ReadLine();
        Console.Write("Введіть логін: ");
        string login = Console.ReadLine();
        Console.Write("Введіть пароль: ");
        string password = Console.ReadLine();

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "INSERT INTO Users (Name, Login, Password) VALUES (@name, @login, @password)";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);
                command.ExecuteNonQuery();
                Console.WriteLine("Користувача зареєстровано!");
            }
        }
    }

    private static void ViewUsers()
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "SELECT Id, Name, Login FROM Users";

            using (var command = new SqliteCommand(sql, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        Console.WriteLine("\nСписок користувачів:");
                        while (reader.Read())
                        {
                            Console.WriteLine($"ID: {reader["Id"]} | Name: {reader["Name"]} | Login: {reader["Login"]}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Юзерів не знайдено!");
                    }
                }
            }
        }
    }

    private static void SetupDatabase()
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = @"
                CREATE TABLE IF NOT EXISTS Titles (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT,
                    Duration INTEGER
                );
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT,
                    Login TEXT,
                    Password TEXT
                );";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}