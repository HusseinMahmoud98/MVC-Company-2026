using DataAccess.Models.Shared.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Services.EmailSender
{
    public interface IEmailSender
    {
        Task SendEmailAsync(Email email);
    }
}
