using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace G_NET_7_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : 
            #region Q1:
            //Q1: Difference between class and struct
            //The main difference between a class and a struct in C# is how they are stored and passed.
            //A class is a reference type, which means when you assign it to another variable, both variables refer to the same object in memory.
            //Any change made using one variable affects the other.
            //A struct is a value type, which means when you assign it to another variable, a copy is created.Changes to one variable do not affect the other.
            #endregion

            #region Q2
            // Q2: Difference between public and private
            //In C#, access modifiers control the visibility of members.
            //The public modifier means that the member can be accessed from anywhere in the program, even from other classes.
            //The private modifier means that the member can only be accessed داخل نفس الكلاس(within the same class), and cannot be accessed directly from outside.
            //We usually use private to protect data and control access through methods(encapsulation).

            //Example:

            //    class Student
            //{
            //    public string Name;
            //    private int grade;

            //    public void SetGrade(int g)
            //    {
            //        grade = g;
            //    }

            //    public int GetGrade()
            //    {
            //        return grade;
            //    }
            //}
            #endregion

            #region Q3:
            //// Q3: Steps to create and use a Class Library in Visual Studio
            //1- Open Visual Studio
            //2- Click on Create New Project
            //3- Choose Class Library(.NET)
            //4- Enter project name and create it
            //5- Add your classes inside the project
            //6- Build the project(Build → Build Solution)
            #endregion

            #region Q4:
            //Q4: What is a Class Library and why do we use it ?
            //A class library is a project that contains reusable classes and methods without a Main method.
            //We use class libraries to:
            //- Reuse code across multiple projects
            //- Organize code better
            //- Separate business logic from the main application
            //- Make maintenance easier
            #endregion
            #endregion
        }
    }
}
