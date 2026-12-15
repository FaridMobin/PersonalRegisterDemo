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

        public string FirstName {
            get { return firstName; }
            set { firstName = value; }
        }
        public string LastName {
            get { return lastName; }
            set { lastName = value; }
        }
        public double Salary {
            get { return salary; }
            set { salary = value; }
        }   

        public Employee(string firstName, string lastName, double salary)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.salary = salary;
        }

        public Employee(string firstName, string lastName, double salary)
        {
            FirstName = firstName;
            LastName = lastName;
            Salary = salary;
        }
    }
