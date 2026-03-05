using DataAccess.Models.Shared.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Services.EmailSender
{
    public class EmailSender : IEmailSender
    {
        public async Task SendEmailAsync(Email email)
        {
            //waqb oxne ojax ywxp
            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential("hussein.mahmoud.fouad98@gmail.com", "waqboxneojaxywxp")
            };


            //client.Send("hussein.mahmoud.fouad98@gmail.com", email.To, email.Subject, email.Body);

            var mailMessage = new MailMessage(
                "hussein.mahmoud.fouad98@gmail.com",
                email.To,
                email.Subject,
                email.Body
                );

            await client.SendMailAsync(mailMessage);

        }

    
    }
}
