using Microsoft.AspNetCore.Mvc; using System.Security.Claims;
namespace project1.Controllers;
public abstract class ApiControllerBase:ControllerBase { protected int UserId=>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); protected int DepartmentId=>int.Parse(User.FindFirstValue("departmentId")!); }
