using project1.Interfaces; using project1.Models; using project1.DTOs; using project1.Helpers; using Microsoft.Data.SqlClient;
namespace project1.Services;
public class AcademicRecordService(IAcademicRecordRepository records,IUserRepository users,ISubjectRepository subjects):IAcademicRecordService {
 public List<AcademicRecord> All(int department)=>records.ByDepartment(department);
 public List<AcademicRecord> Mine(int student)=>records.ByStudent(student);
 static void Validate(decimal marks){if(marks<0||marks>100||decimal.Round(marks,2)!=marks) throw new ApiException(400,"Marks must be 0–100 with at most two decimal places");}
 public int Add(AcademicRecordRequest r,int teacher,int department){Validate(r.Marks); var u=users.FindById(r.StudentId); var s=subjects.Find(r.SubjectId); if(u==null||u.Designation!="Student"||u.DepartmentId!=department||s==null||s.DepartmentId!=department) throw new ApiException(400,"Student or subject is outside your department or invalid"); try {var id=records.Add(r.StudentId,r.SubjectId,r.Marks,teacher,department); if(id==0)throw new ApiException(409,"Student or subject changed"); return id;}catch(SqlException e) when(e.Number is 2601 or 2627){throw new ApiException(409,"Record already exists");}}
 public void Update(int id,decimal marks,int department){Validate(marks);if(!records.Update(id,marks,department))throw new ApiException(404,"Record not found");}
 public void Delete(int id,int department){if(!records.Delete(id,department))throw new ApiException(404,"Record not found");}
}
