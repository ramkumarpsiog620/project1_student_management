using project1.Data; using project1.Interfaces; using project1.Models;
namespace project1.Repositories;
public class DepartmentRepository(DbConnectionFactory f):SqlRepository(f),IDepartmentRepository {
 public List<Department> All()=>Query("SELECT DepartmentId,DepartmentName FROM Departments ORDER BY DepartmentId",r=>new Department(r.GetInt32(0),r.GetString(1)));
 public bool Exists(int id)=>Scalar("SELECT COUNT(*) FROM Departments WHERE DepartmentId=@id",P("@id",id))>0;
}
