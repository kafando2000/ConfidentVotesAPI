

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
        /// update the user password
        /// </summary>
        /// <param name="userIdentity"></param>
        /// <param name="req"></param>
        /// <param name="userManager"></param>
        /// <returns></returns>
        public static async Task<IResult> UpdateAsync (
            ClaimsPrincipal userIdentity,
            [FromBody] PasswordUpdateRequestDto req,
            UserManager<AppUser> userManager
            )
        {
            var userEmail = userIdentity.FindFirstValue("email");
        }
  }
}
