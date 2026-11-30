
using System;
using System.IO;
using System.Web.UI;
using System.Xml.Linq;
using PasswordHashLibrary;
/// Handles password changes, verifying the current password and updating the Member.xml file with the new hashed password.
namespace ClubSearchWeb
{
    public partial class ChangePassword : Page
    {
        // Check if the user is logged in as a member
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated ||
                (string)Session["Role"] != "Member")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            // Get the passwords entered by the user
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmNewPassword.Text;

            // Check the new password length
            if (newPassword.Length < 8)
            {
                lblMessage.Text = "Password must be at least 8 characters.";
                return;
            }

            // Make sure the new passwords match
            if (newPassword != confirmPassword)
            {
                lblMessage.Text = "New passwords do not match.";
                return;
            }

            // Find the member XML file
            string filePath = Server.MapPath("~/App_Data/Member.xml");

            if (!File.Exists(filePath))
            {
                lblMessage.Text = "Member file was not found.";
                return;
            }

            try
            {
                // Load the existing member accounts
                XDocument doc = XDocument.Load(filePath);

                // Get the logged in member's username
                string username = User.Identity.Name;

                // Hash the current password
                string hashedCurrent = PasswordHasher.HashPassword(currentPassword);

                // Find the correct member account
                foreach (XElement member in doc.Descendants("Member"))
                {
                    string savedUsername = (string)member.Element("Username");
                    string savedPassword = (string)member.Element("Password");

                    if (string.Equals(savedUsername, username,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        // Check the current password
                        if (savedPassword != hashedCurrent)
                        {
                            lblMessage.Text = "Current password is incorrect.";
                            return;
                        }

                        // Hash and save the new password
                        string hashedNew = PasswordHasher.HashPassword(newPassword);

                        member.Element("Password").Value = hashedNew;

                        // Update Member.xml
                        doc.Save(filePath);

                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "Password changed successfully.";
                        return;
                    }
                }

                lblMessage.Text = "Member account was not found.";
            }
            catch (Exception)
            {
                lblMessage.Text = "Unable to change password.";
            }
        }
    }
}
