using System;
using System.Data;
using System.Data.SqlClient;

namespace ShebaHub.DAL
{
    public class MarketplaceRepository
    {
        public DataTable GetCategories()
        {
            return DbConnection.ExecuteQuery("SELECT CategoryId, CategoryName, Description, IsActive FROM Categories WHERE IsActive = 1");
        }

        public DataTable GetAllCategories()
        {
            return DbConnection.ExecuteQuery("SELECT CategoryId, CategoryName, Description, IsActive FROM Categories ORDER BY CategoryId");
        }

        public void AddCategory(string name, string desc)
        {
            DbConnection.ExecuteNonQuery("INSERT INTO Categories (CategoryName, Description, IsActive) VALUES (@N, @D, 1)",
                new SqlParameter("@N", name), new SqlParameter("@D", desc ?? ""));
        }

        public void ToggleCategory(int categoryId)
        {
            DbConnection.ExecuteNonQuery("UPDATE Categories SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE CategoryId = @Id",
                new SqlParameter("@Id", categoryId));
        }
        public DataTable GetProviderServices(int providerId)
        {
            string sql = @"
                SELECT s.ServiceId, s.ServiceTitle, c.CategoryName, s.BasePrice, s.DailySlots, s.MinSlotsAlert,
                       CASE WHEN s.DailySlots < s.MinSlotsAlert THEN 'Low Slot Alert!' ELSE 'Healthy' END AS SlotStatus,
                       s.Description, s.IsAvailable
                FROM Services s
                JOIN Categories c ON s.CategoryId = c.CategoryId
                WHERE s.ProviderId = @Pid";
            return DbConnection.ExecuteQuery(sql, new SqlParameter("@Pid", providerId));
        }

        public void AddService(int providerId, int categoryId, string title, decimal price, int slots, int minAlert, string desc)
        {
            string sql = @"
                INSERT INTO Services (ProviderId, CategoryId, ServiceTitle, BasePrice, DailySlots, MinSlotsAlert, Description, IsAvailable)
                VALUES (@Pid, @Cid, @Title, @Price, @Slots, @MinAlert, @Desc, 1)";
            DbConnection.ExecuteNonQuery(sql,
                new SqlParameter("@Pid", providerId),
                new SqlParameter("@Cid", categoryId),
                new SqlParameter("@Title", title),
                new SqlParameter("@Price", price),
                new SqlParameter("@Slots", slots),
                new SqlParameter("@MinAlert", minAlert),
                new SqlParameter("@Desc", desc ?? ""));
        }

        public void UpdateService(int serviceId, int providerId, string title, decimal price, int slots, string desc)
        {
            string sql = @"
                UPDATE Services SET ServiceTitle = @Title, BasePrice = @Price, DailySlots = @Slots, Description = @Desc
                WHERE ServiceId = @Sid AND ProviderId = @Pid";
            DbConnection.ExecuteNonQuery(sql,
                new SqlParameter("@Title", title),
                new SqlParameter("@Price", price),
                new SqlParameter("@Slots", slots),
                new SqlParameter("@Desc", desc ?? ""),
                new SqlParameter("@Sid", serviceId),
                new SqlParameter("@Pid", providerId));
        }

        public void UpdateServiceSlots(int serviceId, int providerId, int slots, int minAlert)
        {
            string sql = @"
                UPDATE Services SET DailySlots = @Slots, MinSlotsAlert = @MinAlert
                WHERE ServiceId = @Sid AND ProviderId = @Pid";
            DbConnection.ExecuteNonQuery(sql,
                new SqlParameter("@Slots", slots),
                new SqlParameter("@MinAlert", minAlert),
                new SqlParameter("@Sid", serviceId),
                new SqlParameter("@Pid", providerId));
        }

        public void DeleteService(int serviceId, int providerId)
        {
            DbConnection.ExecuteNonQuery("DELETE FROM Services WHERE ServiceId = @Sid AND ProviderId = @Pid",
                new SqlParameter("@Sid", serviceId), new SqlParameter("@Pid", providerId));
        }

        public DataTable GetProviderEarnings(int providerId)
        {
            string sql = @"
                SELECT o.OrderId, u.FullName AS Customer, s.ServiceTitle, o.OrderDate, oi.Quantity, oi.UnitPrice,
                       oi.Subtotal, ROUND(oi.Subtotal * (1 - sp.CommissionRate / 100.0), 2) AS NetEarned
                FROM OrderItems oi
                JOIN Orders o ON oi.OrderId = o.OrderId
                JOIN Users u ON o.CustomerId = u.UserId
                JOIN Services s ON oi.ServiceId = s.ServiceId
                JOIN ServiceProviders sp ON oi.ProviderId = sp.ProviderId
                WHERE oi.ProviderId = @Pid
                ORDER BY o.OrderDate DESC";
            return DbConnection.ExecuteQuery(sql, new SqlParameter("@Pid", providerId));
        }

