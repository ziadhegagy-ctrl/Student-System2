using System;
using System.Collections.Generic;
using static StudentProject.Course;
namespace StudentProject
{
    internal class stuffScreen
    {
        enum enOptions { AddStudentScreen = 1 , Main=2}


        //-------------------------ADD Student---------------------------------
        static Student _StudentInfo()
        {
            Student Student = new Student();
            Student.StudentID = ValidationInput.ReadIntNumber("Enter Student ID         : ");

            while (Student.Find(Student.StudentID) != null)
            {
                Student.StudentID = ValidationInput.ReadIntNumber($"\n ID : {Student.StudentID} Already Exists  Enter Anthour ID: ");
            }
            Student.Name = ValidationInput.ReadNonEmptyString("\nEnter Student Name       : ");
            Student.Department = ValidationInput.ReadNonEmptyString("\nEnter Student Department : ");

            return Student;
        }
        static void _AddStudent()
        {
            char Answer;
            Student student;
            do
            {
                student = _StudentInfo();
                if (student.AddOneStudentInfoToFile())
                {
                    Console.WriteLine($"\nStudent [ {student.Name} ] Added Successfully");
                }
                else
                {
                    Console.WriteLine($"\nStudent [ {student.Name} ] Not Added Successfully");
                }

                Console.Write("\nDo You Want Add another Student (Y,N): ");
                Answer = char.Parse(Console.ReadLine());
            } while (Answer == 'Y' || Answer == 'y');
        }
        static void ShowAddStudentScreen()
        {
            Console.WriteLine("___________________________ Add Student Screen ___________________________\n");
            _AddStudent();
        }
        //---------------------------------------------------------------------



        //----------------------Screen Methods----------------------
        static void _GoBack()
        {
            Console.Write("\nTo Go Back Step , Press Any Key: ");
            Console.ReadKey();
            StaffOptionScreen();
        }
        static void _PeformOption(enOptions option)
        {
            if (option == enOptions.AddStudentScreen)
            {
                Console.Clear();
                ShowAddStudentScreen();
                _GoBack();
            }
            else if(option == enOptions.Main)
            {
                Console.Clear();
                MainMenuScreen.ShowMainMenuScreen();

            }

        }
        static public void StaffOptionScreen()
        {
            Console.Clear();
            Console.WriteLine("___________________________ Staff Option Screen ___________________________\n");

            Console.WriteLine("\t [1]. Add Student Screen.");
            Console.WriteLine("\t [2]. Main Manue.");
            Console.WriteLine("______________________________________________________________________________\n");
            int OP = ValidationInput.ReadIntNumberBetween(1, 2, "Enter Option ");
            _PeformOption((enOptions)OP);
        }

        //--------------------------------------------------
    }

}
