namespace Project01
{
    internal class MCQQuestion : Question
    {
        public MCQQuestion(string body, double mark)
            : base("MCQ Question", body, mark)
        {
            AnswerList = new Answer[4];
        }
    }
}
