using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

public enum UserRole
{
    Operator = 1, // Vận hành: xem Auto, Alarm, Record Data
    Engineer = 2, // Kỹ thuật: thêm Manual, I/O, Connection
    Admin = 3,  // Quản trị: toàn quyền + quản lý tài khoản / Setting
}

public class UserAccount
{
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public UserRole Role { get; set; }
}

public static class AuthManager
{
    private static readonly string FilePath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.txt");

    public static UserAccount CurrentUser { get; private set; }

    public static bool IsLoggedIn => CurrentUser != null;

    public static string HashPassword(string password)
    {
        using (var sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? string.Empty));
            return Convert.ToBase64String(bytes);
        }
    }

    public static List<UserAccount> LoadUsers()
    {
        if (!File.Exists(FilePath))
        {
            var defaultUsers = new List<UserAccount>
            {
                new UserAccount { Username = "Admin", PasswordHash ="123456", Role = UserRole.Admin },
                new UserAccount { Username = "Engineer", PasswordHash = "1234", Role = UserRole.Engineer },
                new UserAccount { Username = "Operator", PasswordHash = "123", Role = UserRole.Operator }

            };
            SaveUsers(defaultUsers);
            return defaultUsers;

        }

        var result = new List<UserAccount>();
        foreach (string line in File.ReadAllLines(FilePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split('|');
            if (parts.Length < 3) continue;

            UserRole role;
            if (!Enum.TryParse(parts[2], out role))
            {
                role = UserRole.Operator;
            }

            result.Add(new UserAccount
            {
                Username = parts[0],
                PasswordHash = parts[1],
                Role = role
            });
        }
        return result;
    }

    public static bool ThemTaiKhoan(string username, string password, UserRole role)
    {
        var users = LoadUsers();
        if (users.Any(u => string.Equals(u.Username, username?.Trim(), StringComparison.OrdinalIgnoreCase)))
            return false;

        users.Add(new UserAccount { Username = username.Trim(), PasswordHash = password, Role = role });
        SaveUsers(users);
        return true;
    }

    public static void DebugCurrentUser(string context = "")
    {
        if (CurrentUser == null)
        {
            System.Diagnostics.Debug.WriteLine($"---> [AUTH DEBUG] ({context}): Chưa có tài khoản nào đăng nhập (CurrentUser = null)");
        }
        else
        {
            System.Diagnostics.Debug.WriteLine(
                $"---> [AUTH DEBUG] ({context}): User = '{CurrentUser.Username}' | Role = {CurrentUser.Role} ({(int)CurrentUser.Role})");
        }
    }


    public static void SaveUsers(List<UserAccount> users)
    {
        var lines = users.Select(u => $"{u.Username}|{u.PasswordHash}|{(int)u.Role}");
        File.WriteAllLines(FilePath, lines);
    }

    public static bool Login(string username, string password)
    {
        //string userClean = (username ?? string.Empty).Trim();
        //if (string.IsNullOrEmpty(userClean)) return false;

        //string hash = HashPassword(password);
        //var users = LoadUsers();

        //var found = users.FirstOrDefault(u =>
        //    string.Equals(u.Username, userClean, StringComparison.OrdinalIgnoreCase) &&
        //    u.PasswordHash == hash);

        //if (found == null) return false;

        //CurrentUser = found;
        //return true;

        var users = LoadUsers();
        var found = users.FirstOrDefault(u =>
            string.Equals(u.Username, username?.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.PasswordHash == password);

        if (found == null) return false;

        CurrentUser = found;
        return true;
    }

    public static void Logout()
    {
        CurrentUser = null;
    }

    public static bool HasRole(UserRole minRole)
    {
        if (CurrentUser == null) return false;
        return (int)CurrentUser.Role >= (int)minRole;
    }

    public static bool DoiMatKhau(string username, string matKhauCu, string matKhauMoi)
    {
        var users = LoadUsers();
        var found = users.FirstOrDefault(u =>
            string.Equals(u.Username, username?.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.PasswordHash == matKhauCu);

        if (found == null) return false;

        found.PasswordHash = matKhauMoi;
        SaveUsers(users);
        return true;
    }
}
