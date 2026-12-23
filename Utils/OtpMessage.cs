public static class OtpMessage
{
 
    public static string makeMessage(string codeMessage, string code, string bodySubject="Verify your Email :", 
    string expirationMessage = "This code will expire within 5 minutes.")
    {
            string EmailBody  = $$"""" 
            <!DOCTYPE html>
            <html>
            <body style="font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif;
            background-color: #f4f4f7; padding: 40px 20px; margin: 0;">
            <table width="100%" cellpadding="0" cellspacing="0" role="presentation">
                <tr>
                <td align="center">
                    <table width="100%" max-width="480" cellpadding="0" cellspacing="0" role="presentation" style="background-color: #ffffff; 
                    border-radius: 8px; padding: 32px; box-shadow: 0 2px 4px rgba(0,0,0,0.05);">
                    <tr>
                        <td align="center" style="padding-bottom: 16px;">
                        <h2 style="margin: 0; color: #1f2937; font-size: 20px;">{{bodySubject}}</h2>
                        <p style="margin: 8px 0 0; color: #6b7280; font-size: 14px;">{{codeMessage}}:</p>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="padding: 16px 0;">
                        <!-- Single selectable container styled like spaced boxes -->
                        <div style="
                            display: inline-block;
                            background-color: #f9fafb;
                            border: 1px solid #d1d5db;
                            border-radius: 8px;
                            padding: 14px 24px;
                            font-family: 'Courier New', Courier, monospace;
                            font-size: 32px;
                            font-weight: 700;
                            letter-spacing: 12px;
                            padding-left: 36px; /* Offsets trailing letter-spacing to keep text centered */
                            color: #111827;
                            user-select: all;
                            -webkit-user-select: all;
                            cursor: pointer;
                        ">{{code}}</div>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" style="padding-top: 12px;">
                        <p style="margin: 0; color: #9ca3af; font-size: 12px;">{{expirationMessage}}</p>
                        </td>
                    </tr>
                    </table>
                </td>
                </tr>
            </table>
            </body>
            </html>
            """";
        return EmailBody;
    }
}