using project1.Models;
namespace project1.Models;

public class Department
{
    public int Id{get; set;}
    public string Name{get; set;} = string.Empty;
    public ICollection<Employee> Employees {get; set;} = new List<Employee>();
}