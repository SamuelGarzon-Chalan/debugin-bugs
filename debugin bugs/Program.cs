
class program
{
    static void Main(string[] args)
    {
        List<StudentData> DATA = new List<StudentData>()
        {
            new StudentData("alice", new List<int> { 90, 80, 70 }),
            new StudentData("bob", new List<int> { 60, 75, 85 }),
            new StudentData("charlie", new List<int> { 100, 90, 95 }),
            new StudentData("daisy", new List<int> { 50, 40, 30 })
        };

        PrintStudentReport(DATA);
    }

    static void PrintStudentReport(List<StudentData> students)
    {
        Console.WriteLine("Averague: " + Calculate(students));
        Console.WriteLine("Top students : " + TopStudent(students).Name);
        Console.WriteLine("STUDENTS PASS: " + howManyPass(students));

        Console.WriteLine("\ninfo:");
        foreach (var student in students)
        {
            Console.WriteLine(student.Name + " -> " + student.Average() + " (" + Grade(student.Average()) + ")");
        }
    }

    static double Calculate(List<StudentData> students)
    {
        double totalAverage = 0;//here was a mistake where i was using int and it was rounding down the total average to 0 when the total average was less than the count of students, changing it to double fixed it

        foreach (var student in students)
        {
            totalAverage += student.Average();//here was a (int) that forced the average to be an integer and it was rounding down the average to 0 when the average was less than 1, changing it to double fixed it
        }

        return totalAverage / students.Count; 
    }

    static StudentData TopStudent(List<StudentData> students)
    {
        StudentData topTier = students[0];

        foreach (var student in students)
        {
            if (student.Average() > topTier.Average())//here was a ;  
            {
                topTier = student; //here was a mistake where i was using topTier = student.Name and it was trying to assign a string to a StudentData variable, changing it to topTier = student fixed it
            }
        }

        return topTier;
    }

    static int howManyPass(List<StudentData>  list)
    {
        int passinCount = 0;

        foreach (var student in list)
        {
            if (PassClass(student.Average()))
            {
                passinCount++;
            }
        }

        return passinCount;
    }

    static bool PassClass(double average)
    {
        if (average >= 60) //here was a mistake where i was using > instead of >= and it was not counting students with an average of exactly 60 as passing, changing it to >= fixed it
        {
            return true;
        }

        return false;
    }

    static string Grade(double grades)
    {
        if (grades >= 90) return "A";
        if (grades >= 80) return "B";
        if (grades >= 70) return "C";
        if (grades >= 60) return "D";
        return "F";
    }
}

class StudentData
{
    public string Name;
    public List<int> Scores;

    public StudentData(string name, List<int> scores)
    {
        Name = name;
       Scores= scores;
    }

    public double Average()
    {
        double total = 0;//here was a mistake where i was using int and it was rounding down the average to 0 when the total was less than the count of scores, changing it to double fixed it

        for (int i = 0; i < Scores.Count ; i++) //here was a mistake where i was using Scores.Count - 1 and it was not including the last score in the average, changing it to Scores.Count fixed it
        {
            total += Scores[i];
        }

        return total / Scores.Count; 
    }
}