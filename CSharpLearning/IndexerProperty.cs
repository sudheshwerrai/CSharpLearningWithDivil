
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;

namespace CSharpLearning
{
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
    }
    class Company
    {
        List<Employee> employeeList = null;
        public Company(int number)
        {
            
        }
        public Company()
        {
            employeeList = new List<Employee>()
            {
                new Employee() { Id = 1, Name = "David 1", Age = 29 },
                new Employee() { Id = 2, Name = "David 2", Age = 30 },
                new Employee() { Id = 3, Name = "David 3", Age = 31 },
            };
            //var employeeOne = new Employee();
            //employeeOne.Id = 1;
            //employeeOne.Name = "David";
            //employeeOne.Id = 30;
            //employeeList.Add(employeeOne);
            //employeeList.Add(new Employee() { Id = 2, Name = "Sam", Age = 29 });

        }

        //Id=1,Name="David 1"
        //id=1, Name ="Sam 1"
        public string this[int id]
        {
            get 
            {
                return employeeList.FirstOrDefault(e => e.Id == id).Name;
                //return employeeList.Where().FirstOrDefault().Name;
                //IEnumerable
                //IQueuerable
            }
            set
            {
                employeeList.FirstOrDefault(e => e.Id == id).Name = value;
            }
        }

        //Name="David 1",Age=29
        public int this[string name]
        {
            get
            {
                return employeeList.FirstOrDefault(e => e.Name.ToLower() == name.ToLower()).Age;
                //return employeeList.Where().FirstOrDefault().Name;
                //IEnumerable
                //IQueuerable
            }
            set
            {
                employeeList.FirstOrDefault(e => e.Name.ToLower() == name.ToLower()).Age = value;
            }
        }
        static void Main()
        {
            var company = new Company();
            string intialName = company[1];//Get Accessor
            Console.WriteLine(intialName);
            company[1] = "Sam 1";//Set Accessor
            string changedName = company[1];//Get Accessor
            Console.WriteLine(changedName);
            
        }
    }
}
