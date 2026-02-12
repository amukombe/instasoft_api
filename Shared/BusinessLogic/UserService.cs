
using System.Collections.Specialized;
using System.Data;
using Microsoft.Data.SqlClient;
using PaymentsAPI.Interfaces;
using PaymentsAPI.Shared.Classes;

namespace PaymentsAPI.Shared.BusinessLogic
{
    public class UserService: IUserService
    {
        private readonly string _connStr;
        private readonly ErrorHandler errorHandler;

        public UserService(IConfiguration configuration, ErrorHandler _errorHandler)
        {
            // Use your real connection string key here
            _connStr = configuration.GetConnectionString("Constr")
                      ?? throw new InvalidOperationException("Missing connection string: Constr");
            errorHandler = _errorHandler;
        }

        public async Task<(string Result,string UserId, string WalletId)> SaveSystemUserAsync(User user)
        {
            string userId = string.Empty;
            string walletId = string.Empty;
            string result = string.Empty;
            if (user == null) throw new ArgumentNullException(nameof(user));
           
            try
            {
                using var sqlconn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("CreateUser", sqlconn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 40000
                };

                cmd.Parameters.AddWithValue("@FullName", user.FullName);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", (object?)user.PhoneNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Password", HashPassword(user.Password));
                cmd.Parameters.AddWithValue("@RoleId", "3");
                cmd.Parameters.AddWithValue("@IsActive", true);
                cmd.Parameters.AddWithValue("@IsReset", false);
                cmd.Parameters.AddWithValue("@CreatedBy", user.CreatedBy);
                await sqlconn.OpenAsync();

                using var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync()) throw new Exception("CREATE_FAILED");

                 userId = Convert.ToInt32(reader["UserId"]).ToString();
                 walletId = reader["WalletId"].ToString();
                if(!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(walletId))
                      result = "SUCCESS";
                
            }
            catch (Exception ex)
            {
                if (ex is SqlException sqlEx)
                {
                    // Custom RAISERROR / THROW
                    if (sqlEx.Number == 50000 || sqlEx.Number == 50001)
                    {
                        result = sqlEx.Message;
                        if (result.Contains("Email already exists"))
                            result = "Email already exists";
                        if (result.Contains("Phone Number already exists"))
                            result = "Phone Number already used by another account";
                    }
                    errorHandler.LogFileError($"SQL ERROR {sqlEx.Number}: {sqlEx.Message}");
                }
                else
                {
                    result = "Please contact administrator";
                }
                    // Keep your existing logging if you want
                    errorHandler.LogFileError($"METHOD: SaveUser Email: {user?.Email} DATE TIME: {DateTime.Now} EXCEPTION: {ex.Message}");
                
            }