        public DataTable GetPlatformSalesSummary()
        {
            string sql = @"
                SELECT sp.ProviderId, sp.BusinessName, COUNT(DISTINCT oi.OrderId) AS TotalOrders,
                       ISNULL(SUM(oi.Subtotal), 0) AS GrossSales,
                       sp.CommissionRate,
                       ISNULL(ROUND(SUM(oi.Subtotal * (sp.CommissionRate / 100.0)), 2), 0) AS CommissionEarned
                FROM ServiceProviders sp
                LEFT JOIN OrderItems oi ON sp.ProviderId = oi.ProviderId
                GROUP BY sp.ProviderId, sp.BusinessName, sp.CommissionRate";
            return DbConnection.ExecuteQuery(sql);
        }

        public DataTable GetRecentPlatformBookings()
        {
            string sql = @"
                SELECT TOP 25 o.OrderId, u.FullName AS Customer, sp.BusinessName AS ServiceProvider,
                       s.ServiceTitle, oi.Subtotal AS Amount,
                       ROUND(oi.Subtotal * (sp.CommissionRate / 100.0), 2) AS Commission,
                       o.OrderStatus AS Status
                FROM OrderItems oi
                JOIN Orders o ON oi.OrderId = o.OrderId
                JOIN Users u ON o.CustomerId = u.UserId
                JOIN Services s ON oi.ServiceId = s.ServiceId
                JOIN ServiceProviders sp ON oi.ProviderId = sp.ProviderId
                ORDER BY o.OrderDate DESC";
            return DbConnection.ExecuteQuery(sql);
        }
        public DataTable GetOpenJobs(string area = "All")
        {
            string sql = @"
                SELECT j.JobId, j.JobTitle, c.CategoryName, j.ServiceArea, j.BudgetMin, j.BudgetMax, j.PreferredDate, j.Status,
                       COUNT(b.BidId) AS TotalBids
                FROM OpenJobs j
                JOIN Categories c ON j.CategoryId = c.CategoryId
                LEFT JOIN JobBids b ON j.JobId = b.JobId
                WHERE j.Status = 'Open' AND (@Area = 'All' OR j.ServiceArea = @Area)
                GROUP BY j.JobId, j.JobTitle, c.CategoryName, j.ServiceArea, j.BudgetMin, j.BudgetMax, j.PreferredDate, j.Status";
            return DbConnection.ExecuteQuery(sql, new SqlParameter("@Area", area ?? "All"));
        }

        public DataTable GetProviderBids(int providerId)
        {
            string sql = @"
                SELECT b.BidId, j.JobTitle, j.ServiceArea, b.BidAmount, b.EstimatedHours, b.ProposalNote, b.BidStatus, b.CreatedAt
                FROM JobBids b
                JOIN OpenJobs j ON b.JobId = j.JobId
                WHERE b.ProviderId = @Pid
                ORDER BY b.CreatedAt DESC";
            return DbConnection.ExecuteQuery(sql, new SqlParameter("@Pid", providerId));
        }

        public void SubmitBid(int jobId, int providerId, decimal amount, int hours, string note)
        {
            string sql = @"
                INSERT INTO JobBids (JobId, ProviderId, BidAmount, EstimatedHours, ProposalNote, BidStatus)
                VALUES (@Jid, @Pid, @Amt, @Hrs, @Note, 'Pending')";
            DbConnection.ExecuteNonQuery(sql,
                new SqlParameter("@Jid", jobId),
                new SqlParameter("@Pid", providerId),
                new SqlParameter("@Amt", amount),
                new SqlParameter("@Hrs", hours),
                new SqlParameter("@Note", note));
        }

        public void PostOpenJob(int customerId, int categoryId, string title, string desc, string area, decimal minB, decimal maxB, DateTime prefDate)
        {
            string sql = @"
                INSERT INTO OpenJobs (CustomerId, CategoryId, JobTitle, JobDescription, ServiceArea, BudgetMin, BudgetMax, PreferredDate, Status)
                VALUES (@Cid, @CatId, @Title, @Desc, @Area, @MinB, @MaxB, @PDate, 'Open')";
            DbConnection.ExecuteNonQuery(sql,
                new SqlParameter("@Cid", customerId),
                new SqlParameter("@CatId", categoryId),
                new SqlParameter("@Title", title),
                new SqlParameter("@Desc", desc),
                new SqlParameter("@Area", area),
                new SqlParameter("@MinB", minB),
                new SqlParameter("@MaxB", maxB),
                new SqlParameter("@PDate", prefDate.Date));
        }

