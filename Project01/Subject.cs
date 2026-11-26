namespace Project01
{
    internal class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam? SubjectExam { get; set; }

        public Subject(int subjectId, string subjectName)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;
        }

        public void CreateExam()
        {
            // subject name
            Console.WriteLine($"Create Exam for: {SubjectName}");

            // Exam Data
            int examType = ReadNumber("Enter Exam type (1: Final, 2: Practical): ", 1, 2);
            int time = ReadNumber("Enter Exam time in minutes: ", 1);
            int numberOfQuestions = ReadNumber("Enter Number of questions: ", 1);

            // this: related exam & subject
            if (examType == 1)
            {
                SubjectExam = new FinalExam(time, numberOfQuestions, this);
            }
            else
            {
                SubjectExam = new PracticalExam(time, numberOfQuestions, this);
            }

            // questions
            for (int i = 0; i < numberOfQuestions; i++)
            {
                Console.Clear();
                Console.WriteLine($"{SubjectName} - Question {i + 1}");

                // Practical = MCQ only
                int questionType = 2;   // MCQ
                if (examType == 1)
                {
                    questionType = ReadNumber("Type (1: True/False, 2: MCQ): ", 1, 2);
                }

                string body = ReadText("Enter Body Of Question: ");
                int mark = ReadNumber("Mark: ", 1);

                // question Type
                Question question;
                if (questionType == 1)
                {
                    question = new TrueFalseQuestion(body, mark);
                }
                else
                {
                    question = new MCQQuestion(body, mark);

                    // MCQ choices
                    for (int j = 0; j < question.AnswerList.Length; j++)
                    {
                        string text = ReadText($"Choice {j + 1}: ");

                        // if duplicate, ask again
                        while (ChoiceExists(question.AnswerList, text))
                        {
                            text = ReadText("Already exists, try again: ");
                        }
                        question.AnswerList[j] = new Answer(j + 1, text);
                    }
                }

                // the right answer
                Console.WriteLine("Choices:");
                foreach (Answer answer in question.AnswerList)
                {
                    Console.WriteLine(answer);
                }

                // number or T/F
                int rightId;
                Console.Write("Please Right answer number: ");
                while (!question.TryParseAnswer(Console.ReadLine() ?? "", out rightId))
                {
                    Console.Write("Invalid, try again: ");
                }

                // save the question
                question.RightAnswer = question.AnswerList[rightId - 1];
                SubjectExam.Questions[i] = question;
            }
        }

        // read a number between min and max
        private static int ReadNumber(string message, int min, int max = int.MaxValue)
        {
            int number;
            Console.Write(message);
            while (!int.TryParse(Console.ReadLine(), out number)
                   || number < min
                   || number > max)
            {
                Console.Write("Invalid, try again: ");
            }
            return number;
        }

        // read text (not empty)
        private static string ReadText(string message)
        {
            Console.Write(message);
            string text = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(text))
            {
                Console.Write("Can't be empty, try again: ");
                text = Console.ReadLine() ?? "";
            }
            return text;
        }

        // true if the choice already exists
        private static bool ChoiceExists(Answer[] answers, string text)
        {
            foreach (Answer answer in answers)
            {
                if (answer != null && answer.AnswerText == text)
                {
                    return true;
                }
            }
            return false;
        }

        public override string ToString()
        {
            return $"{SubjectId}. {SubjectName}";
        }
    }
}
