using project1.Interfaces; using project1.Models;
namespace project1.Services;
public class DepartmentService(IDepartmentRepository repo):IDepartmentService { public List<Department> All()=>repo.All(); }
