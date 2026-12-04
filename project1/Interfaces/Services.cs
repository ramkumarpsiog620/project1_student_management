using project1.DTOs; using project1.Models;
namespace project1.Interfaces;
public interface IAuthService { int Register(RegisterRequest request); AuthResponse Login(LoginRequest request); }
public interface IDepartmentService { List<Department> All(); }
public interface ISubjectService { List<Subject> All(int department); }
public interface IStudentService { List<Student> All(int department); }
public interface IAcademicRecordService { List<AcademicRecord> All(int department); List<AcademicRecord> Mine(int student); int Add(AcademicRecordRequest request,int teacher,int department); void Update(int id,decimal marks,int department); void Delete(int id,int department); }
