using Demo.DataAccess.Models.Shared;
using System.Net;
using System.Net.Mail;


namespace Demo.BusinessLogic.Services.EmailSender
{
    public class EmailSender : IEmailSender
    {
        public void SendEmail(Email email)
        {
            //Protocol ==> ftp , http
            //Email ==> protocol ==> smtp
            //Send email ==> Noon@gmail.com , Noon@yahoo.com , Noon@outlook.com
            var client = new SmtpClient("smtp.gmail.com", 587);//SSL , TLS [Enable SSL/ TLS]
            client.EnableSsl = true;
            //Sender , reciver
            //username [Email Sender], password [Sender]
            //Gmail  MariamShindyRoute@gmail.com ==> Application password
            client.Credentials = new NetworkCredential("MariamShindyRoute@gmail.com", "auzooxcygjgcxauf");
            client.Send("MariamShindyRoute@gmail.com", email.To, email.Subject, email.Body);



        }
    }
}
