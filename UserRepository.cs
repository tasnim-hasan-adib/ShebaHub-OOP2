using System;
using System.Data;
using System.Data.SqlClient;
using ShebaHub.Models;

namespace ShebaHub.DAL
{
    public class UserRepository
    {
        public User Authenticate(string email, string password)
        {
            string sql = @"
                SELECT u.UserId, u.FullName, u.Email, u.Phone, u.Address, u.Area, u.UserType, u.Status,
                       sp.ProviderId, sp.BusinessName, sp.Status AS ProviderStatus
                FROM Users u
                LEFT JOIN ServiceProviders sp ON u.UserId = sp.OwnerId
                WHERE u.Email = @Email AND u.PasswordHash = @Password";

            DataTable dt = DbConnection.ExecuteQuery(sql,
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password));

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            string status = r["Status"].ToString();
            if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Account is currently '{status}'. Contact Super Admin.");

            string userType = r["UserType"].ToString();
            User user;
            if (userType == "SuperAdmin")
            {
                user = new SuperAdminUser();
            }
            else if (userType == "Admin")
            {
                if (r["ProviderId"] == DBNull.Value)
                    throw new InvalidOperationException("Provider profile not found.");
                string pStatus = r["ProviderStatus"].ToString();
                if (!pStatus.Equals("Approved", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"Your Provider account is '{pStatus}'. Wait for Super Admin approval.");

                user = new AdminUser
                {
                    ProviderId = Convert.ToInt32(r["ProviderId"]),
                    BusinessName = r["BusinessName"].ToString(),
                    ProviderStatus = pStatus
                };
            }
            else
            {
                user = new CustomerUser();
            }

            user.UserId = Convert.ToInt32(r["UserId"]);
            user.FullName = r["FullName"].ToString();
            user.Email = r["Email"].ToString();
            user.Phone = r["Phone"].ToString();
            user.Address = r["Address"].ToString();
            user.Area = r["Area"].ToString();
            user.Status = status;
            return user;
        }

        public void RegisterUser(string fullName, string email, string password, string phone, string address, string area, string userType, string businessName = null, int categoryId = 1)
        {
            string userStatus = userType == "Admin" ? "Pending" : "Active";
            string insertUser = @"
                INSERT INTO Users (FullName, Email, PasswordHash, Phone, Address, Area, UserType, Status)
                VALUES (@FullName, @Email, @Password, @Phone, @Address, @Area, @UserType, @Status);
                SELECT SCOPE_IDENTITY();";

            object newIdObj = DbConnection.ExecuteScalar(insertUser,
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@Address", address),
                new SqlParameter("@Area", area),
                new SqlParameter("@UserType", userType),
                new SqlParameter("@Status", userStatus));

            if (userType == "Admin")
            {
                int ownerId = Convert.ToInt32(newIdObj);
                string insertProv = @"
                    INSERT INTO ServiceProviders (OwnerId, BusinessName, PrimaryCategoryId, ServiceArea, ContactPhone, Status)
                    VALUES (@OwnerId, @BizName, @CatId, @Area, @Phone, 'Pending')";
                DbConnection.ExecuteNonQuery(insertProv,
                    new SqlParameter("@OwnerId", ownerId),
                    new SqlParameter("@BizName", string.IsNullOrWhiteSpace(businessName) ? fullName + " Services" : businessName),
                    new SqlParameter("@CatId", categoryId),
                    new SqlParameter("@Area", area),
                    new SqlParameter("@Phone", phone));
            }
        }

        public DataTable GetAllUsers(string userTypeFilter = "All", string search = "")
        {
            string sql = @"
                SELECT UserId, FullName, Email, Phone, Area, UserType, Status, CreatedAt
                FROM Users
                WHERE (@Type = 'All' OR UserType = @Type)
                  AND (@Search = '' OR FullName LIKE '%' + @Search + '%' OR Email LIKE '%' + @Search + '%')
                ORDER BY UserId DESC";
            return DbConnection.ExecuteQuery(sql,
                new SqlParameter("@Type", userTypeFilter ?? "All"),
                new SqlParameter("@Search", search ?? ""));
        }

