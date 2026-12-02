using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab8.Models
{
    [Table("Employee")]
    public class Employee
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        [NotNull, MaxLength(9)]// SIN number cannot be left null
        public string SIN { get; set; }

        public string FullName { get; set; }

        public DateTime HireDate { get; set; }

        public override string ToString()
        {
            string newString = $"ID: {ID}\nSIN: {SIN}\nFull Name: {FullName}\nHire Date: {HireDate.ToShortDateString()}";
            return newString;
        }
    }
}
