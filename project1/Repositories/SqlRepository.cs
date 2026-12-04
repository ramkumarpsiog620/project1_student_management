using Microsoft.Data.SqlClient;
using project1.Data;
namespace project1.Repositories;
public abstract class SqlRepository(DbConnectionFactory factory) {
 protected List<T> Query<T>(string sql,Func<SqlDataReader,T> map,params SqlParameter[] parameters) {
  using var c=factory.Create(); c.Open(); using var cmd=new SqlCommand(sql,c); cmd.Parameters.AddRange(parameters); using var r=cmd.ExecuteReader(); var list=new List<T>(); while(r.Read()) list.Add(map(r)); return list;
 }
 protected int Execute(string sql,params SqlParameter[] parameters) { using var c=factory.Create(); c.Open(); using var cmd=new SqlCommand(sql,c); cmd.Parameters.AddRange(parameters); return cmd.ExecuteNonQuery(); }
 protected int Scalar(string sql,params SqlParameter[] parameters) { using var c=factory.Create(); c.Open(); using var cmd=new SqlCommand(sql,c); cmd.Parameters.AddRange(parameters); return Convert.ToInt32(cmd.ExecuteScalar()); }
 protected static SqlParameter P(string name,object value)=>new(name,value);
}
