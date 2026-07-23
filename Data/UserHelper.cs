namespace ResturantA.Data
{
    using Microsoft.Data.SqlClient;
    using ResturantA.Models;

    //namespace RestaurantAPI.Data
    //{
        public class UserHelper
        {
            string connectionString = "Data Source=ABDISAMAD\\SQLEXPRESS;Initial Catalog=RestaurantOrderingDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

            SqlConnection con;
            SqlDataReader dr;
            SqlCommand cmd;
            string query;

            // ── GET ALL USERS ─────────────────────────────────────
            public Response GetAllUsers(int userId)
            {
                try
                {
                    List<User> data = new List<User>();
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "SELECT U.UserId, U.FullName, U.Username, U.Email, U.Phone, R.RoleName, U.IsActive FROM Users U JOIN Roles R ON U.RoleId = R.RoleId";
                        query += userId != 0 ? " WHERE U.UserId = " + userId : " ORDER BY U.UserId ASC";
                        cmd = new SqlCommand(query, con);
                        dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                data.Add(new User()
                                {
                                    UserId = Convert.ToInt32(dr["UserId"]),
                                    FullName = dr["FullName"].ToString(),
                                    Username = dr["Username"].ToString(),
                                    Email = dr["Email"].ToString(),
                                    Phone = dr["Phone"].ToString(),
                                    RoleName = dr["RoleName"].ToString(),
                                    IsActive = Convert.ToBoolean(dr["IsActive"])
                                });
                            }
                            return new Response() { Status = true, Message = "Users found", Data = data };
                        }
                        else
                        {
                            return new Response() { Status = false, Message = "No users found" };
                        }
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            // ── CREATE USER ───────────────────────────────────────
            public Response CreateUser(User u)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "INSERT INTO Users (FullName, Username, PasswordHash, Email, Phone, RoleId) VALUES ('" + u.FullName + "', '" + u.Username + "', '" + u.Password + "', '" + u.Email + "', '" + u.Phone + "', (SELECT RoleId FROM Roles WHERE RoleName = '" + u.RoleName + "'))";
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "User created successfully" };
                        else
                            return new Response() { Status = false, Message = "User creation failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            // ── UPDATE USER ───────────────────────────────────────
            public Response UpdateUser(User u)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = $"UPDATE Users SET FullName = '{u.FullName}', Email = '{u.Email}', Phone = '{u.Phone}', IsActive = '{u.IsActive}', UpdatedAt = GETDATE() WHERE UserId = {u.UserId}";
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "User updated successfully" };
                        else
                            return new Response() { Status = false, Message = "User update failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            // ── DELETE USER ───────────────────────────────────────
            public Response DeleteUser(int userId)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "DELETE FROM Users WHERE UserId = " + userId;
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "User deleted successfully" };
                        else
                            return new Response() { Status = false, Message = "User deletion failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            // ── LOGIN ─────────────────────────────────────────────
            public Response Login(string username, string password)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "SELECT U.UserId, U.FullName, U.Username, R.RoleName FROM Users U JOIN Roles R ON U.RoleId = R.RoleId WHERE U.Username = '" + username + "' AND U.PasswordHash = '" + password + "' AND U.IsActive = 1";
                        cmd = new SqlCommand(query, con);
                        dr = cmd.ExecuteReader();
                        if (dr.HasRows && dr.Read())
                        {
                            var user = new User()
                            {
                                UserId = Convert.ToInt32(dr["UserId"]),
                                FullName = dr["FullName"].ToString(),
                                Username = dr["Username"].ToString(),
                                RoleName = dr["RoleName"].ToString()
                            };
                            return new Response() { Status = true, Message = "Login successful", Data = user };
                        }
                        else
                        {
                            return new Response() { Status = false, Message = "Invalid username or password" };
                        }
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }
        }
    }

