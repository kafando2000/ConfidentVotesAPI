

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
/// user login methods class
/// </summary>
namespace ConfidentVoteAPI.Authentication
{
    static public class AppUserPasswordUpdate
    {
        /// <summary>
        /// update the user password asynchronously
        /// </summary>
        /// <param name="userIdentity"></param>
        /// <param name="req"></param>
        /// <param name="userManager"></param>
        /// <returns>Task containing the async operation of updating the password,
        ///  that will return Iresult, Accepted Result if changed
        /// successfully otherwise bad request Result</returns>
        public static async Task<IResult> UpdateAsync (
            [FromBody] PasswordUpdateRequestDto req,
            ClaimsPrincipal userIdentity,
            UserManager<AppUser> userManager
            )
        {
            var userEmail = userIdentity.FindFirstValue(JwtRegisteredClaimNames.Email);
            if(userEmail != req.Email)
            {
                return Results.BadRequest($@"
                {userIdentity.FindFirstValue(JwtRegisteredClaimNames.Sub)},
                You are not authorized to change the password 
                or maybe the entered password has an error.");
            }
            // find the user
            var user = await userManager.FindByEmailAsync(userEmail);
            if(user == null)
            {
                return Results.BadRequest("Something unexpected happened. Please, try again.");
            }
            // change the password
            var result = await userManager.ChangePasswordAsync(user, req.HoldPassword, req.NewPassword);
            if(!result.Succeeded){
                 return Results.BadRequest("Wrong Hold password was given. Please, try again.");
            }
            return Results.Accepted("password changed successfully.");

        }
  }
}
