namespace Project01
{
    internal abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public double Mark { get; set; }
        public Answer[] AnswerList { get; set; } = [];
        public Answer? RightAnswer { get; set; }

        protected Question(string header, string body, double mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        public virtual bool TryParseAnswer(string input, out int answerId)
        {
            return int.TryParse(input.Trim(), out answerId)
                   && answerId >= 1
                   && answerId <= AnswerList.Length;
        }

        public override string ToString()
        {
            return $"{Header}\tMark: {Mark}\n{Body}";
        }
    }
}
