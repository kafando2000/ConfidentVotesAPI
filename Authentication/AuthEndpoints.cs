using ConfidentVotesAPI;
using ConfidentVotesAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using ConfidentVoteAPI.Authentication;
using Google.Apis.Auth;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using ConfidentVoteAPI.CommonServices;

namespace AppUserAuthenticaiton{
    /// <summary>
    /// build the user authentication routes
    /// </summary>
    public static class AuthEndpoints
    {
        /// <summary>
        /// authentication endpoints :
        /// </summary>
        /// <param name="app"></param>
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/auth");
            // registration
            group.MapPost("/register", AppUserRegister.RegisterAsync);
            // email confirmation 
            group.MapPost("/confirm-email", UserConfirm.VerifyUserAsync);
            // admin registration
            group.MapPost("/register-privileged-user", AppUserRegister.RegisterPrivilegedUserAsync)
            .RequireAuthorization(policyNames: ["Admin"]);
            // login with  email or username, and password 
            group.MapPost("/login", AppUserLogIn.LoginWithEmailOrUsernameAsync);
            // login with google
            group.MapPost("/google-login", AppUserLogIn.LoginWithGoogleAsync);
            // update password for logged-in users
            group.MapPost("/update-know-password", AppUserPasswordUpdate.UpdateAsync)
            .RequireAuthorization();
            
            // recieve otp to confirm email
            group.MapPost("/forgotten-password/confirm-email", AppUserPasswordForgotten.RecieveOtpForPasswordReset);
            // receive password reset token by confirming valid otp
            group.MapPost("/forgotten-password/resettoken", AppUserPasswordForgotten.GeneratePasswordResetToken);
            // update forgotten password with new password
            group.MapPost("/update-forgotten/update", AppUserPasswordForgotten.SetPassword);
        }
    }
}