            return (result,userId, walletId);
        }

        public User GetUserAccess(User user)
        {
            User us = new User();
            try
            {
                if (IsUserAvailable(user))
                {

                    DataTable dt = new DataTable();
                    dt = GetUser(user);
                    if (dt.Rows.Count > 0)
                    {
                        if (VerifyHashWithPassword(user.Password, dt.Rows[0]["Password"].ToString()))
                        {
                            bool IsActiveUser = bool.Parse(dt.Rows[0]["IsActive"].ToString());
                            bool IsReset = bool.Parse(dt.Rows[0]["ResetPassword"].ToString());
                            bool IsPExpired = bool.Parse(dt.Rows[0]["PasswordExpired"].ToString());
                            if (IsActiveUser)
                            {
                                if (!IsReset)
                                {

                                    if (dt.Rows.Count > 0)
                                    {
                                       
                                        us.UserId = dt.Rows[0]["Id"].ToString();
                                        us.Email = dt.Rows[0]["Email"].ToString();
                                        us.RoleId = dt.Rows[0]["RoleId"].ToString();
                                        us.FullName = dt.Rows[0]["FullName"].ToString();
                                        us.UserROleName = dt.Rows[0]["RoleId"].ToString().Equals("1") ? "Administrator" : dt.Rows[0]["RoleId"].ToString().Equals("2") ? "Manager" : dt.Rows[0]["RoleId"].ToString().Equals("3") ? "User" : "Un Known";
                                        us.WalletId = dt.Rows[0]["WalletId"].ToString();
                                        us.IsvalidUser = true;
                                        us.Status = "SUCCESS";
                                    }
                                    else
                                    {
                                        us.Status="Invalid username or password supplied";
                                    }
                                }
                                else
                                {
                                    us.Status = "RESETPSWD";
                                }
                            }
                            else
                            {
                                us.Status = "Your account is not active, kindly contact the System administrator";
                            }
                        }
                        else
                        {
                            us.Status="Invalid username or password supplied";
                        }

                    }
                    else
                    {
                       us.Status="User Not Found";
                    }

                }
                else
                {
                    us.Status="Invalid username or password provided";
                }

            }
            catch (Exception ex)
            {
                errorHandler.LogFileError("GetUserAccess Email: " + user.Email + "DATE TIME: " + DateTime.Now + " EXCEPTION: " + ex.Message);
            }

            return us;
        }

        public string HashPassword(string userPassword)
        {
            string passwordHash = string.Empty;
            passwordHash = BCrypt.Net.BCrypt.HashPassword(userPassword);

            return passwordHash;
        }
        public int ResetUser(User user)
        {
            int result = 0;
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection sqlconn = new SqlConnection(_connStr))
                {
                    SqlCommand comm = new SqlCommand("ResetUser", sqlconn);
                    comm.CommandType = CommandType.StoredProcedure;
                    comm.Parameters.AddWithValue("@userid", user.UserId);
                    comm.Parameters.AddWithValue("@password", user.Password);
                    comm.CommandTimeout = 40000;
                    try
                    {
                        //open connection
                        try
                        {
                            if (sqlconn.State == ConnectionState.Closed)
                            {
                                sqlconn.Open();
                            }
                            result = comm.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            errorHandler.LogFileError("METHOD: ResetUser Email: " + user.Email + "DATE TIME: " + DateTime.Now + " EXCEPTION: " + ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        errorHandler.LogFileError(ex.Message);
                    }
                    finally
                    {
                        sqlconn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                errorHandler.LogFileError("METHOD: ResetUser username: " + user.Email + "DATE TIME: " + DateTime.Now + " EXCEPTION: " + ex.Message);
            }
            return result;
        }



        public bool VerifyHashWithPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password,hash);
        }
        
        public bool IsUserAvailable(User user)
        {
            bool available = false;
            DataTable dt = new DataTable();
            try
            {
                dt = GetUser(user);
                if (dt.Rows.Count > 0)
                {
                    available = true;

                }
            }
            catch (Exception ex)
            {
                errorHandler.LogFileError("GetAvailableEvents DATE TIME: " + DateTime.Now + " EXCEPTION: " + ex.Message);
            }
            return available;
        }

        public DataTable GetUser(User user)
        {
            string systemvalue = "";
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection sqlconn = new SqlConnection(_connStr))
                {
                    SqlCommand comm = new SqlCommand("GetUser", sqlconn);
                    comm.CommandType = CommandType.StoredProcedure;
                    comm.Parameters.AddWithValue("@user",user.Email);
                    comm.CommandTimeout = 40000;
                    SqlDataAdapter adapter = new SqlDataAdapter(comm);
                    try
                    {
                        //open connection
                        if (sqlconn.State == ConnectionState.Closed)
                        {
                            sqlconn.Open();
                        }
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        errorHandler.LogFileError("GetUser Email: " + user.Email + "DATE TIME: " + DateTime.Now + " EXCEPTION: " + ex.Message);
                    }
                    finally
                    {
                        sqlconn.Close();
                        adapter.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                errorHandler.LogFileError("GetUser username: " + user.Email + "DATE TIME: " + DateTime.Now + " EXCEPTION: " + ex.Message);
            }
            return dt;
        }

    }
}

