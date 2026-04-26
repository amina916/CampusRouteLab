using CampusRouteLab.Models;

namespace CampusRouteLab.Services;

public class StudentCatalogService : IStudentCatalogService
{
    private readonly Dictionary<string, GroupInfo> _groups;

    public StudentCatalogService()
    {
        _groups = new Dictionary<string, GroupInfo>
        {
            ["PI-101"] = new GroupInfo
            {
                GroupName = "PI-101",
                StudentCount = 2,
                Students = new List<Student>
                {
                    new Student { Id = 1, Name = "Иванов Иван" },
                    new Student { Id = 2, Name = "Петрова Мария" }
                }
            },
            ["PI-102"] = new GroupInfo
            {
                GroupName = "PI-102",
                StudentCount = 2,
                Students = new List<Student>
                {
                    new Student { Id = 1, Name = "Сидоров Алексей" },
                    new Student { Id = 2, Name = "Кузнецова Анна" }
                }
            },
            ["CS-201"] = new GroupInfo
            {
                GroupName = "CS-201",
                StudentCount = 2,
                Students = new List<Student>
                {
                    new Student { Id = 1, Name = "Смирнов Дмитрий" },
                    new Student { Id = 2, Name = "Васильева Елена" }
                }
            }
        };
    }

    public List<string> GetGroups() => _groups.Keys.ToList();

    public GroupInfo? GetGroupInfo(string group) =>
        _groups.ContainsKey(group) ? _groups[group] : null;

    public Student? GetStudent(string group, int id) =>
        _groups.ContainsKey(group) ? _groups[group].Students.FirstOrDefault(s => s.Id == id) : null;
}