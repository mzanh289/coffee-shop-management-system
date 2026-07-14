using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MangageCoffee.ADO.NET.DAL;
using MangageCoffee.DTO;

namespace MangageCoffee.ADO.NET.BLL
{
    public class UserBLL
    {
        DB_Main db = null;

        public UserBLL() { 
            db = new DB_Main();
        }

        private UserDAL dal = new UserDAL();

        public UserDTO Login(string username, string password)
        {
            string query = "SELECT * FROM Users WHERE Username = @Username AND Password = @Password AND Status = 1";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password)
            };

            DataSet ds = db.ExecuteQueryDataSet(query, CommandType.Text, parameters);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];
                return new UserDTO
                {
                    UserID = Convert.ToInt32(row["UserID"]),
                    Username = row["Username"].ToString(),
                    Password = row["Password"].ToString(),
                    Role = row["Role"].ToString(),
                    Status = Convert.ToBoolean(row["Status"]),
                    Email = row["Email"] == DBNull.Value ? null : row["Email"].ToString()
                };
            }

            UpdateLoginStatus(username);
            return GetLoggedInUser();

        }

        public void UpdateLoginStatus(string username)
        {
            DB_Main db = new DB_Main();
            string error = "";

            SqlConnection conn = db.GetConnection();
            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                // Cập nhật tất cả Status về 0
                SqlCommand cmdReset = new SqlCommand("UPDATE Users SET Status = 0", conn, transaction);
                cmdReset.ExecuteNonQuery();

                // Cập nhật Status = 1 cho user đang đăng nhập
                SqlCommand cmdSet = new SqlCommand("UPDATE Users SET Status = 1 WHERE Username = @Username", conn, transaction);
                cmdSet.Parameters.AddWithValue("@Username", username);
                cmdSet.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
            finally
            {
                conn.Close();
            }
        }

        public UserDTO GetLoggedInUser()
        {
            DB_Main db = new DB_Main();
            string queryUser = "SELECT TOP 1 * FROM Users WHERE Status = 1";

            DataSet ds = db.ExecuteQueryDataSet(queryUser, CommandType.Text, null);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return null;

            DataRow row = ds.Tables[0].Rows[0];
            var user = new UserDTO
            {
                UserID = Convert.ToInt32(row["UserID"]),
                Username = row["Username"].ToString(),
                Role = row["Role"].ToString(),
                Status = Convert.ToBoolean(row["Status"]),
                Email = row["Email"] == DBNull.Value ? null : row["Email"].ToString()
            };

            return GetUserDetails(user);
        }

        public UserDTO GetUserDetails(UserDTO user)
        {
            if (user == null) return null;

            DB_Main db = new DB_Main();
            string query = string.Empty;

            switch (user.Role)
            {
                case "Admin":
                    query = "SELECT AdminID, FullName, Phone, Gender, DateOfBirth, ImagePath, KPI " +
                            "FROM Admins WHERE UserID = @UserID";
                    break;
                case "Customer":
                    query = "SELECT CustomerID, FullName, Phone, Gender, DateOfBirth, ImagePath, " +
                            "TotalOrders, TotalFeedbacks, TotalSpent FROM Customers WHERE UserID = @UserID";
                    break;
                case "Staff":
                    query = "SELECT FullName, Phone, Gender, DateOfBirth, ImagePath, Position, Salary, HireDate " +
                            "FROM Staffs WHERE UserID = @UserID";
                    break;
                default:
                    return user;
            }

            SqlParameter param = new SqlParameter("@UserID", user.UserID);
            DataSet ds = db.ExecuteQueryDataSet(query, CommandType.Text, param);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return user;

            DataRow row = ds.Tables[0].Rows[0];

            user.FullName = row["FullName"] == DBNull.Value ? null : row["FullName"].ToString();
            user.Phone = row["Phone"] == DBNull.Value ? null : row["Phone"].ToString();
            user.Gender = row["Gender"] == DBNull.Value ? null : row["Gender"].ToString();
            user.DateOfBirth = row["DateOfBirth"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(row["DateOfBirth"]);
            user.ImagePath = row["ImagePath"] == DBNull.Value ? null : row["ImagePath"].ToString();

            if (user.Role == "Customer")
            {
                user.CustomerID = row["CustomerID"] == DBNull.Value ? 0 : (int)row["CustomerID"];
                user.TotalOrders = row["TotalOrders"] == DBNull.Value ? (int?)null : (int)row["TotalOrders"];
                user.TotalFeedbacks = row["TotalFeedbacks"] == DBNull.Value ? (int?)null : (int)row["TotalFeedbacks"];
                user.TotalSpent = row["TotalSpent"] == DBNull.Value ? (decimal?)null : (decimal)row["TotalSpent"];
            }
            else if (user.Role == "Staff")
            {
                user.Position = row["Position"] == DBNull.Value ? null : row["Position"].ToString();
                user.Salary = row["Salary"] == DBNull.Value ? (decimal?)null : (decimal)row["Salary"];
                user.HireDate = row["HireDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(row["HireDate"]);
            }
            else if (user.Role == "Admin")
            {
                user.AdminID = row["AdminID"] == DBNull.Value ? 0 : (int)row["AdminID"];
                user.KPI = row["KPI"] == DBNull.Value ? (int?)null : (int)row["KPI"];
            }

            return user;
        }




        public UserDTO GetLoggedInUserInfo()
        {
            UserDTO user = dal.GetLoggedInUser();
            Console.WriteLine($"GetLoggedInUserInfo - KPI: {user?.KPI}"); 
            return user;
        }

        public bool Register(UserDTO user)
        {
            if (dal.IsUsernameTaken(user.Username))
            {
                return false;
            }
            return dal.RegisterUser(user);
        }

        public bool IsUsernameTaken(string username)
        {
            return dal.IsUsernameTaken(username);
        }

        public void SetLoginStatus(string username)
        {
            dal.UpdateLoginStatus(username);
        }

        public void ResetAllUserStatus()
        {
            dal.ResetAllUserStatus();
        }

        public List<StaffDisplayDTO> GetStaffDisplayData()
        {
            return dal.GetStaffDisplayData();
        }

        public List<CustomerDisplayDTO> GetCustomerDisplayData()
        {
            return dal.GetCustomerDisplayData();
        }

        public bool UpdateUser(UserDTO user)
        {
            return dal.UpdateUser(user);
        }

        public void SetUserAvailability(int userId, bool available)
        {
            dal.SetUserAvailability(userId, available);
        }

        public bool AddStaff(UserDTO staff)
        {
            return dal.AddStaff(staff);
        }

        public bool UpdateAdmin(UserDTO admin)
        {
            return dal.UpdateAdmin(admin);
        }

        public bool UpdateCustomer(UserDTO cus)
        {
            return dal.UpdateCustomer(cus);
        }

        public int GetStaffCount()
        {
            return dal.GetStaffCount();
        }

        public int GetCustomerCount()
        {
            return dal.GetCustomerCount();
        }

        public int GetProductCount()
        {
            return dal.GetProductCount();
        }

        public int GetProfitCount()
        {
            return dal.GetProfitCount();
        }
    }

}
