namespace Project01
{
    internal class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions, Subject examSubject)
            : base(time, numberOfQuestions, examSubject)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine(this);

            double grade = 0;
            double total = 0;
            int[] userAnswers = new int[Questions.Length];

            // student answer
            for (int i = 0; i < Questions.Length; i++)
            {
                userAnswers[i] = AskQuestion(Questions[i]);

                total += Questions[i].Mark;
                if (userAnswers[i] == Questions[i].RightAnswer?.AnswerId)
                {
                    grade += Questions[i].Mark;
                }
            }

            // print grade after finishing all Questions
            Console.Clear();
            Console.WriteLine($"{ExamSubject.SubjectName} Exam Result\n");
            for (int i = 0; i < Questions.Length; i++)
            {
                Console.WriteLine($"Q{i + 1}: {Questions[i].Body}");
                Console.WriteLine($"Your answer: {Questions[i].AnswerList[userAnswers[i] - 1]}");
                Console.WriteLine();
            }

            Console.WriteLine($"Your Grade is {grade} from {total}");
        }
    }
}
