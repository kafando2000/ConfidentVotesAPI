

using ConfidentVoteAPI.Authentication;
using ConfidentVotesAPI.Models;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
/// <summary>
/// user login methods class
/// </summary>
namespace ConfidentVoteAPI.Authentication
{
    public record GoogleLoginRequest(string IdToken);
    static public class AppUserLogIn
    {
        /// <summary>
        /// login with email or username and password asynchronously
        /// </summary>
        /// <param name="req">request Model (login (email/username) and password)</param>
        /// <param name="userManager">Asp.Net Core Identity User manager</param>
        /// <param name="tokensHandler">Jwt token generation service</param>
        /// <param name="configuration">appsettings configuration for jwt</param>
        /// <returns>the Task that contains the asynchronous operation containing 
        /// http response with access token and roles if successful, 
        /// otherwise unauthorized response</returns>
        public static async Task<IResult> LoginWithEmailOrUsernameAsync(
                    [FromBody] LoginRequestDto req,
                    UserManager<AppUser> userManager,
                    SignInManager<AppUser> signInManager,
                    IJwtTokensHandler tokensHandler,
                    IConfiguration configuration
                    ) 
        {
            // check by username firstly
            var user = await userManager.FindByNameAsync(req.Login);
            if (user == null){
                // if login is not username then check by email secondly
                user = await userManager.FindByEmailAsync(req.Login);
                if(user == null)
                {
                    return Results.Unauthorized();
                }
            }
            if (!await userManager.IsEmailConfirmedAsync(user)){
                return Results.Unauthorized();
            }
            var result = await signInManager.CheckPasswordSignInAsync(
                                    user, req.Password, lockoutOnFailure: false);
            if (!result.Succeeded){
                return Results.Unauthorized();
            }
            var secretKey = configuration["Jwt:SecretKey"];
            var Issuer = configuration["Jwt:Issuer"];
            var Audience = configuration["Jwt:Audience"];
            var roles = await userManager.GetRolesAsync(user);
            var Accesstoken = tokensHandler.GenerateBearerJwt(user.Email?? string.Empty ,user.UserName ?? string.Empty, user.Id.ToString(), roles.ToList(),
            DateTime.UtcNow.AddMinutes(30),secretKey ?? string.Empty,Issuer ?? string.Empty,Audience ?? string.Empty);
            
            return Results.Ok(new
            {
                AccessToken = Accesstoken,
                Roles = roles
            });
        }
        /// <summary>
        /// login with google asynchronously
        /// does not use google directly for authentication but uses google for primary verification then 
        /// later provides its own jwt model for authentication
        /// </summary>
        /// <param name="req">google login request model</param>
        /// <param name="userManager">Asp.Net Core Identity User manager</param>
        /// <param name="tokensHandler">Jwt token generation service</param>
        /// <param name="configuration">appsetting configuration for jwt</param>
        /// <returns>the Task that contains the asynchronous operation containing 
        /// http response with access token and roles if successful, 
        /// otherwise unauthorized response</returns>
        public static async Task<IResult> LoginWithGoogleAsync(
                [FromBody] GoogleLoginRequest req,
                UserManager<AppUser> userManager,
                IJwtTokensHandler tokensHandler,
                IConfiguration configuration
                )
        {
            GoogleJsonWebSignature.Payload payload;
            try
            {
                // Verify that the token was  signed by Google
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new [] { configuration["Authentication:Google:ClientId"]! }
                };
                payload = await GoogleJsonWebSignature.ValidateAsync(req.IdToken, settings);
            }
            catch (InvalidJwtException)
            {
                return Results.Unauthorized();
            }
            // Check if this Google account is already linked to a user
            var user = await userManager.FindByLoginAsync("Google", payload.Subject);

            if (user == null)
            {
                // Check if a user with this email already registered via password
                // 
                user = await userManager.FindByEmailAsync(payload.Email);
                if (user == null)
                {
                    // Create a new user WITHOUT a password
                    user = new AppUser
                    {
                        UserName = payload.Email,
                        Email = payload.Email,
                        EmailConfirmed = payload.EmailVerified
                    };
                    var createResult = await userManager.CreateAsync(user);
                    if (!createResult.Succeeded){
                        return Results.BadRequest(createResult.Errors);
                    }
                    await userManager.AddToRoleAsync(user, "User");
                }
                // Link the Google provider ID to this user in AspNetUserLogins
                // and confirm his email
                var loginInfo = new UserLoginInfo("Google", payload.Subject, "Google");
                await userManager.AddLoginAsync(user, loginInfo);
                var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                await userManager.ConfirmEmailAsync(user, token);
            }
            // assign jwt 
            var secretKey = configuration["Jwt:SecretKey"];
            var Issuer = configuration["Jwt:Issuer"];
            var Audience = configuration["Jwt:Audience"];
            var roles = await userManager.GetRolesAsync(user);
            var Accesstoken = tokensHandler.GenerateBearerJwt(user.Email?? string.Empty ,user.UserName ?? string.Empty, user.Id.ToString(), roles.ToList(),
            DateTime.UtcNow.AddMinutes(30),secretKey ?? string.Empty,Issuer ?? string.Empty,Audience ?? string.Empty);;
            
            return Results.Ok(new
            {
                AccessToken = Accesstoken,
                Roles = roles
            });
        }
    }
    
}
