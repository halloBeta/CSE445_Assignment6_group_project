using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Xml.Linq;
using PasswordHashLibrary;


namespace ClubSearchWeb
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private bool ValidateUser(string filePath, string username, string hashedPassword)
        {
            if (!System.IO.File.Exists(filePath))
            {
                return false;
            }

            XDocument document = XDocument.Load(filePath);

            return document.Descendants()
                .Where(element => element.Name.LocalName == "Member" ||
                                  element.Name.LocalName == "Staff")
                .Any(account =>
                    string.Equals(
                        (string)account.Element("Username"),
                        username,
                        StringComparison.OrdinalIgnoreCase)
                    &&
                    (string)account.Element("Password") == hashedPassword);
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter both a username and password.";
                return;
            }

            string hashedPassword = PasswordHasher.HashPassword(password);

            string memberFile = Server.MapPath("~/App_Data/Member.xml");
            string staffFile = Server.MapPath("~/App_Data/Staff.xml");

            bool isMember = ValidateUser(memberFile, username, hashedPassword);
            bool isStaff = ValidateUser(staffFile, username, hashedPassword);

            if (isStaff)
            {
                FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                    1,
                    username,
                    DateTime.Now,
                    DateTime.Now.AddMinutes(30),
                    false,
                    "Staff"
                );

                string encryptedTicket = FormsAuthentication.Encrypt(ticket);

                HttpCookie authCookie = new HttpCookie(
                    FormsAuthentication.FormsCookieName,
                    encryptedTicket
                );

                Response.Cookies.Add(authCookie);
                Session["Role"] = "Staff";

                Response.Redirect("~/Staff/Staff.aspx");
            }
            else if (isMember)
            {
                FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                    1,
                    username,
                    DateTime.Now,
                    DateTime.Now.AddMinutes(30),
                    false,
                    "Member"
                );

                string encryptedTicket = FormsAuthentication.Encrypt(ticket);

                HttpCookie authCookie = new HttpCookie(
                    FormsAuthentication.FormsCookieName,
                    encryptedTicket
                );

                Response.Cookies.Add(authCookie);
                Session["Role"] = "Member";

                Response.Redirect("~/Member/Member.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid username or password.";
            }
        }
    }
}