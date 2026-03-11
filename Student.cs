using System;

class Student
{
    string studentName;
    string rollNumber;
    int[] marks = new int[5];

    // Constructor
    public Student(string name, string roll, int[] m)
    {
        studentName = name;
        rollNumber = roll;
        marks = m;
    }

    // Method to calculate average
    public double CalculateAverage()
    {
        int sum = 0;
        for (int i = 0; i < marks.Length; i++)
        {
            sum += marks[i];
        }
        return sum / 5.0;
    }

    // Method to calculate grade
    public string CalculateGrade()
    {
        double avg = CalculateAverage();

        if (avg >= 90 && avg <= 100)
            return "A+";
        else if (avg >= 80)
            return "A";
        else if (avg >= 70)
            return "B";
        else if (avg >= 60)
            return "C";
        else if (avg >= 50)
            return "D";
        else
            return "Fail";
    }

    // Method to print report
    public void PrintReport()
    {
        Console.WriteLine("Student Name: " + studentName);
        Console.WriteLine("Roll Number: " + rollNumber);

        Console.WriteLine("Marks:");
        for (int i = 0; i < marks.Length; i++)
        {
            Console.WriteLine("Subject " + (i + 1) + ": " + marks[i]);
        }

        Console.WriteLine("Average Marks: " + CalculateAverage());
        Console.WriteLine("Grade: " + CalculateGrade());
    }
}

class Program
{
    static void Main()
    {
        int[] marks = { 85, 90, 78, 88, 92 };

        Student s1 = new Student("Shiva", "101", marks);
        s1.PrintReport();
    }
}
