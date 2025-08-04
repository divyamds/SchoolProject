using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Utilities
{
    public class EmailSender:IEmailSender
    {
        public Task sendEmailAsync(string email,string subject,string htmlMessage)
        {
            return Task.CompletedTask;
        }
    }
}
