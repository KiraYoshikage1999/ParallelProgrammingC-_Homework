using ParallelProgrammingC__Homework.Menu;
using System.IO;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using System.Linq;
using System.Diagnostics;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using ParallelProgrammingC__Homework.Entities;



namespace ParallelProgrammingC__Homework
{
    internal class Program

    {

        static void Main(string[] args)
        {
            Stopwatch sw = Stopwatch.StartNew();
            string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;";
            AppDbContext ap = new AppDbContext();
            //Pattern generated with Chat Gpt.
            string pattern = @"^[A-Z][a-z]+-[A-Z][a-z]+-[A-Z][a-z]+ - [a-zA-Z0-9_]+$";
            List<string> lines = new List<string>();
            Console.WriteLine("Enter file path: ");
            // C:\Users\Alexey\source\repos\ParallelProgrammingC#_Homework\UserList.txt
            string userPath = Console.ReadLine();

           

            lines = FileSQLMethod(userPath,ap, lines);

            /*foreach (var line in lines)
            {
                
                var user = new User { Name = line };

               
                ap.users.Add(user);
                Console.WriteLine($"{user.Name}");
            }*/

            //ap.SaveChanges();

            MenuFileSystem menuFileSystem = new MenuFileSystem();
            MainMenu mainMenu = new MainMenu();
            MenuLinqPLinq menuLinqPLinq = new MenuLinqPLinq();

           

            while (true)
            {
                mainMenu.Show();
                string UserChoose = Console.ReadLine();
                if (UserChoose == "1")
                {
                    menuFileSystem.Show();
                    UserChoose = Console.ReadLine();
                   Choose(UserChoose, userPath, pattern, lines);
                }
                if (UserChoose == "2")
                {
                    menuLinqPLinq.Show();
                    UserChoose = Console.ReadLine();
                    if (UserChoose == "1")
                    {
                        LinqSearch(lines,sw);
                    }
                    else if (UserChoose == "2") { ParallelSearch(lines,sw); }
                }

            }
        }

        public static List<string> FileMethod(string userPath)
        {
            if (File.Exists(userPath))
            {
                return File.ReadAllLines(userPath).ToList();
            }
            else
            {

                File.Create(userPath).Close();
                return new List<string>();
            }
        }

        //public static List<string> FileSQLMethod(string userPath, AppDbContext db , List<string> Lines)
        //{
        //   foreach(var user in db.users)
        //   {
        //            Lines.Add(user.Name); 
        //   }
        //   return Lines;
        //}

        public static List<string> FileSQLMethod(string userPath, AppDbContext db, List<string> Lines)
        {
            return db.users.Select(u => u.Name).ToList();
        }

        public static void Choose(string UserChoose, string userPath, string pattern, List<string> lines)
        {
            if (UserChoose == "1")
            {
                Console.WriteLine("Format for writing in Text File is Name-LastName-MiddleName");
                string UserNewUserString = Console.ReadLine();
                PatternCheck(pattern, UserNewUserString);

                lines.Add(UserNewUserString);
                File.WriteAllLines(userPath, lines);
                Console.WriteLine(" Added successfully");

            }
            else if (UserChoose == "2")
            {
                Console.WriteLine("Enter part of Name or Username to delete:");
                string keyword = Console.ReadLine();


                var results = lines
                .Where(u => u.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
                if (results.Any())
                {
                    foreach (var res in results)
                    {
                        Console.WriteLine($"Found: {res}");
                    }

                    Console.WriteLine("Enter exact line to delete:");
                    string toDelete = Console.ReadLine();

                    if (lines.Remove(toDelete))
                    {
                        File.WriteAllLines(userPath, lines); // сохраняем обновленный список
                        Console.WriteLine(" Deleted successfully");
                    }
                    else
                    {
                        Console.WriteLine("Line not found in list!");
                    }
                }
                else
                {
                    Console.WriteLine("Nothing found for your keyword.");
                }
            }
            else if (UserChoose == "3")
            {
                Console.WriteLine("File content:");
                foreach (string line in lines)
                    Console.WriteLine(line);
            }
            else
            {
                Console.WriteLine("Entered something wrong try again");
            }
        }

        public static void LinqSearch(List<string> lines, Stopwatch sw)
        {
                Console.WriteLine("Choose 1 to use keyword or choose 2 to don't use it");
                string userChoose = Console.ReadLine();
                if (userChoose == "1")
                {
                    Console.WriteLine("Enter part of Name or Username to search it:");
                    string keyword = Console.ReadLine();
                    
                        var results = lines.Where(u => u.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
                        foreach (string res in results) { Console.WriteLine(res); }
                    
                }
                else if (userChoose == "2")
                {
                    foreach (string line in lines) { Console.WriteLine($"{line}"); }
                }

            Console.WriteLine($"Time subsequent: {sw.ElapsedMilliseconds}");
        }

        public static void ParallelSearch(List<string> lines, Stopwatch sw)
        {
            Console.WriteLine("Choose 1 to use keyword or choose 2 to don't use it");
            string userChoose = Console.ReadLine();

            if (userChoose == "1")
            {
                Console.WriteLine("Enter part of Name or Username to delete:");
                string keyword = Console.ReadLine();

                var results = lines
                    .AsParallel() 
                    .Where(line => line.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                foreach (var res in results)
                {
                    Console.WriteLine(res);
                }
            }
            else if (userChoose == "2")
            {
                
                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }
            }

            Console.WriteLine($"Time subsequent: {sw.ElapsedMilliseconds}");
        }




            public static void PatternCheck(string pattern, string userString)
        {
            Console.WriteLine("Format for writing in Text File is Name-LastName-MiddleName");
            string UserNewUserString = Console.ReadLine();
            bool IsMatch = Regex.IsMatch(UserNewUserString, pattern);
            Console.WriteLine(IsMatch ? "This user profile is correct" : "User profile is Wrong try again");
            while(IsMatch = false) { PatternCheck(pattern, UserNewUserString); }
            //return true;
        }

        static void InitializeDatabase(SqlConnection connectionString)
        {
            /*string createTable = @"CREATE TABLE IF NOT EXISTS Users (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    FullName TEXT NOT NULL,
                                    Username TEXT NOT NULL
                                  );";*/
            //using (var cmd = new SQLiteCommand(createTable, connectionString))
            //{
            //    cmd.ExecuteNonQuery();
            //}

            connectionString.Execute(@"
                IF NOT EXISTS (SELECT * FROM sybobjects WHERE name='Users' and xtype='U')
                BEGIN
                    CREATE TABLE IF NOT EXISTS Users (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    FullName TEXT NOT NULL,
                                    Username TEXT NOT NULL
                                  );
                END;");
        }
    }
}
