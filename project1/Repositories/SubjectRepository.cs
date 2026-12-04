using project1.Data; using project1.Interfaces; using project1.Models; using Microsoft.Data.SqlClient;
namespace project1.Repositories;
public class SubjectRepository(DbConnectionFactory f):SqlRepository(f),ISubjectRepository {
 static Subject Map(SqlDataReader r)=>new(r.GetInt32(0),r.GetString(1),r.GetInt32(2));
 public List<Subject> ByDepartment(int department)=>Query("SELECT SubjectId,SubjectName,DepartmentId FROM Subjects WHERE DepartmentId=@d ORDER BY SubjectId",Map,P("@d",department));
 public Subject? Find(int id)=>Query("SELECT SubjectId,SubjectName,DepartmentId FROM Subjects WHERE SubjectId=@id",Map,P("@id",id)).SingleOrDefault();
}
