using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalRegisterDemo
{
    internal class Employee
    {
        private string firstName;
        private string lastName;
        private double salary;

        public Employee(string firstName, string lastName, double salary)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.salary = salary;
        }
    }
}
