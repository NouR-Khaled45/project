namespace Project01
{
    internal class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string body, double mark)
            : base("True | False Question", body, mark)
        {
            AnswerList = new Answer[]
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };
        }

        public override bool TryParseAnswer(string input, out int answerId)
        {
            string value = input.Trim().ToLower();

            if (value == "t" || value == "true")
            {
                answerId = 1;
                return true;
            }
            if (value == "f" || value == "false")
            {
                answerId = 2;
                return true;
            }

            return base.TryParseAnswer(input, out answerId);
        }
    }
}
