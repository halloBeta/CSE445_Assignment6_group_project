<%@ WebHandler Language="C#" Class="Captcha" %>

using System;
using System.Drawing;
using System.Web;
using System.Security.Cryptography;
using System.Web.SessionState;

public class Captcha : IHttpHandler, IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        // This is generating random captcha codes
        string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        byte [] random = new byte[6];

        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(random);
        }

        string code = "";

        foreach (byte b in random)
        {
            code += characters[b % characters.Length];
        }

        // saving the code in session to validate later
        context.Session["CaptchaCode"] = code;

        //create the captcha image
        using (Bitmap bitmap = new Bitmap(200, 50))
        using (Graphics g = Graphics.FromImage(bitmap))
        {
            g.Clear(Color.White);

            using (Pen pen = new Pen(Color.Black))
            {
                // creating lines for the captcha image
                g.DrawLine(pen, 0, 15, 200, 45);
                g.DrawLine(pen, 0, 45, 200, 15);
            }
            
            // creating the code onto the image
            g.DrawString(code, new Font("Arial", 20), Brushes.Black, 15, 10);

            // Responding with the image
            context.Response.ContentType = "image/png";

            // Prevent the browser from saving an old captcha image in cache
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNostore();

            // send the image to the response
         
            bitmap.Save(context.Response.OutputStream, System.Drawing.Imaging.ImageFormat.Png);
        }
    }

    // Each request uses a new instance of the handler 
    public bool IsReusable
    {
        get { return false; }
    }
}