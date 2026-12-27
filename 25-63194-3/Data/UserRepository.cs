using System;
using System.Data;
using System.Data.SqlClient;
using BazaarHub.Models;
using BazaarHub.Utils;

namespace BazaarHub.Data
{
    /// <summary>
    /// All parameterized SQL operations for Users and Shops live in this repository.
    /// Forms never write SQL directly.
    /// </summary>
    public sealed class UserRepository
    {
        public User Login(string username, string password, out string error)
        {
            error = "";
            string sql = @"SELECT u.UserId, u.FullName, u.Username, u.Email, u.Role, u.Status,
                                  s.ShopId, s.ShopName, s.Location
                           FROM dbo.Users u
                           LEFT JOIN dbo.Shops s ON s.OwnerId = u.UserId
                           WHERE u.Username = @username AND u.PasswordHash = @hash;";

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@hash", PasswordHasher.Hash(password));
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        error = "Wrong username or password.";
                        return null;
                    }

                    string status = reader["Status"].ToString();
                    if (status == "Pending")
                    {
                        error = "Your account is waiting for Super Admin approval.";
                        return null;
                    }
                    if (status == "Suspended")
                    {
                        error = "Your account has been suspended. Contact the Super Admin.";
                        return null;
                    }

                    int id = (int)reader["UserId"];
                    string name = reader["FullName"].ToString();
                    string login = reader["Username"].ToString();
                    string email = reader["Email"].ToString();
                    string role = reader["Role"].ToString();

                    if (role == "SuperAdmin")
                        return new SuperAdmin(id, name, login, email);

                    if (role == "ShopOwner")
                    {
                        int shopId = reader["ShopId"] == DBNull.Value ? 0 : (int)reader["ShopId"];
                        string shopName = reader["ShopName"] == DBNull.Value ? "N/A" : reader["ShopName"].ToString();
                        string location = reader["Location"] == DBNull.Value ? "N/A" : reader["Location"].ToString();
                        return new ShopOwner(id, name, login, email, shopId, shopName, location);
                    }

                    return new Customer(id, name, login, email);
                }
            }
        }

        public bool UsernameExists(string username)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Users WHERE Username = @username;",
                new SqlParameter("@username", username));
            return Convert.ToInt32(count) > 0;
        }

        public bool EmailExists(string email)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Users WHERE Email = @email;",
                new SqlParameter("@email", email));
            return Convert.ToInt32(count) > 0;
        }

        public int Register(string fullName, string username, string password, string email,
            string phone, string role, string shopName, string location)
        {
            string sql = @"SET XACT_ABORT ON;
                           BEGIN TRANSACTION;
                           INSERT INTO dbo.Users (FullName, Username, PasswordHash, Email, Phone, Role, Status)
                           VALUES (@name, @username, @hash, @email, @phone, @role, @status);
                           DECLARE @newId INT = SCOPE_IDENTITY();
                           IF @role = N'ShopOwner'
                               INSERT INTO dbo.Shops (OwnerId, ShopName, Location)
                               VALUES (@newId, @shop, @location);
                           COMMIT TRANSACTION;
                           SELECT @newId;";

            object newId = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@name", fullName),
                new SqlParameter("@username", username),
                new SqlParameter("@hash", PasswordHasher.Hash(password)),
                new SqlParameter("@email", email),
                new SqlParameter("@phone", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone),
                new SqlParameter("@role", role),
                new SqlParameter("@status", role == "ShopOwner" ? "Pending" : "Active"),
                new SqlParameter("@shop", string.IsNullOrWhiteSpace(shopName) ? (object)DBNull.Value : shopName),
                new SqlParameter("@location", string.IsNullOrWhiteSpace(location) ? (object)DBNull.Value : location));

            return Convert.ToInt32(newId);
        }

        public DataTable GetUsers(string keyword, string roleFilter, string statusFilter)
        {
            if (!(Session.CurrentUser is SuperAdmin))
                throw new UnauthorizedAccessException("Only Super Admin can view all users.");

            string sql = @"SELECT u.UserId, u.FullName, u.Username, u.Email, u.Phone,
                                  u.Role, u.Status, ISNULL(s.ShopName, N'') AS ShopName,
                                  u.CreatedAt
                           FROM dbo.Users u
                           LEFT JOIN dbo.Shops s ON s.OwnerId = u.UserId
                           WHERE (@role = N'All' OR u.Role = @role)
                             AND (@status = N'All' OR u.Status = @status)
                             AND (@kw = N'' OR u.FullName LIKE @pattern
                                            OR u.Username LIKE @pattern
                                            OR u.Email LIKE @pattern)
                           ORDER BY u.UserId;";

            return DbHelper.GetDataTable(sql,
                new SqlParameter("@role", roleFilter),
                new SqlParameter("@status", statusFilter),
                new SqlParameter("@kw", keyword),
                new SqlParameter("@pattern", "%" + keyword + "%"));
        }

        public bool ChangeStatus(int userId, string newStatus)
        {
            if (!(Session.CurrentUser is SuperAdmin))
                return false;

            string sql = @"UPDATE dbo.Users
                           SET Status = @status
                           WHERE UserId = @id
                             AND Role <> N'SuperAdmin'
                             AND Status <> @status;";

            int affected = DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@status", newStatus),
                new SqlParameter("@id", userId));
            return affected == 1;
        }
    }
}
