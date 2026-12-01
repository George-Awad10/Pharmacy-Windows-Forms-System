using Microsoft.EntityFrameworkCore;
using PharmacyPOS.Data;
using PharmacyPOS.Forms;
using PharmacyPOS.Models;

namespace PharmacyPOS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            if (!TestDatabaseConnection()) return;
            EnsureAdminExists();

            Application.Run(new LoginForm());
        }

        private static bool TestDatabaseConnection()
        {
            try
            {
                using var context = new AppDbContext();
                context.Database.OpenConnection();
                context.Database.CloseConnection();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ سبب الفشل الحقيقي:\n\n{ex.Message}\n\n{ex.InnerException?.Message}",
                    "تفاصيل خطأ الاتصال",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        

        /// <summary>
        /// يتأكد إن مستخدم admin موجود وكلمة مروره صح.
        /// لو مش موجود أو الـ hash تالف — يعمله reset تلقائي.
        /// </summary>
        private static void EnsureAdminExists()
        {
            try
            {
                using var context = new AppDbContext();

                var admin = context.Users.FirstOrDefault(u => u.Username == "admin");

                if (admin == null)
                {
                    // مفيش admin خالص — اعمله
                    context.Users.Add(new User
                    {
                        Username  = "admin",
                        Password  = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                        FullName  = "مدير النظام",
                        Role      = "Admin",
                        IsActive  = true,
                        CreatedAt = DateTime.Now
                    });
                    context.SaveChanges();
                    return;
                }

                // Admin موجود — تحقق إن الـ hash شغال
                bool hashValid = false;
                try
                {
                    hashValid = BCrypt.Net.BCrypt.Verify("Admin@123", admin.Password);
                }
                catch
                {
                    hashValid = false;
                }

                // لو الـ hash تالف أو PENDING أو مش BCrypt — أعد توليده
                if (!hashValid && (!admin.Password.StartsWith("$2") || admin.Password == "PENDING_HASH"))
                {
                    admin.Password = BCrypt.Net.BCrypt.HashPassword("Admin@123");
                    admin.IsActive = true;
                    context.SaveChanges();
                }
            }
            catch
            {
                // لو فشل EnsureAdmin — البرنامج يكمل وتظهر رسالة عند المحاولة
            }
        }
    }
}
