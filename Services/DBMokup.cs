using AppProject.Models;

namespace AppProject.Services;

public class DBMokup
{
    private static readonly List<AppUser> _users = new()
    {
        new AppUser { FirstName = "Admin", LastName = "User", UserEmail = "admin@mail.com", UserPassword = "admin", Mobile = "0501234567", IsAdmin = true },
        new AppUser { FirstName = "User", LastName = "One", UserEmail = "user1@mail.com", UserPassword = "pass1", Mobile = "0501234568", IsAdmin = false },
        new AppUser { FirstName = "User", LastName = "Two", UserEmail = "user2@mail.com", UserPassword = "pass2", Mobile = "0501234569", IsAdmin = false }
    };

    public bool IsExist(string? uEmail, string? uPass)
    {
        return _users.Any(u => u.UserEmail == uEmail && u.UserPassword == uPass);
    }

    public AppUser? GetUser(string? uEmail, string? uPass)
    {
        return _users.FirstOrDefault(u => u.UserEmail == uEmail && u.UserPassword == uPass);
    }

    public void Add(AppUser user)
    {
        _users.Add(user);
    }

    public List<AppUser> GetAllUsers() => _users.ToList();
}
