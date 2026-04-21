using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Web.UI;


public partial class RegisterOrganization : System.Web.UI.Page
{
    string conStr = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        try
        {
            // Generate token
            string token = Guid.NewGuid().ToString();

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("Organization_Auth", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Action", "REGISTER");
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@UserId", txtUserId.Text.Trim());
                cmd.Parameters.AddWithValue("@Token", token);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            // Send Email with token
            //string link = "http://localhost:41695/SetPassword.aspx?token=" + token;
            string link = "http://nextgenya-001-site1.ktempurl.com/SetPassword.aspx?token=" + token;
            SendEmail(txtEmail.Text.Trim(), link);

            lblMsg.ForeColor = System.Drawing.Color.Green;
            lblMsg.Text = "Registration successful!NexgenYIA has sent a password setup link to your email. Please check your inbox to set your password.";
            txtName.Text = "";
            txtEmail.Text = "";
            txtUserId.Text = "";
        }
        catch (Exception ex)
        {
            lblMsg.ForeColor = System.Drawing.Color.Red;
            lblMsg.Text = ex.Message;
        }
    }

    // Email sender
    // Make sure this method is inside the 'public partial class' block
    public void SendEmail(string toEmail, string link)
    {
        try
        {
            // 1. Setup the Message
            using (MailMessage msg = new MailMessage())
            {
                //msg.From = new MailAddress("sshwetasinha2014@gmail.com", "Maa Durga Water Plant");
                msg.From = new MailAddress(toEmail, "Nextgenya");
                msg.To.Add(toEmail);
                msg.Subject = "Set Your Password";

                // We use @ to allow multiple lines and $ to insert the link variable
                msg.Body = string.Format(@"
<html>
<body style='font-family: Arial, sans-serif;'>
    <h2>Hello,</h2>
    <p>Click the button below to set your password for your account:</p>
    <p>
        <a href='{0}' style='padding: 10px 20px; background-color: #4CAF50; color: white; text-decoration: none; border-radius: 5px;'>
            Set Password
        </a>
    </p>
    <p>If the button doesn't work, copy and paste this link:</p>
    <p>{0}</p>
    <br/>
    <hr/>
    <p>Regards,<br/><strong>Nextgenya</strong></p>
</body>
</html>", link);

                msg.IsBodyHtml = true;

                // 2. Configure SMTP Client
                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(
                        "sshwetasinha2014@gmail.com",
                        "cifj zwhu fpmn spst" // Use your 16-character App Password here
                    );
                    smtp.EnableSsl = true;

                    // 3. Send
                    smtp.Send(msg);
                }
            }

            // Success feedback
            lblMsg.ForeColor = Color.Green;
            lblMsg.Text = "Email sent successfully to " + toEmail;
        }
        catch (Exception ex)
        {
            // Error feedback
            lblMsg.ForeColor = Color.Red;
            lblMsg.Text = "Error: " + ex.Message;

            // If there is an InnerException, show that too (helps with debugging)
            if (ex.InnerException != null)
            {
                lblMsg.Text += " | Details: " + ex.InnerException.Message;
            }
        }
    }
}