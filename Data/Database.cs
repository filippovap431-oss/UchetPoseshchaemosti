using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace UchetPoseshchaemosti.Data
{
    internal static class Database
    {
        private static readonly string DatabasePath =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "UchetPoseshchaemosti",
                "attendance.db"
            );

        public static SqliteConnection GetConnection()
        {
            string? directory = Path.GetDirectoryName(DatabasePath);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            var connection = new SqliteConnection($"Data Source={DatabasePath}");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();

            return connection;
        }

        public static void Initialize()
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Students (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Attendance (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    StudentId INTEGER NOT NULL,
                    AttendanceDate TEXT NOT NULL,
                    Status TEXT NOT NULL,
                    UNIQUE (StudentId, AttendanceDate),
                    FOREIGN KEY (StudentId)
                        REFERENCES Students(Id)
                        ON DELETE CASCADE
                );
            ";

            command.ExecuteNonQuery();
        }
    }
}