        public void UpdateUserStatus(int userId, string newStatus)
        {
            DbConnection.ExecuteNonQuery("UPDATE Users SET Status = @St WHERE UserId = @Uid",
                new SqlParameter("@St", newStatus),
                new SqlParameter("@Uid", userId));
        }

        public void UpdateUserProfile(int userId, string fullName, string phone, string address, string area)
        {
            string sql = @"
                UPDATE Users
                SET FullName = @Name, Phone = @Phone, Address = @Addr, Area = @Area
                WHERE UserId = @Uid";
            DbConnection.ExecuteNonQuery(sql,
                new SqlParameter("@Name", fullName),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@Addr", address),
                new SqlParameter("@Area", area),
                new SqlParameter("@Uid", userId));
        }

        public void UpdateProviderDetails(int providerId, string businessName, string serviceArea, string phone)
        {
            DbConnection.ExecuteNonQuery(@"
                UPDATE ServiceProviders
                SET BusinessName = @Biz, ServiceArea = @Area, ContactPhone = @Phone
                WHERE ProviderId = @Pid",
                new SqlParameter("@Biz", businessName),
                new SqlParameter("@Area", serviceArea),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@Pid", providerId));
        }

        public DataTable GetAllProviders(string search = "", string statusFilter = "All")
        {
            string sql = @"
                SELECT sp.ProviderId, sp.BusinessName, u.FullName AS OwnerName, c.CategoryName,
                       sp.ServiceArea, sp.CommissionRate, sp.Status,
                       ISNULL(ROUND(AVG(CAST(r.Rating AS FLOAT)), 2), 0) AS AvgRating
                FROM ServiceProviders sp
                JOIN Users u ON sp.OwnerId = u.UserId
                JOIN Categories c ON sp.PrimaryCategoryId = c.CategoryId
                LEFT JOIN Reviews r ON sp.ProviderId = r.ProviderId
                WHERE (@Search = '' OR sp.BusinessName LIKE '%' + @Search + '%' OR u.FullName LIKE '%' + @Search + '%')
                  AND (@Status = 'All' OR sp.Status = @Status)
                GROUP BY sp.ProviderId, sp.BusinessName, u.FullName, c.CategoryName, sp.ServiceArea, sp.CommissionRate, sp.Status";
            return DbConnection.ExecuteQuery(sql,
                new SqlParameter("@Search", search ?? ""),
                new SqlParameter("@Status", statusFilter ?? "All"));
        }

        public void UpdateProviderStatus(int providerId, string newStatus)
        {
            string userStatus = newStatus == "Approved" ? "Active" : newStatus;
            DbConnection.ExecuteNonQuery("UPDATE ServiceProviders SET Status = @St WHERE ProviderId = @Pid",
                new SqlParameter("@St", newStatus),
                new SqlParameter("@Pid", providerId));
            DbConnection.ExecuteNonQuery("UPDATE Users SET Status = @St WHERE UserId = (SELECT OwnerId FROM ServiceProviders WHERE ProviderId = @Pid)",
                new SqlParameter("@St", userStatus),
                new SqlParameter("@Pid", providerId));
        }

        public void UpdateProviderCommission(int providerId, decimal rate)
        {
            DbConnection.ExecuteNonQuery("UPDATE ServiceProviders SET CommissionRate = @Rate WHERE ProviderId = @Pid",
                new SqlParameter("@Rate", rate),
                new SqlParameter("@Pid", providerId));
        }

        public DataTable GetLowRatedProviders(double threshold = 2.5)
        {
            string sql = @"
                SELECT sp.ProviderId, sp.BusinessName, COUNT(r.ReviewId) AS TotalReviews,
                       ROUND(AVG(CAST(r.Rating AS FLOAT)), 2) AS AvgRating, sp.Status
                FROM ServiceProviders sp
                JOIN Reviews r ON sp.ProviderId = r.ProviderId
                GROUP BY sp.ProviderId, sp.BusinessName, sp.Status
                HAVING AVG(CAST(r.Rating AS FLOAT)) < @Threshold";
            return DbConnection.ExecuteQuery(sql, new SqlParameter("@Threshold", threshold));
        }
    }
}
