using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace Book.Service.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink, string userName)
    {
        try
        {
            var emailMessage = new MimeMessage();
            
            // Sender
            emailMessage.From.Add(new MailboxAddress(
                _configuration["EmailSettings:SenderName"],
                _configuration["EmailSettings:SenderEmail"]
            ));
            
            // Recipient
            emailMessage.To.Add(new MailboxAddress(userName, toEmail));
            
            // Subject
            emailMessage.Subject = "Password Reset Request";

            // Email content
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                    <!DOCTYPE html>
                    <html lang='en'>
                    <head>
                        <meta charset='UTF-8'>
                        <style>
                            body {{ font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px; }}
                            .container {{ background-color: #ffffff; padding: 30px; border-radius: 10px; max-width: 600px; margin: 0 auto; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
                            .header {{ text-align: center; color: #333; margin-bottom: 30px; }}
                            .content {{ color: #555; line-height: 1.6; }}
                            .button {{ display: inline-block; padding: 15px 30px; background-color: #007bff; color: #ffffff; text-decoration: none; border-radius: 5px; margin: 20px 0; }}
                            .button:hover {{ background-color: #0056b3; }}
                            .footer {{ text-align: center; color: #888; font-size: 12px; margin-top: 30px; padding-top: 20px; border-top: 1px solid #eee; }}
                            .warning {{ background-color: #fff3cd; padding: 15px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #ffc107; }}
                        </style>
                    </head>
                    <body>
                        <div class='container'>
                            <div class='header'>
                                <h1>🔐 Password Reset</h1>
                            </div>
                            
                            <div class='content'>
                                <p>Hello <strong>{userName}</strong>,</p>
                                
                                <p>We received a request to reset the password for your account.</p>
                                
                                <p>To proceed, please click the button below:</p>
                                
                                <div style='text-align: center;'>
                                    <a href='{resetLink}' class='button'>Reset Password</a>
                                </div>
                                
                                <p>Or you can copy and paste the following link into your browser:</p>
                                <p style='background-color: #f8f9fa; padding: 10px; border-radius: 5px; word-break: break-all;'>
                                    {resetLink}
                                </p>
                                
                                <div class='warning'>
                                    <strong>⚠️ Important Notice:</strong>
                                    <ul>
                                        <li>This link is valid for <strong>1 hour</strong> only</li>
                                        <li>If you did not request a password reset, please ignore this message</li>
                                        <li>Do not share this link with anyone</li>
                                    </ul>
                                </div>
                            </div>
                            
                            <div class='footer'>
                                <p>© {DateTime.Now.Year} Wiket. All rights reserved.</p>
                                <p>This is an automated message, please do not reply.</p>
                            </div>
                        </div>
                    </body>
                    </html>
                ",
                TextBody = $@"
Hello {userName},

We received a request to reset the password for your account.

To reset your password, please visit the following link:
{resetLink}

Notice: This link is valid for one hour only.

If you did not request a password reset, please ignore this message.

© {DateTime.Now.Year} Wiket
                "
            };

            emailMessage.Body = bodyBuilder.ToMessageBody();

            // Send email
            using (var client = new SmtpClient())
            {
                await client.ConnectAsync(
                    _configuration["EmailSettings:SmtpServer"],
                    int.Parse(_configuration["EmailSettings:Port"]),
                    SecureSocketOptions.StartTls
                );

                await client.AuthenticateAsync(
                    _configuration["EmailSettings:Username"],
                    _configuration["EmailSettings:Password"]
                );

                await client.SendAsync(emailMessage);
                await client.DisconnectAsync(true);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error sending email: {ex.Message}", ex);
        }
    }
}