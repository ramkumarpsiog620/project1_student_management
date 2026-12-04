using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization; using project1.Interfaces; using project1.DTOs;
namespace project1.Controllers;
[ApiController,Route("api/auth"),AllowAnonymous]
public class AuthController(IAuthService service):ControllerBase {
 [HttpPost("register")] public IActionResult Register(RegisterRequest r)=>StatusCode(201,new {userId=service.Register(r)});
 [HttpPost("login")] public IActionResult Login(LoginRequest r)=>Ok(service.Login(r));
}
