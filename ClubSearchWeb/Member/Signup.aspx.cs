
using System;
using System.IO;
using System.Web.UI;
using System.Xml.Linq;
using PasswordHashLibrary;

namespace ClubSearchWeb
{
    public partial class Signup : Page
    {
        // Prevent two users from changing the XML at once
        private static readonly object fileLock = new object();

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            // Get the information from the signup form
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string enteredCode = txtCaptchaCode.Text.Trim();

            // Get the correct captcha code
            string captchaCode = Session["CaptchaCode"] as string;

            // Clear the old captcha and load a new one
            Session.Remove("CaptchaCode");
            imgCaptcha.ImageUrl = "~/Member/Signup_Captcha.ashx?refresh="
                + Guid.NewGuid().ToString("N");

            // Check the captcha
            if (string.IsNullOrEmpty(captchaCode) ||
                !string.Equals(enteredCode, captchaCode,
                StringComparison.OrdinalIgnoreCase))
            {
                lblMessage.Text = "Incorrect captcha code.";
                return;
            }

            // Check the username length
            if (username.Length < 3 || username.Length > 30)
            {
                lblMessage.Text = "Username must be 3 to 30 characters.";
                return;
            }

            // Check the username characters
            foreach (char c in username)
            {
                if (!char.IsLetterOrDigit(c) && c != '_')
                {
                    lblMessage.Text = "Username can only contain letters, numbers, and underscores.";
                    return;
                }
            }

            // Check the password length
            if (password.Length < 8)
            {
                lblMessage.Text = "Password must be at least 8 characters.";
                return;
            }

            // Check if the passwords match
            if (password != confirmPassword)
            {
                lblMessage.Text = "Passwords do not match.";
                return;
            }

            // Find the XML files
            string memberPath = Server.MapPath("~/App_Data/Member.xml");
            string staffPath = Server.MapPath("~/App_Data/Staff.xml");

            try
            {
                lock (fileLock)
                {
                    // Load the member file
                    XDocument memberDoc;

                    if (File.Exists(memberPath))
                    {
                        memberDoc = XDocument.Load(memberPath);
                    }
                    else
                    {
                        memberDoc = new XDocument(new XElement("Members"));
                    }

                    XElement members = memberDoc.Element("Members");

                    if (members == null)
                    {
                        lblMessage.Text = "Member file is not formatted correctly.";
                        return;
                    }

                    // Check if the member username already exists
                    foreach (XElement member in members.Elements("Member"))
                    {
                        string savedUsername = (string)member.Element("Username");

                        if (string.Equals(savedUsername, username,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            lblMessage.Text = "Username already exists.";
                            return;
                        }
                    }

                    // Check if a staff member has the same username
                    if (File.Exists(staffPath))
                    {
                        XDocument staffDoc = XDocument.Load(staffPath);

                        foreach (XElement staff in staffDoc.Descendants("Staff"))
                        {
                            string staffUsername = (string)staff.Element("Username");

                            if (string.Equals(staffUsername, username,
                                StringComparison.OrdinalIgnoreCase))
                            {
                                lblMessage.Text = "Username already exists.";
                                return;
                            }
                        }
                    }

                    // Hash the password using our team's library
                    string hashedPassword = PasswordHasher.HashPassword(password);

                    // Create a new member
                    XElement newMember = new XElement("Member",
                        new XElement("Username", username),
                        new XElement("Password", hashedPassword)
                    );

                    // Add the member and save the file
                    members.Add(newMember);
                    memberDoc.Save(memberPath);
                }

                // Show a successful signup message
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Account created successfully. You can now log in.";
            }
            catch (Exception)
            {
                lblMessage.Text = "Unable to create the member account.";
            }
        }
    }
}

