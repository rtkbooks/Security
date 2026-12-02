using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Security.Identity.Dtos;
using Security.Identity.Models;

namespace Security.Identity.Controllers;

[ApiController]
[Route("[controller]")]
public class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : ControllerBase
{
    [HttpPost]
    [Route("SignUp")]
    public async Task<IActionResult> SignUp(SignUpRequest  request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Username,
        };

        var result = await userManager.CreateAsync(
            user, request.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok("Registered successfully");
    }
    
    [HttpPost]
    [Route("SignIn")]
    public async Task<IActionResult> SignIn(SignInRequest  request)
    {
        var result = await signInManager.PasswordSignInAsync(
            request.Username,
            request.Password,
            isPersistent: false,
            lockoutOnFailure: false);

        if (!result.Succeeded)
            return Unauthorized();

        return Ok("Logged in");
    }
    
    [Authorize]
    [HttpPost]
    [Route("SignOut")]
    public new async Task<IActionResult> SignOut()
    {
        await signInManager.SignOutAsync();

        return Ok("Logged out");
    }
    
    [HttpGet]
    [Route("Public")]
    public IActionResult Public()
    {
        return Ok("Public");
    }
    
    [Authorize]
    [HttpPost]
    [Route("Profile")]
    public IActionResult Profile()
    {
        return Ok(new
        {
            Name = User.Identity?.Name,
            IsAuthenticated = User.Identity?.IsAuthenticated
        });
    }
}