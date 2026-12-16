using ConfidentVotesAPI;
using ConfidentVotesAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using ConfidentVoteAPI.Authentication;
using Google.Apis.Auth;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace AppUserAuthenticaiton{
    public static class AuthEndpoints
    {
        public record GoogleLoginRequest(string IdToken);

        /// <summary>
        /// authentication endpoints :
        ///
        /// </summary>
        /// <param name="app"></param>
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/auth");

            // registration
            group.MapPost("/register", async (
                [FromBody] RegisterRequest req,
                UserManager<AppUser> userManager,
                RoleManager<AppRole> roleManager,

                IAppEmailSender emailSender) =>
            {
                var user = new AppUser
                {
                    UserName = req.UserName,
                    Email = req.Email,
                    FirstName = req.FirstName,
                    LastName = req.LastName
                };
               
                var rawToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(rawToken));

                // hard coded url
                var confirmUrl = $"https://localhost:7032/auth/confirm-email?userId={user.Id.ToString()}&token={encodedToken}";

                await emailSender.SendEmailAsync(
                                                    user.Email,
                                                    "Confirm your email",
                                                    $"Please confirm your account by clicking <a href='{confirmUrl}'>here</a>."
                 
                                               );
                // create user  
                var result = await userManager.CreateAsync(user, req.Password);
                if(!result.Succeeded)
                {
                    return Results.ValidationProblem(result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description }));
                }
                await userManager.AddToRoleAsync(user, "User");
                return Results.Ok(new
                {
                    Message = "Registration successful. Please check your email to confirm your account.",
                });
            });

            // email confirmation 
            group.MapGet("/confirm-email", async (
               [FromQuery] string userId,
               [FromQuery] string token,
               UserManager<AppUser> userManager
            ) => 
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
            });

            // admin registration
            group.MapPost("/register/confidentvotes-admin", async (
                 [FromBody] RegisterRequest req,
                UserManager<AppUser> userManager, 
                RoleManager<AppRole> roleManager) =>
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
            });

            // login with  email and password
            group.MapPost("/login", async (
                [FromBody] LoginRequest req,
                UserManager<AppUser> userManager,
                SignInManager<AppUser> signInManager,
                IJwtTokensHandler tokensHandler,
                IConfiguration configuration
                ) =>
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
            });
            // login with google
            group.MapPost("/google", async (
                [FromBody] GoogleLoginRequest req,
                UserManager<AppUser> userManager,
                SignInManager<AppUser> signInManager,
                IJwtTokensHandler tokensHandler,
                IConfiguration configuration
                ) =>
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
            });
        }
    }
}