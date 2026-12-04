namespace project1.Models;
public record User(int UserId,string Name,DateTime DateOfBirth,string Email,string PasswordHash,string Designation,int DepartmentId);
public record Department(int DepartmentId,string DepartmentName);
public record Subject(int SubjectId,string SubjectName,int DepartmentId);
public record AcademicRecord(int RecordId,int StudentId,string StudentName,int SubjectId,string SubjectName,decimal Marks,int CreatedBy,DateTime CreatedAt,DateTime? UpdatedAt);
public record Student(int UserId,string Name,int DepartmentId);
