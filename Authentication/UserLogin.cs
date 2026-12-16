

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
        /// <param name="req"></param>
        /// <param name="userManager"></param>
        /// <param name="signInManager"></param>
        /// <param name="tokensHandler"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static async Task<IResult> LoginWithEmailOrUsernameAsync(
                    [FromBody] LoginRequest req,
                    UserManager<AppUser> userManager,
                    SignInManager<AppUser> signInManager,
                    IJwtTokensHandler tokensHandler,
                    IConfiguration configuration
                    ) 
                {
                    var user = await userManager.FindByNameAsync(req.Login);
                    
                    if (user == null)
                        return Results.Unauthorized();

                    if (!await userManager.IsEmailConfirmedAsync(user))
                        return Results.Unauthorized();
                    
                    var result = await signInManager.CheckPasswordSignInAsync(
                                            user, req.Password, lockoutOnFailure: false);
                    if (!result.Succeeded)
                        return Results.Unauthorized();

                    var secretKey = configuration["Jwt:SecretKey"];
                    var Issuer = configuration["Jwt:Issuer"];
                    var Audience = configuration["Jwt:Audience"];
                    var roles = await userManager.GetRolesAsync(user);
                    var Accesstoken = tokensHandler.GenerateBearerJwt(user.UserName ?? String.Empty, user.Id.ToString(), roles.ToList(),
                    DateTime.UtcNow.AddMinutes(30),secretKey ?? String.Empty,Issuer ?? String.Empty,Audience ?? String.Empty);
                    
                    return Results.Ok(new
                    {
                        AccessToken = Accesstoken,
                        Roles = roles
                    });
                }
        /// <summary>
        /// login with google asynchronously
        /// </summary>
        /// <param name="req"></param>
        /// <param name="userManager"></param>
        /// <param name="signInManager"></param>
        /// <param name="tokensHandler"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static async Task<IResult> LoginWithGoogleAsync(
                [FromBody] GoogleLoginRequest req,
                UserManager<AppUser> userManager,
                SignInManager<AppUser> signInManager,
                IJwtTokensHandler tokensHandler,
                IConfiguration configuration
                )
        {
            GoogleJsonWebSignature.Payload payload;
            try
            {
                // Verify that the token was genuinely signed by Google for your app
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { configuration["Authentication:Google:ClientId"]! }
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
                user = await userManager.FindByEmailAsync(payload.Email);

                if (user == null)
                {
                    // Create a brand new user WITHOUT a password
                    user = new AppUser
                    {
                        UserName = payload.Email,
                        Email = payload.Email,
                        EmailConfirmed = payload.EmailVerified
                    };

                    var createResult = await userManager.CreateAsync(user);
                    if (!createResult.Succeeded)
                        return Results.BadRequest(createResult.Errors);

                    // Assign default role to new external user
                    await userManager.AddToRoleAsync(user, "User");
                }

                // Link the Google provider ID to this user in AspNetUserLogins
                var loginInfo = new UserLoginInfo("Google", payload.Subject, "Google");
                await userManager.AddLoginAsync(user, loginInfo);
            }

            var secretKey = configuration["Jwt:SecretKey"];
            var Issuer = configuration["Jwt:Issuer"];
            var Audience = configuration["Jwt:Audience"];
            var roles = await userManager.GetRolesAsync(user);
            var Accesstoken = tokensHandler.GenerateBearerJwt(user.UserName ?? String.Empty, user.Id.ToString(), roles.ToList(),
                DateTime.UtcNow.AddMinutes(30),secretKey ?? String.Empty,Issuer ?? String.Empty,Audience ?? String.Empty);
            
            return Results.Ok(new
            {
                AccessToken = Accesstoken,
                Roles = roles
            });
        }
    }
    
}
