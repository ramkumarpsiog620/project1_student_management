using project1.Interfaces; using project1.Models;
namespace project1.Services;
public class SubjectService(ISubjectRepository repo):ISubjectService { public List<Subject> All(int department)=>repo.ByDepartment(department); }
