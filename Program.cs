using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assesment_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of students: ");

            int numStudents = Convert.ToInt32(Console.ReadLine());

            StudentInfo[] students = new StudentInfo[numStudents];

            for (int i = 0; i < numStudents; i++)

            {

                students[i] = new StudentInfo();

                Console.WriteLine($"\nEnter details for Student {i + 1}:");

                Console.Write("Enter Student Name: ");

                students[i].Name = Console.ReadLine();

                for (int j = 0; j < 3; j++)

                {

                    Console.Write($"Enter marks for Subject {j + 1}: ");

                    students[i].SubjectMarks[j] = Convert.ToInt32(Console.ReadLine());

                }

            }

            Console.WriteLine("\n***********STUDENT REPORTS**********");

            for (int i = 0; i < numStudents; i++)

            {

                students[i].DisplayResult();

            }

        }
    
