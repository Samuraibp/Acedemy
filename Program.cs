using System;
using Microsoft.Data.SqlClient;

namespace Academy
{
    internal class Program
    {
        static string connectionString =
            "Server=WIN-3QD5CVTTLOO\\SQLEXPRESS;Database=Academy2;TrustServerCertificate=True;Trusted_Connection=True;";

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1 - Teachers x Groups");
                Console.WriteLine("2 - Faculties financing");
                Console.WriteLine("3 - Curators & Groups");
                Console.WriteLine("4 - Teachers in CS101");
                Console.WriteLine("5 - Teachers & Faculties");
                Console.WriteLine("6 - Departments & Groups");
                Console.WriteLine("7 - Subjects of John Smith");
                Console.WriteLine("8 - Departments of Programming");
                Console.WriteLine("9 - Groups of Computer Science");
                Console.WriteLine("10 - 2th year groups + faculties");
                Console.WriteLine("11 - Lectures in B103");
                Console.WriteLine("0 - Exit");

                Console.Write("Select: ");
                var choice = Console.ReadLine();

                if (choice == "0") break;

                string? sql = choice switch
                {
                    "1" => @"SELECT t.Name, t.Surname, g.Name AS GroupName
                             FROM Teachers t CROSS JOIN Groups g",

                    "2" => @"SELECT f.Name
                             FROM Faculties f
                             JOIN Departments d ON d.FacultyId = f.Id
                             GROUP BY f.Id, f.Name, f.Financing
                             HAVING SUM(d.Financing) < f.Financing",

                    "3" => @"SELECT c.Surname, g.Name
                             FROM Curators c
                             JOIN GroupsCurators gc ON gc.CuratorId = c.Id
                             JOIN Groups g ON g.Id = gc.GroupId",

                    "4" => @"SELECT DISTINCT t.Name, t.Surname
                             FROM Teachers t
                             JOIN Lectures l ON l.TeacherId = t.Id
                             JOIN GroupsLectures gl ON gl.LectureId = l.Id
                             JOIN Groups g ON g.Id = gl.GroupId
                             WHERE g.Name = 'CS101'",

                    "5" => @"SELECT DISTINCT t.Surname, f.Name
                             FROM Teachers t
                             JOIN Lectures l ON l.TeacherId = t.Id
                             JOIN GroupsLectures gl ON gl.LectureId = l.Id
                             JOIN Groups g ON g.Id = gl.GroupId
                             JOIN Departments d ON d.Id = g.DepartmentId
                             JOIN Faculties f ON f.Id = d.FacultyId",

                    "6" => @"SELECT d.Name, g.Name
                             FROM Departments d
                             JOIN Groups g ON g.DepartmentId = d.Id",

                    "7" => @"SELECT DISTINCT s.Name
                             FROM Subjects s
                             JOIN Lectures l ON l.SubjectId = s.Id
                             JOIN Teachers t ON t.Id = l.TeacherId
                             WHERE t.Name = 'John' AND t.Surname = 'Smith'",

                    "8" => @"SELECT DISTINCT d.Name
                             FROM Departments d
                             JOIN Groups g ON g.DepartmentId = d.Id
                             JOIN GroupsLectures gl ON gl.GroupId = g.Id
                             JOIN Lectures l ON l.Id = gl.LectureId
                             JOIN Subjects s ON s.Id = l.SubjectId
                             WHERE s.Name = 'Programming'",

                    "9" => @"SELECT g.Name
                             FROM Groups g
                             JOIN Departments d ON d.Id = g.DepartmentId
                             JOIN Faculties f ON f.Id = d.FacultyId
                             WHERE f.Name = 'Computer Science'",

                    "10" => @"SELECT g.Name, f.Name
                              FROM Groups g
                              JOIN Departments d ON d.Id = g.DepartmentId
                              JOIN Faculties f ON f.Id = d.FacultyId
                              WHERE g.Year = 2",

                    "11" => @"SELECT DISTINCT t.Name, t.Surname, s.Name, g.Name
                              FROM Teachers t
                              JOIN Lectures l ON l.TeacherId = t.Id
                              JOIN Subjects s ON s.Id = l.SubjectId
                              JOIN GroupsLectures gl ON gl.LectureId = l.Id
                              JOIN Groups g ON g.Id = gl.GroupId
                              WHERE l.LectureRoom = 'B103'",

                    _ => null
                };

                if (sql == null)
                {
                    Console.WriteLine("Wrong option!");
                    continue;
                }

                ExecuteQuery(sql);
            }
        }

        static void ExecuteQuery(string sql)
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();

            using var command = new SqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            for (int i = 0; i < reader.FieldCount; i++)
                Console.Write(reader.GetName(i) + "\t");
            Console.WriteLine("\n--------------------------------");

            while (reader.Read())
            {
                for (int i = 0; i < reader.FieldCount; i++)
                    Console.Write(reader[i] + "\t");
                Console.WriteLine();
            }
        }
    }
}