using RntSurvey.Application.DTOs.Usuario;

namespace RntSurvey.Application.Interfaces;

public interface IActiveDirectoryService
{
    bool ValidateCredentials(string username, string password);
    AdUserInfoDto? GetUserInfo(string username);
    IEnumerable<AdUserInfoDto> SearchUsers(string searchTerm);
    bool IsUserInGroup(string username, string groupName);
}