        public DataTable GetCustomerJobsWithBids(int customerId)
        {
            string sql = @"
                SELECT j.JobId, j.JobTitle, j.Status AS JobStatus, b.BidId, sp.BusinessName AS Provider,
                       b.BidAmount, b.EstimatedHours, b.ProposalNote, b.BidStatus
                FROM OpenJobs j
                LEFT JOIN JobBids b ON j.JobId = b.JobId
                LEFT JOIN ServiceProviders sp ON b.ProviderId = sp.ProviderId
                WHERE j.CustomerId = @Cid
                ORDER BY j.CreatedAt DESC";
            return DbConnection.ExecuteQuery(sql, new SqlParameter("@Cid", customerId));
        }

        public void AcceptBid(int bidId, int jobId)
        {
            DbConnection.ExecuteNonQuery("UPDATE JobBids SET BidStatus = 'Accepted' WHERE BidId = @BidId", new SqlParameter("@BidId", bidId));
            DbConnection.ExecuteNonQuery("UPDATE JobBids SET BidStatus = 'Rejected' WHERE JobId = @JobId AND BidId <> @BidId",
                new SqlParameter("@JobId", jobId), new SqlParameter("@BidId", bidId));
            DbConnection.ExecuteNonQuery("UPDATE OpenJobs SET Status = 'Assigned' WHERE JobId = @JobId", new SqlParameter("@JobId", jobId));
        }
        public DataTable GetActiveOffers()
        {
            string sql = @"
                SELECT o.OfferId, o.ServiceId, o.OfferTitle, s.ServiceTitle, sp.BusinessName, s.BasePrice,
                       o.DiscountPercent, ROUND(s.BasePrice * (1 - o.DiscountPercent / 100.0), 2) AS OfferPrice,
                       o.StartDate, o.EndDate
                FROM Offers o
                JOIN Services s ON o.ServiceId = s.ServiceId
                JOIN ServiceProviders sp ON s.ProviderId = sp.ProviderId
                WHERE o.EndDate >= CAST(GETDATE() AS DATE)
                ORDER BY o.EndDate ASC";
            return DbConnection.ExecuteQuery(sql);
        }

        public DataTable GetProviderOffers(int providerId)
        {
            string sql = @"
                SELECT o.OfferId, o.OfferTitle, s.ServiceTitle, o.DiscountPercent, o.StartDate, o.EndDate
                FROM Offers o
                JOIN Services s ON o.ServiceId = s.ServiceId
                WHERE s.ProviderId = @Pid
                ORDER BY o.EndDate DESC";
            return DbConnection.ExecuteQuery(sql, new SqlParameter("@Pid", providerId));
        }

        public void CreateOffer(int serviceId, string title, decimal discountPct, DateTime startDate, DateTime endDate)
        {
            string sql = @"
                INSERT INTO Offers (ServiceId, OfferTitle, DiscountPercent, StartDate, EndDate)
                VALUES (@Sid, @Title, @Pct, @Start, @End)";
            DbConnection.ExecuteNonQuery(sql,
                new SqlParameter("@Sid", serviceId),
                new SqlParameter("@Title", title),
                new SqlParameter("@Pct", discountPct),
                new SqlParameter("@Start", startDate.Date),
                new SqlParameter("@End", endDate.Date));
        }

