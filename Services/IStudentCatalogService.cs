using CampusRouteLab.Models;

namespace CampusRouteLab.Services;

public interface IStudentCatalogService
{
    List<string> GetGroups();
    GroupInfo? GetGroupInfo(string group);
    Student? GetStudent(string group, int id);
}