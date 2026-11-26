namespace Project01
{
    internal abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }
        public Subject ExamSubject { get; set; }

        protected Exam(int time, int numberOfQuestions, Subject examSubject)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Questions = new Question[numberOfQuestions];
            ExamSubject = examSubject;
        }

        public abstract void ShowExam();

        protected int AskQuestion(Question question)
        {
            Console.WriteLine(question);

            foreach (Answer answer in question.AnswerList)
            {
                Console.WriteLine(answer);
            }

            int answerId;
            Console.Write("Your answer: ");
            while (!question.TryParseAnswer(Console.ReadLine() ?? "", out answerId))
            {
                Console.Write("Invalid, try again: ");
            }

            return answerId;
        }

        public override string ToString()
        {
            return $"{ExamSubject.SubjectName} Exam\tTime: {Time} min\tQuestions: {NumberOfQuestions}\n";
        }
    }
}