        public void DeleteOffer(int offerId)
        {
            DbConnection.ExecuteNonQuery("DELETE FROM Offers WHERE OfferId = @Id", new SqlParameter("@Id", offerId));
        }
        public DataTable SearchServices(string keyword, string category, decimal maxPrice, string area, double minRating)
        {
            string sql = @"
                SELECT s.ServiceId, s.ServiceTitle, s.Description, c.CategoryName, sp.ProviderId, sp.BusinessName, sp.ServiceArea,
                       s.BasePrice, s.DailySlots,
                       ISNULL(ROUND(AVG(CAST(r.Rating AS FLOAT)), 1), 5.0) AS AvgRating
                FROM Services s
                JOIN ServiceProviders sp ON s.ProviderId = sp.ProviderId
                JOIN Categories c ON s.CategoryId = c.CategoryId
                LEFT JOIN Reviews r ON s.ServiceId = r.ServiceId
                WHERE sp.Status = 'Approved' AND s.IsAvailable = 1 AND s.DailySlots > 0
                  AND (@Kw = '' OR s.ServiceTitle LIKE '%' + @Kw + '%' OR s.Description LIKE '%' + @Kw + '%')
                  AND (@Cat = 'All' OR c.CategoryName = @Cat)
                  AND (@Area = 'All' OR sp.ServiceArea = @Area)
                  AND s.BasePrice <= @MaxPrice
                GROUP BY s.ServiceId, s.ServiceTitle, s.Description, c.CategoryName, sp.ProviderId, sp.BusinessName, sp.ServiceArea, s.BasePrice, s.DailySlots
                HAVING ISNULL(AVG(CAST(r.Rating AS FLOAT)), 5.0) >= @MinRating";

            return DbConnection.ExecuteQuery(sql,
                new SqlParameter("@Kw", keyword ?? ""),
                new SqlParameter("@Cat", category ?? "All"),
                new SqlParameter("@Area", area ?? "All"),
                new SqlParameter("@MaxPrice", maxPrice),
                new SqlParameter("@MinRating", minRating));
        }

        public void AddToCart(int customerId, int serviceId, int qty = 1)
        {
            string sql = @"
                IF EXISTS (SELECT 1 FROM Cart WHERE CustomerId = @Cid AND ServiceId = @Sid)
                    UPDATE Cart SET Quantity = Quantity + @Qty WHERE CustomerId = @Cid AND ServiceId = @Sid
                ELSE
                    INSERT INTO Cart (CustomerId, ServiceId, Quantity) VALUES (@Cid, @Sid, @Qty)";
            DbConnection.ExecuteNonQuery(sql,
                new SqlParameter("@Cid", customerId),
                new SqlParameter("@Sid", serviceId),
                new SqlParameter("@Qty", qty));
        }

        public void UpdateCartQuantity(int cartId, int delta)
        {
            DbConnection.ExecuteNonQuery(@"
                UPDATE Cart SET Quantity = Quantity + @D WHERE CartId = @Id AND Quantity + @D > 0",
                new SqlParameter("@D", delta), new SqlParameter("@Id", cartId));
        }

        public DataTable GetCart(int customerId)
        {
            string sql = @"
                SELECT c.CartId, c.ServiceId, s.ServiceTitle, sp.BusinessName, s.BasePrice, c.Quantity,
                       (s.BasePrice * c.Quantity) AS LineTotal
                FROM Cart c
                JOIN Services s ON c.ServiceId = s.ServiceId
                JOIN ServiceProviders sp ON s.ProviderId = sp.ProviderId
                WHERE c.CustomerId = @Cid";
            return DbConnection.ExecuteQuery(sql, new SqlParameter("@Cid", customerId));
        }

        public void RemoveFromCart(int cartId)
        {
            DbConnection.ExecuteNonQuery("DELETE FROM Cart WHERE CartId = @Id", new SqlParameter("@Id", cartId));
        }

