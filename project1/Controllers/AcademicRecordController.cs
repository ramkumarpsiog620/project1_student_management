using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization; using project1.Interfaces; using project1.DTOs;
namespace project1.Controllers;
[ApiController,Route("api/records"),Authorize]
public class AcademicRecordController(IAcademicRecordService service):ApiControllerBase {
 [HttpGet,Authorize(Roles="Teacher")] public IActionResult All()=>Ok(service.All(DepartmentId));
 [HttpGet("my"),Authorize(Roles="Student")] public IActionResult Mine()=>Ok(service.Mine(UserId));
 [HttpPost,Authorize(Roles="Teacher")] public IActionResult Add(AcademicRecordRequest r)=>StatusCode(201,new {recordId=service.Add(r,UserId,DepartmentId)});
 [HttpPut("{id:int}"),Authorize(Roles="Teacher")] public IActionResult Update(int id,UpdateMarksRequest r){service.Update(id,r.Marks,DepartmentId);return NoContent();}
 [HttpDelete("{id:int}"),Authorize(Roles="Teacher")] public IActionResult Delete(int id){service.Delete(id,DepartmentId);return NoContent();}
}
