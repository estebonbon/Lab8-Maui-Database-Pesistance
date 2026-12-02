using Lab8.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;


namespace Lab8.Services
{
    public class DatabaseService
    {
        //Holds the connection for our database
        private SQLiteAsyncConnection? _database;

        //Stores the file path for the database file, and it is static so it belongs to the class instead of just one instance
        private static readonly string _fileName = Path.Combine(FileSystem.AppDataDirectory, "Employees.db");

        private static readonly SQLiteOpenFlags _flags =
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache; //Allows you to read and write, create the database if it doesn't exist, and allows multiple connections to the database   "|" lets you combine multiple settings into 1


        //CREATE THE DATABASE, Initialise METHOD, ALL DATABSE mathods need to call this before preforming an operation
        private async Task InitAsync()
        {
            if (_database is not null) 
            {
                if (!await TableExistsAsync<Employee>()) //If the bool drom the method is false, then the table doesn't exist and we need to create it
                {
                    await _database.CreateTableAsync<Employee>(); //Creates the table if it doesn't exist

                    //Now that the table is created, we can seed it with records
                    await SeedEmployeeRecordsAsync(); //Seeds the database with records
                }
                return; //This skips over creating the table   I AM NOT FOLLOWING DRY
            }
            

            //Establich the connection to the database
            _database = new SQLiteAsyncConnection(_fileName, _flags); //This line creates the database file if it doesn't exist, and stores is it in the _database variable, the flags tell you how to connect

            if (!await TableExistsAsync<Employee>()) //If the bool drom the method is false, then the table doesn't exist and we need to create it
            {
                await _database.CreateTableAsync<Employee>(); //Creates the table if it doesn't exist

                //Now that the table is created, we can seed it with records
                await SeedEmployeeRecordsAsync(); //Seeds the database with records
            }

        }

        //CHECK if the database exists
        private async Task<bool> TableExistsAsync<T>() where T : new() //Either true of false returned, T means you cna pass in a class as the datatype, where means the class must have a public paramterlless constructor
        {
            string tableName = typeof(T).Name; //Gets the name of the class, which is the same as the table name

            string query = $"SELECT name FROM sqlite_master WHERE type='table' and name='{tableName}'"; //Search the master table inside SQLite to find the connection to our table

            var result = await _database.ExecuteScalarAsync<string>(query); //Executes the query and returns the name of the table if it exists, otherwise returns null, ExecuteScalarAsync<string>() retrieves a single value as a string.

            return !string.IsNullOrEmpty(result); //Returns true if the table exists, false if it doesn't
        }

        //Create the seeding method
        private async Task SeedEmployeeRecordsAsync()
        {
            List<Employee> tempEmployees = new List<Employee>()
            {
                new Employee { SIN = "123456789", FullName = "John Smith", HireDate = new DateTime(2002, 1, 15) },
                new Employee { SIN = "234567891", FullName = "David Watson", HireDate = new DateTime(2003, 10, 9) },
                new Employee { SIN = "345678912", FullName = "John Mark", HireDate = new DateTime(2009, 7, 4) },
                new Employee { SIN = "456789123", FullName = "Lily Grace", HireDate = new DateTime(2010, 6, 23) },
                new Employee { SIN = "567891234", FullName = "Abby Feilds", HireDate = new DateTime(2011, 5, 15) },

            };

            await _database.InsertAllAsync(tempEmployees); //Inserts all the records into the database
        }

        public async Task<List<Employee>> GetItems()
        {
            await InitAsync(); //Initializes the database if it hasn't been initialized yet, make sure the connection and table have been initialized

            return await _database.Table<Employee>().ToListAsync(); //Returns a list of all the records in the Employee table and stores it in a list of Employee objects, like typing SELECT FROM Employee.
        }

        public async Task<Employee?> Search(string sin) //Employee? means it can return an Employee object or null, if the record doesn't exist
        {
            await InitAsync(); //Check if the database is initialized, if not, it will initialize it

            return await _database.Table<Employee>()
                    .Where(equals => equals.SIN == sin) //Which filter or condition to use, in this case we are filtering the records where the SIN matches the input parameter
                    .FirstOrDefaultAsync();

            //SELECT *
            //FROM Employee
            //WHERE SIN = '000000003'
            //LIMIT 1;
        }
    }
}
