using project1.Data; using project1.Interfaces; using project1.Models; using Microsoft.Data.SqlClient;
namespace project1.Repositories;
public class UserRepository(DbConnectionFactory f):SqlRepository(f),IUserRepository {
 const string Columns="SELECT UserId,Name,DateOfBirth,Email,PasswordHash,Designation,DepartmentId FROM Users";
 static User Map(SqlDataReader r)=>new(r.GetInt32(0),r.GetString(1),r.GetDateTime(2),r.GetString(3),r.GetString(4),r.GetString(5),r.GetInt32(6));
 public User? FindByEmail(string email)=>Query(Columns+" WHERE Email=@email",Map,P("@email",email)).SingleOrDefault();
 public User? FindById(int id)=>Query(Columns+" WHERE UserId=@id",Map,P("@id",id)).SingleOrDefault();
 public int Create(User u)=>Scalar("INSERT INTO Users(Name,DateOfBirth,Email,PasswordHash,Designation,DepartmentId) OUTPUT INSERTED.UserId VALUES(@name,@dob,@email,@hash,@role,@dept)",P("@name",u.Name),P("@dob",u.DateOfBirth.Date),P("@email",u.Email),P("@hash",u.PasswordHash),P("@role",u.Designation),P("@dept",u.DepartmentId));
 public List<Student> Students(int department)=>Query("SELECT UserId,Name,DepartmentId FROM Users WHERE Designation='Student' AND DepartmentId=@d ORDER BY Name",r=>new Student(r.GetInt32(0),r.GetString(1),r.GetInt32(2)),P("@d",department));
}
