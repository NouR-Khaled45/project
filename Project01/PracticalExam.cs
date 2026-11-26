namespace Project01
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions, Subject examSubject)
            : base(time, numberOfQuestions, examSubject)
        {
        }

        public override void ShowExam()
        {
            // exam data
            Console.WriteLine(this);

            // student answers
            for (int i = 0; i < Questions.Length; i++)
            {
                AskQuestion(Questions[i]);
            }

            // right answers
            Console.Clear();
            Console.WriteLine($"{ExamSubject.SubjectName} Exam - Right Answers\n");
            for (int i = 0; i < Questions.Length; i++)
            {
                Console.WriteLine($"Q{i + 1}: {Questions[i].Body}");
                Console.WriteLine($"Right answer: {Questions[i].RightAnswer}");
                Console.WriteLine();
            }
        }
    }
}
