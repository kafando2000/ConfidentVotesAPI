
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
        /// verify the user after the confirmation link is send
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="token"></param>
        /// <param name="userManager"></param>
        /// <returns></returns>
        public static async Task<IResult> VerifyUserAsync(
               [FromQuery] string userId,
               [FromQuery] string token,
               UserManager<AppUser> userManager
            )
            {
                if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                    return Results.BadRequest("Invalid confirmation link.");

                var user = await userManager.FindByIdAsync(userId);
                if (user == null)
                    return Results.NotFound("User not found.");

                try
                {
                    var decodedBytes = WebEncoders.Base64UrlDecode(token);
                    var rawToken = Encoding.UTF8.GetString(decodedBytes);

                    var result = await userManager.ConfirmEmailAsync(user, rawToken);
                    if (!result.Succeeded)
                        return Results.BadRequest("Email confirmation failed or link expired.");

                    return Results.Ok(new { Message = "Email confirmed! You can now log in." });
                }
                catch (FormatException)
                {
                    return Results.BadRequest("Malformed confirmation token.");
                }
            }
        
    }
}       
        
        
        
        
        
        
        
        
        
        