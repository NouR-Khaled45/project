namespace Project01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject s1 = new Subject(5, "C#");
            s1.CreateExam();

            Console.Clear();

            Console.Write("Start exam? (y/n): ");
            string answer = Console.ReadLine() ?? "";

            if (answer.Trim().ToLower() == "y")
            {
                s1.SubjectExam?.ShowExam();
            }
        }
    }
}
