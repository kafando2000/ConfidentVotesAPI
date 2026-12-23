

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
/// user login methods class
/// </summary>
namespace ConfidentVoteAPI.Authentication
{
    static public class AppUserRegister
    {
        /// <summary>
        /// register  user with minimal role
        /// </summary>
        /// <param name="req">user Register Request</param>
        /// <param name="userManager">Asp.Net Core Identity User manager</param>
        /// <param name="emailSender"></param>
        /// <returns></returns>
        public static async Task<IResult> RegisterAsync (
            [FromBody] RegisterRequestDto req,
            UserManager<AppUser> userManager,
            IAppEmailSender emailSender)
        {
            var user = new AppUser
            {
                UserName = req.UserName,
                Email = req.Email,
                FirstName = req.FirstName,
                LastName = req.LastName
            };
            //var rawToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
            //var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(rawToken));
            // 
            
            // create user  
            var result = await userManager.CreateAsync(user, req.Password);
            if(!result.Succeeded)
            {
                return Results.ValidationProblem(result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description }));
            }
            await userManager.AddToRoleAsync(user, "User");
            var otpCode = await userManager.GenerateTwoFactorTokenAsync(user, "Email");
            var message = OtpMessage.makeMessage($"Your current verification code is the following :", otpCode);
            await emailSender.SendEmailAsync(user.Email,
                                            "Email Verification",
                                            message);
            return Results.Ok(new
            {
                Message = "Registration successful. Please check your email to confirm your account.",
            });
        }
        /// <summary>
        /// register  user with privileged roles
        /// </summary>
        /// <param name="req"></param>
        /// <param name="userManager">Asp.Net Core Identity User manager</param>
        /// <returns></returns>
        public static async Task<IResult> RegisterPrivilegedUserAsync (
            [FromBody] RegisterRequestDto req,
            UserManager<AppUser> userManager)
        {
                var user = new AppUser
                {
                    UserName = req.UserName,
                    Email = req.Email,
                    FirstName = req.FirstName,
                    LastName = req.LastName
                };
                // create user 
                var result = await userManager.CreateAsync(user, req.Password);
                // if(await roleManager.RoleExistsAsync("User"))
                // {
                //     await roleManager.CreateAsync( new AppRole{ Name = "User"});
                // }
                if(result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                    return Results.Ok(new { user.Id, user.UserName });
                }

                return Results.ValidationProblem(result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description }));
        }
    
  }
}
