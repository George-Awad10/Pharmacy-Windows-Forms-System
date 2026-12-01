using PharmacyPOS.Data;
using PharmacyPOS.Models;

namespace PharmacyPOS.Services
{
    public class UserService
    {
        public User? Login(string username, string password)
        {
            try
            {
                using var context = new AppDbContext();
                var user = context.Users
                    .FirstOrDefault(u => u.Username == username.Trim() && u.IsActive);

                if (user == null) return null;

                // لو الـ hash لسه PENDING — اعمل update وارجع null عشان يجرب تاني
                if (user.Password == "PENDING_HASH" || !user.Password.StartsWith("$2"))
                {
                    user.Password = BCrypt.Net.BCrypt.HashPassword("Admin@123");
                    context.SaveChanges();
                    // بعد الإصلاح، جرب التحقق
                }

                return BCrypt.Net.BCrypt.Verify(password, user.Password) ? user : null;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في الاتصال بقاعدة البيانات:\n{ex.Message}\n\n{ex.InnerException?.Message}");
            }
        }

        public List<User> GetAllUsers()
        {
            using var context = new AppDbContext();
            return context.Users
                .Where(u => u.IsActive)
                .OrderBy(u => u.Role)
                .ThenBy(u => u.FullName)
                .ToList();
        }

        public void AddUser(User user, string plainPassword)
        {
            using var context = new AppDbContext();
            if (context.Users.Any(u => u.Username == user.Username))
                throw new Exception($"اسم المستخدم '{user.Username}' موجود مسبقاً!");
            user.Password  = BCrypt.Net.BCrypt.HashPassword(plainPassword);
            user.CreatedAt = DateTime.Now;
            user.IsActive  = true;
            context.Users.Add(user);
            context.SaveChanges();
        }

        public void UpdateUser(User user, string? newPassword = null)
        {
            using var context = new AppDbContext();
            var existing = context.Users.Find(user.Id)
                ?? throw new Exception("المستخدم غير موجود");
            existing.FullName = user.FullName;
            existing.Role     = user.Role;
            if (!string.IsNullOrEmpty(newPassword))
                existing.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            context.SaveChanges();
        }

        public void DeleteUser(int userId)
        {
            using var context = new AppDbContext();
            var user = context.Users.Find(userId)
                ?? throw new Exception("المستخدم غير موجود");
            if (context.Sales.Any(s => s.UserId == userId))
                throw new Exception("لا يمكن حذف مستخدم له فواتير مسجّلة!");
            user.IsActive = false;
            context.SaveChanges();
        }

        public void ChangePassword(int userId, string oldPassword, string newPassword)
        {
            using var context = new AppDbContext();
            var user = context.Users.Find(userId)
                ?? throw new Exception("المستخدم غير موجود");
            if (!BCrypt.Net.BCrypt.Verify(oldPassword, user.Password))
                throw new Exception("كلمة المرور الحالية غير صحيحة!");
            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            context.SaveChanges();
        }
    }
}
