using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using UnityEngine;

public class Feedback : Window
{
    [SerializeField] TMP_InputField inputField;

    public void OnSend()
    {
        if(inputField.text == "")
        {
            InfoPopUpManager.Instance.ShowInfo("Please write a feedback before sending");
            return;
        }

        SendFeedbackMail(inputField.text);

        InfoPopUpManager.Instance.ShowInfo("Thank you for your feedback");
        GRating.FinishedRating();
        Deactivate();
    }

    void SendFeedbackMail(string review)
    {
        string senderEmail = "support@pewpixel.com";
        string receiverEmail = "support@pewpixel.com";
        string senderPassword = "K107qqQgYFO52Qv5!&E%%ooPC!d&bR2gf8b";
        string smtpHost = "smtp.ionos.de";

        MailMessage mail = new MailMessage();

        mail.From = new MailAddress(senderEmail);
        mail.To.Add(receiverEmail);
        mail.Subject = "In-App-Feedback";
        mail.Body = review;

        SmtpClient smtpServer = new SmtpClient(smtpHost);
        smtpServer.Port = 587;
        smtpServer.Credentials = new NetworkCredential(senderEmail, senderPassword) as ICredentialsByHost;
        smtpServer.EnableSsl = true;
        smtpServer.Timeout = 10000;

        ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) {
            return true;
        };

        try
        {
            smtpServer.Send(mail);
        }

        catch (SmtpException error)
        {
            GLog.LogError(error.StatusCode.ToString());
            GLog.LogError(error.Message);
        }
    }
}