        public int CheckoutCart(int customerId, string paymentMethod)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var cmdTotal = new SqlCommand(@"
                            SELECT ISNULL(SUM(c.Quantity * s.BasePrice), 0)
                            FROM Cart c JOIN Services s ON c.ServiceId = s.ServiceId
                            WHERE c.CustomerId = @Cid", conn, tx);
                        cmdTotal.Parameters.AddWithValue("@Cid", customerId);
                        decimal total = Convert.ToDecimal(cmdTotal.ExecuteScalar());
                        if (total <= 0) throw new InvalidOperationException("Your cart is empty.");

                        decimal commission = Math.Round(total * 0.10m, 2);
                        var cmdOrder = new SqlCommand(@"
                            INSERT INTO Orders (CustomerId, TotalAmount, PlatformCommission, PaymentMethod, OrderStatus)
                            VALUES (@Cid, @Tot, @Comm, @Pay, 'Confirmed');
                            SELECT SCOPE_IDENTITY();", conn, tx);
                        cmdOrder.Parameters.AddWithValue("@Cid", customerId);
                        cmdOrder.Parameters.AddWithValue("@Tot", total);
                        cmdOrder.Parameters.AddWithValue("@Comm", commission);
                        cmdOrder.Parameters.AddWithValue("@Pay", paymentMethod);
                        int orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());

                        var cmdItems = new SqlCommand(@"
                            INSERT INTO OrderItems (OrderId, ServiceId, ProviderId, Quantity, UnitPrice)
                            SELECT @Oid, c.ServiceId, s.ProviderId, c.Quantity, s.BasePrice
                            FROM Cart c JOIN Services s ON c.ServiceId = s.ServiceId
                            WHERE c.CustomerId = @Cid", conn, tx);
                        cmdItems.Parameters.AddWithValue("@Oid", orderId);
                        cmdItems.Parameters.AddWithValue("@Cid", customerId);
                        cmdItems.ExecuteNonQuery();

                        var cmdSlots = new SqlCommand(@"
                            UPDATE s SET s.DailySlots = s.DailySlots - c.Quantity
                            FROM Services s JOIN Cart c ON s.ServiceId = c.ServiceId
                            WHERE c.CustomerId = @Cid AND s.DailySlots >= c.Quantity", conn, tx);
                        cmdSlots.Parameters.AddWithValue("@Cid", customerId);
                        cmdSlots.ExecuteNonQuery();

                        var cmdClear = new SqlCommand("DELETE FROM Cart WHERE CustomerId = @Cid", conn, tx);
                        cmdClear.Parameters.AddWithValue("@Cid", customerId);
                        cmdClear.ExecuteNonQuery();

                        tx.Commit();
                        return orderId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable GetOrderHistory(int customerId)
        {
            string sql = @"
                SELECT OrderId, OrderDate, TotalAmount, PaymentMethod, OrderStatus
                FROM Orders WHERE CustomerId = @Cid ORDER BY OrderDate DESC";
            return DbConnection.ExecuteQuery(sql, new SqlParameter("@Cid", customerId));
        }

        public DataTable GetOrderItems(int orderId)
        {
            string sql = @"
                SELECT oi.OrderItemId, s.ServiceTitle, sp.BusinessName, oi.Quantity, oi.UnitPrice, oi.Subtotal
                FROM OrderItems oi
                JOIN Services s ON oi.ServiceId = s.ServiceId
                JOIN ServiceProviders sp ON oi.ProviderId = sp.ProviderId
                WHERE oi.OrderId = @Oid";
            return DbConnection.ExecuteQuery(sql, new SqlParameter("@Oid", orderId));
        }

        public void AddReview(int customerId, int serviceId, int providerId, int rating, string comment)
        {
            string sql = @"
                INSERT INTO Reviews (CustomerId, ServiceId, ProviderId, Rating, Comment)
                VALUES (@Cid, @Sid, @Pid, @Rat, @Cmt)";
            DbConnection.ExecuteNonQuery(sql,
                new SqlParameter("@Cid", customerId),
                new SqlParameter("@Sid", serviceId),
                new SqlParameter("@Pid", providerId),
                new SqlParameter("@Rat", rating),
                new SqlParameter("@Cmt", comment ?? ""));
        }

        public DataTable GetServiceReviews(int serviceId)
        {
            return DbConnection.ExecuteQuery(@"
                SELECT u.FullName AS Customer, r.Rating, r.Comment, r.ReviewDate
                FROM Reviews r
                JOIN Users u ON r.CustomerId = u.UserId
                WHERE r.ServiceId = @Sid
                ORDER BY r.ReviewDate DESC", new SqlParameter("@Sid", serviceId));
        }

        public DataTable GetProviderReviews(int providerId)
        {
            return DbConnection.ExecuteQuery(@"
                SELECT r.ReviewId, u.FullName AS Customer, s.ServiceTitle, r.Rating, r.Comment, r.ReviewDate
                FROM Reviews r
                JOIN Users u ON r.CustomerId = u.UserId
                JOIN Services s ON r.ServiceId = s.ServiceId
                WHERE r.ProviderId = @Pid
                ORDER BY r.ReviewDate DESC", new SqlParameter("@Pid", providerId));
        }

        public DataTable GetAllReviews(int minRating = 0)
        {
            return DbConnection.ExecuteQuery(@"
                SELECT r.ReviewId, u.FullName AS Customer, s.ServiceTitle, sp.BusinessName, r.Rating, r.Comment, r.ReviewDate
                FROM Reviews r
                JOIN Users u ON r.CustomerId = u.UserId
                JOIN Services s ON r.ServiceId = s.ServiceId
                JOIN ServiceProviders sp ON r.ProviderId = sp.ProviderId
                WHERE (@Min = 0 OR r.Rating <= @Min)
                ORDER BY r.ReviewDate DESC", new SqlParameter("@Min", minRating));
        }

        public void DeleteReview(int reviewId)
        {
            DbConnection.ExecuteNonQuery("DELETE FROM Reviews WHERE ReviewId = @Id", new SqlParameter("@Id", reviewId));
        }
    }
}
