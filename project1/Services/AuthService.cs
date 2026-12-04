using project1.Interfaces; using project1.DTOs; using project1.Models; using project1.Helpers; using Microsoft.AspNetCore.Identity; using Microsoft.Data.SqlClient; using System.Security.Cryptography; using System.Text;
namespace project1.Services;
public class AuthService(IUserRepository users,IDepartmentRepository departments,IPasswordHasher<User> hasher,JwtTokenGenerator jwt,IConfiguration config):IAuthService {
 public int Register(RegisterRequest r) {
 if(string.IsNullOrWhiteSpace(r.Name)||r.DateOfBirth==default||r.DateOfBirth.Date>=DateTime.UtcNow.Date||!departments.Exists(r.DepartmentId)||r.Password.Length<8||r.Designation is not ("Student" or "Teacher")) throw new ApiException(400,"Invalid registration details");
 if(r.Designation=="Teacher") { var key=config["Registration:TeacherKey"]; if(string.IsNullOrEmpty(key)||!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(key),Encoding.UTF8.GetBytes(r.TeacherKey??""))) throw new ApiException(403,"Teacher registration not authorized"); }
 var email=r.Email.Trim().ToLowerInvariant(); if(users.FindByEmail(email)!=null) throw new ApiException(409,"Email already registered");
 var u=new User(0,r.Name.Trim(),r.DateOfBirth.Date,email,"",r.Designation,r.DepartmentId); u=u with {PasswordHash=hasher.HashPassword(u,r.Password)};
 try {return users.Create(u);} catch(SqlException e) when(e.Number is 2601 or 2627){throw new ApiException(409,"Email already registered");}
 }
 public AuthResponse Login(LoginRequest r) {var u=users.FindByEmail(r.Email.Trim().ToLowerInvariant()); if(u==null||hasher.VerifyHashedPassword(u,u.PasswordHash,r.Password)==PasswordVerificationResult.Failed) throw new ApiException(401,"Invalid email or password"); return new(jwt.Generate(u),u.UserId,u.Name,u.Designation,u.DepartmentId);}
}
