using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization; using project1.Interfaces;
namespace project1.Controllers;
[ApiController,Route("api/departments"),AllowAnonymous]
public class DepartmentController(IDepartmentService service):ApiControllerBase { [HttpGet] public IActionResult Get()=>Ok(service.All()); }
