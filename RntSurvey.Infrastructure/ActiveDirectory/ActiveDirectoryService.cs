using RntSurvey.Application.DTOs.Usuario;
using RntSurvey.Application.Interfaces;
using System.DirectoryServices.AccountManagement;

namespace RntSurvey.Infrastructure.ActiveDirectory;

public class ActiveDirectoryService : IActiveDirectoryService
{
    private readonly string _server;
    private readonly int _port;
    private readonly string _domain;
    private readonly string _searchBase;
    private readonly bool _useSsl;
    private readonly int _connectionTimeout;

    public ActiveDirectoryService(string server, int port, string domain, string searchBase, bool useSsl = false, int connectionTimeout = 30)
    {
        _server = server;
        _port = port;
        _domain = domain;
        _searchBase = searchBase;
        _useSsl = useSsl;
        _connectionTimeout = connectionTimeout;
    }

    public bool ValidateCredentials(string username, string password)
    {
        try
        {
            using var context = CreatePrincipalContext();
            return context.ValidateCredentials(username, password);
        }
        catch
        {
            return false;
        }
    }

    public AdUserInfoDto? GetUserInfo(string username)
    {
        try
        {
            using var context = CreatePrincipalContext();
            var userPrincipal = UserPrincipal.FindByIdentity(context, username);

            if (userPrincipal == null)
                return null;

            return new AdUserInfoDto
            {
                Username = userPrincipal.SamAccountName ?? username,
                Nome = userPrincipal.DisplayName ?? userPrincipal.Name ?? username,
                Email = userPrincipal.EmailAddress ?? string.Empty,
                Departamento = GetProperty(userPrincipal, "department")
            };
        }
        catch
        {
            return null;
        }
    }

    public IEnumerable<AdUserInfoDto> SearchUsers(string searchTerm)
    {
        var users = new List<AdUserInfoDto>();

        try
        {
            using var context = CreatePrincipalContext();
            var searcher = new PrincipalSearcher(new UserPrincipal(context));

            foreach (var result in searcher.FindAll())
            {
                if (result is UserPrincipal userPrincipal)
                {
                    var displayName = userPrincipal.DisplayName ?? string.Empty;
                    var samAccountName = userPrincipal.SamAccountName ?? string.Empty;

                    if (displayName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        samAccountName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    {
                        users.Add(new AdUserInfoDto
                        {
                            Username = samAccountName,
                            Nome = displayName,
                            Email = userPrincipal.EmailAddress ?? string.Empty,
                            Departamento = GetProperty(userPrincipal, "department")
                        });
                    }
                }
            }
        }
        catch
        {
            // Retorna lista vazia em caso de erro
        }

        return users;
    }

    public bool IsUserInGroup(string username, string groupName)
    {
        try
        {
            using var context = CreatePrincipalContext();
            var userPrincipal = UserPrincipal.FindByIdentity(context, username);

            if (userPrincipal == null)
                return false;

            var groups = userPrincipal.GetAuthorizationGroups();
            return groups.Any(g => g.Name?.Equals(groupName, StringComparison.OrdinalIgnoreCase) == true);
        }
        catch
        {
            return false;
        }
    }

    private PrincipalContext CreatePrincipalContext()
    {
        var serverPort = $"{_server}:{_port}";
        var contextOptions = _useSsl ? ContextOptions.SecureSocketLayer : ContextOptions.Negotiate;
        return new PrincipalContext(ContextType.Domain, serverPort, _searchBase, contextOptions);
    }

    private static string? GetProperty(UserPrincipal userPrincipal, string propertyName)
    {
        try
        {
            if (userPrincipal.GetUnderlyingObject() is System.DirectoryServices.DirectoryEntry directoryEntry)
            {
                return directoryEntry.Properties[propertyName]?.Value?.ToString();
            }
        }
        catch
        {
            // Ignora erros ao obter propriedades
        }
        return null;
    }
}
