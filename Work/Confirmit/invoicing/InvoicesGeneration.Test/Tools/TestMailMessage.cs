namespace InvoicesGeneration.Test.Tools
{
    public class TestMailMessage
    {
        public string To { get; set; }
        public string From { get; set; }

        public string Subject { get; set; }
        public string Body { get; set; }

        public string AttachName { get; set; }
        public int AttachCount { get; set; }

        public TestMailMessage(string from, string to, string subject, string body, string attachName, int count)
        {
            To = to;
            From = from;
            Subject = subject;
            Body = body;
            AttachName = attachName;
            AttachCount = count;
        }
    }
}
