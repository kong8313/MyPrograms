using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class Person : PersonInfo
    {
        public string PwdHashTxt;
        public string PwdSaltTxt;
        public DateTime PwdSetDate;
        public bool IsLocked;
    }
}
