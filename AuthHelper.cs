using System.IO;

namespace ExamSystem
{
    public static class AuthHelper
    {
        public static bool ValidateFields(string username, string password, string role)
        {
            return !(string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role));
        }

        public static bool IsUserExists(string csvPath, string username)
        {
            if (!File.Exists(csvPath))
                return false;

            var lines = File.ReadAllLines(csvPath);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 3 && parts[0] == username)
                    return true;
            }
            return false;
        }
    }
}
