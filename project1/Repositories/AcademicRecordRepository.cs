using project1.Data; using project1.Interfaces; using project1.Models; using Microsoft.Data.SqlClient;
namespace project1.Repositories;
public class AcademicRecordRepository(DbConnectionFactory f):SqlRepository(f),IAcademicRecordRepository {
 const string Select="SELECT a.RecordId,a.StudentId,u.Name,a.SubjectId,s.SubjectName,a.Marks,a.CreatedBy,a.CreatedAt,a.UpdatedAt FROM AcademicRecords a JOIN Users u ON u.UserId=a.StudentId JOIN Subjects s ON s.SubjectId=a.SubjectId";
 static AcademicRecord Map(SqlDataReader r)=>new(r.GetInt32(0),r.GetInt32(1),r.GetString(2),r.GetInt32(3),r.GetString(4),r.GetDecimal(5),r.GetInt32(6),r.GetDateTime(7),r.IsDBNull(8)?null:r.GetDateTime(8));
 public List<AcademicRecord> ByDepartment(int department)=>Query(Select+" WHERE u.DepartmentId=@d AND s.DepartmentId=@d ORDER BY a.RecordId",Map,P("@d",department));
 public List<AcademicRecord> ByStudent(int student)=>Query(Select+" WHERE a.StudentId=@id ORDER BY a.RecordId",Map,P("@id",student));
 public int Add(int student,int subject,decimal marks,int teacher,int department)=>Scalar("INSERT INTO AcademicRecords(StudentId,SubjectId,Marks,CreatedBy) OUTPUT INSERTED.RecordId SELECT u.UserId,s.SubjectId,@m,@t FROM Users u CROSS JOIN Subjects s WHERE u.UserId=@u AND u.Designation='Student' AND u.DepartmentId=@d AND s.SubjectId=@s AND s.DepartmentId=@d",P("@u",student),P("@s",subject),P("@m",marks),P("@t",teacher),P("@d",department));
 public bool Update(int id,decimal marks,int department)=>Execute("UPDATE a SET Marks=@m,UpdatedAt=SYSUTCDATETIME() FROM AcademicRecords a JOIN Users u ON u.UserId=a.StudentId JOIN Subjects s ON s.SubjectId=a.SubjectId WHERE a.RecordId=@id AND u.DepartmentId=@d AND s.DepartmentId=@d",P("@m",marks),P("@id",id),P("@d",department))>0;
 public bool Delete(int id,int department)=>Execute("DELETE a FROM AcademicRecords a JOIN Users u ON u.UserId=a.StudentId JOIN Subjects s ON s.SubjectId=a.SubjectId WHERE a.RecordId=@id AND u.DepartmentId=@d AND s.DepartmentId=@d",P("@id",id),P("@d",department))>0;
}
