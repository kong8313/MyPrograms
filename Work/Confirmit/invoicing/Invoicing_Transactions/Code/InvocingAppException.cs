using System;

namespace InvoicingTransactions.Code
{
    public class ColumnNotFoundException : InvocingAppException
    {
        public ColumnNotFoundException(string message) : base(message)
        {
        }
    }

    public class InvocingAppException : Exception
    {
        public InvocingAppException(string message, params object[] parameters) : base(string.Format(message, parameters))
        {
        }

        public InvocingAppException(string message, Exception inner, params object[] parameters) : base(string.Format(message, parameters), inner)
        {
        }
    }
}
