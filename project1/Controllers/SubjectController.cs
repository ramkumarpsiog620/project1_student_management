using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization; using project1.Interfaces;
namespace project1.Controllers;
[ApiController,Route("api/subjects"),Authorize]
public class SubjectController(ISubjectService service):ApiControllerBase { [HttpGet] public IActionResult Get()=>Ok(service.All(DepartmentId)); }
