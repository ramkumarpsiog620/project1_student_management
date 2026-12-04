using project1.Interfaces; using project1.Models;
namespace project1.Services;
public class StudentService(IUserRepository repo):IStudentService { public List<Student> All(int department)=>repo.Students(department); }
