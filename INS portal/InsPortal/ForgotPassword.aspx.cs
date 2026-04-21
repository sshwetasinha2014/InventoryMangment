using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Drawing;

public partial class ForgotPassword : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

    protected void btnSendLink_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();

        if (string.IsNullOrEmpty(email))
        {
            lblMsg.Text = "Please enter email!";
            lblMsg.ForeColor = Color.Red;
            return;
        }

        string token = Guid.NewGuid().ToString();

        using (SqlConnection con = new SqlConnection(conStr))
        {
            string query = "UPDATE Organization SET ResetToken=@Token WHERE Email=@Email";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Token", token);
            cmd.Parameters.AddWithValue("@Email", email);

            con.Open();
            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                SendEmail(email, token);

                lblMsg.ForeColor = Color.Green;
                lblMsg.Text = "NexgenYIA has sent a password reset link to your email. Please check your inbox.";
                txtEmail.Text = "";
                //Response.Redirect("login.aspx");
            }
            else
            {
                lblMsg.ForeColor = Color.Red;
                lblMsg.Text = "Email not found!";
            }
        }
    }

    private void SendEmail(string toEmail, string token)
    {
       // string link = "http://localhost:41695/SetPassword.aspx?token=" + token;
        string link = "http://nextgenya-001-site1.ktempurl.com/SetPassword.aspx?token=" + token;

        MailMessage msg = new MailMessage();
        msg.From = new MailAddress("sshwetasinha2014@gmail.com", "Nextgenya"); // ✅ same email
        msg.To.Add(toEmail);
        msg.Subject = "Reset Your Password";

        msg.Body = "Hello,\n\nClick below link to reset your password:\n\n" + link;

        msg.IsBodyHtml = false;

        SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
        smtp.Credentials = new NetworkCredential("sshwetasinha2014@gmail.com", "cifj zwhu fpmn spst");
        smtp.EnableSsl = true;

        smtp.Send(msg);
    }
}