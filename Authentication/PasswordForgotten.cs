

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ConfidentVoteAPI.Authentication;
using ConfidentVoteAPI.CommonServices;
using ConfidentVotesAPI;
using ConfidentVotesAPI.Models;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
/// <summary>
/// users' forgotten password update
/// </summary>
namespace ConfidentVoteAPI.Authentication
{
    static public class AppUserPasswordForgotten
    {
        /// <summary>
        /// update the user password asynchronously
        /// </summary>
        /// <param name="req">password update request model</param>
        /// <param name="userManager"></param>
        /// <returns>Task containing the async operation of updating the password,
        ///  that will return Iresult, Accepted Result if changed
        /// successfully otherwise bad request Result</returns>
        public static async Task<IResult> SetPassword (
            [FromBody] ForgottenPasswordChangeDto req,
            UserManager<AppUser> userManager
            )
        {
            // find the user
            var user = await userManager.FindByEmailAsync(req.Email);
            if(user == null)
            {
                return Results.NotFound(new
                {
                    errorMessage = "No user has this email."
                });
            }
            // check token and change the password
            var result = await userManager.ResetPasswordAsync(user, req.ResetToken, req.NewPassword);
            if(!result.Succeeded){
                return Results.BadRequest(new {
                    errorMessage = "Bad token given or token expired"
                });
            }
            return Results.Ok(new {
                message = "password changed successfully."
                }
            );

        }
        public static async Task<IResult> RecieveOtpForPasswordReset(
            [FromBody] UserEmail req,
            UserManager<AppUser> userManager,
            IAppEmailSender appEmailSender
        )
        {
            var user = await userManager.FindByEmailAsync(req.Email);
            if(user == null)
            {
                return Results.BadRequest( new
                {
                    errorMessage = $"No user is associated with {req.Email}",
                    email = req.Email
                });
            }
            var otpCode = await userManager.GenerateTwoFactorTokenAsync(user, "Email");
            var message = OtpMessage.makeMessage($"Use the following code to confirm that you owns the email : ", otpCode);
            var result = await appEmailSender.SendEmailAsync(req.Email, "Password Forgotten code", message);
            if (!result)
            {
                return Results.BadRequest( new
                {
                    errorMessage = $"Could'nt send email message to {req.Email}, Try again",
                    email = req.Email
                });
            }
            return Results.Ok(new
            {
                message = $"A message has been send to {req.Email}: use it to continue the operation",
                email = req.Email
            });
            
            
        }
        public static async Task<IResult> GeneratePasswordResetToken(
            [FromBody] EmailConfirmRequestDto req,
            UserManager<AppUser> userManager
        )
        {
            var user = await userManager.FindByEmailAsync(req.Email);
            if(user == null)
            {
                return Results.BadRequest( new
                {
                    errorMessage = $"No user is associated with {req.Email}",
                    email = req.Email,
                    ResetToken = ""
                    
                });
            }
            var isValidOtp = await userManager.VerifyTwoFactorTokenAsync(user, "Email", req.OtpCode);
            if (!isValidOtp)
            {
                return Results.BadRequest( new
                {
                    errorMessage = $"The code is not valid",
                    email = req.Email,
                    ResetToken = ""
                    
                });
            }
            await userManager.UpdateSecurityStampAsync(user);
            // token to be used for resetting the password
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            return Results.Ok(new 
            {
                message = "Successful token generation, use it to continue the operation.",
                email = req.Email,
                ResetToken = token

            });
            
            
        }
  }
}
