
using System.ComponentModel.DataAnnotations;
using System.Text;
using ConfidentVotesAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace ConfidentVoteAPI.Authentication
{
    /// <summary>
    /// Verify user 
    /// </summary>
    public static class UserConfirm
    {
        /// <summary>
        /// verify the user using the send Otp
        /// </summary>
        /// <param name="req">confirmation Request Model</param>
        /// <param name="userManager">Asp.Net Core Identity User manager</param>
        /// <returns>the Task that contains the asynchronous operation containing 
        /// http success response with sucess message if successful, 
        /// otherwise bad response with errorMessage type or Not found response with errorMessage</returns>
        public static async Task<IResult> VerifyUserAsync(
               [FromBody] EmailConfirmRequestDto req,
               UserManager<AppUser> userManager
            )
        {
            var user = await userManager.FindByEmailAsync(req.Email);
            if (user == null){
                return Results.NotFound(new{ errorMessage="User not found."});
            }
            var isValidOtp = await userManager.VerifyTwoFactorTokenAsync(user, "Email", req.OtpCode);
            if (!isValidOtp)
            {
                return Results.BadRequest(new
                {
                    errorMessage = "Your code is not valid, check it whether is correct or try resend a code request"
                });

            }
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            var result = await userManager.ConfirmEmailAsync(user, token);
            return  Results.Ok(new
            {
                message = "email confirmation has been successful ! continue to login"
            });
        }
        
    }
}       
        
        
        
        
        
        
        
        
        
        