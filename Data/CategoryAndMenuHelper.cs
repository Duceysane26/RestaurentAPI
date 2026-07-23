namespace ResturantA.Data
{





    using Microsoft.Data.SqlClient;
    using ResturantA.Models;

    //namespace RestaurantAPI.Data
    //{
        // ── CATEGORY HELPER ───────────────────────────────────────
        public class CategoryHelper
        {
        string connectionString = "Data Source=ABDISAMAD\\SQLEXPRESS;Initial Catalog=RestaurantOrderingDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        SqlConnection con;
            SqlDataReader dr;
            SqlCommand cmd;
            string query;

            public Response GetAllCategories(int categoryId)
            {
                try
                {
                    List<Category> data = new List<Category>();
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "SELECT * FROM Categories";
                        query += categoryId != 0 ? " WHERE CategoryId = " + categoryId : " ORDER BY CategoryId";
                        cmd = new SqlCommand(query, con);
                        dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                data.Add(new Category()
                                {
                                    CategoryId = Convert.ToInt32(dr["CategoryId"]),
                                    CategoryName = dr["CategoryName"].ToString(),
                                    Description = dr["Description"].ToString(),
                                    IsActive = Convert.ToBoolean(dr["IsActive"])
                                });
                            }
                            return new Response() { Status = true, Message = "Categories found", Data = data };
                        }
                        else
                        {
                            return new Response() { Status = false, Message = "No categories found" };
                        }
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response CreateCategory(Category c)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "INSERT INTO Categories (CategoryName, Description) VALUES ('" + c.CategoryName + "', '" + c.Description + "')";
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "Category created successfully" };
                        else
                            return new Response() { Status = false, Message = "Category creation failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response UpdateCategory(Category c)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = $"UPDATE Categories SET CategoryName = '{c.CategoryName}', Description = '{c.Description}', IsActive = '{c.IsActive}', UpdatedAt = GETDATE() WHERE CategoryId = {c.CategoryId}";
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "Category updated successfully" };
                        else
                            return new Response() { Status = false, Message = "Category update failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response DeleteCategory(int categoryId)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "DELETE FROM Categories WHERE CategoryId = " + categoryId;
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "Category deleted successfully" };
                        else
                            return new Response() { Status = false, Message = "Category deletion failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }
        }

        // ── MENU ITEM HELPER ──────────────────────────────────────
        public class MenuItemHelper
        {
            string connectionString = "Data Source=ABDISAMAD\\SQLEXPRESS;Initial Catalog=RestaurantOrderingDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        SqlConnection con;
            SqlDataReader dr;
            SqlCommand cmd;
            string query;

            public Response GetAllMenuItems(int menuItemId)
            {
                try
                {
                    List<MenuItem> data = new List<MenuItem>();
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "SELECT M.MenuItemId, M.CategoryId, C.CategoryName, M.ItemName, M.Description, M.Price, M.IsAvailable FROM MenuItems M JOIN Categories C ON M.CategoryId = C.CategoryId";
                        query += menuItemId != 0 ? " WHERE M.MenuItemId = " + menuItemId : " ORDER BY M.MenuItemId ASC";
                        cmd = new SqlCommand(query, con);
                        dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                data.Add(new MenuItem()
                                {
                                    MenuItemId = Convert.ToInt32(dr["MenuItemId"]),
                                    CategoryId = Convert.ToInt32(dr["CategoryId"]),
                                    CategoryName = dr["CategoryName"].ToString(),
                                    ItemName = dr["ItemName"].ToString(),
                                    Description = dr["Description"].ToString(),
                                    Price = Convert.ToDecimal(dr["Price"]),
                                    IsAvailable = Convert.ToBoolean(dr["IsAvailable"])
                                });
                            }
                            return new Response() { Status = true, Message = "Menu items found", Data = data };
                        }
                        else
                        {
                            return new Response() { Status = false, Message = "No menu items found" };
                        }
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response CreateMenuItem(MenuItem m)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "INSERT INTO MenuItems (CategoryId, ItemName, Description, Price) VALUES (" + m.CategoryId + ", '" + m.ItemName + "', '" + m.Description + "', " + m.Price + ")";
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "Menu item created successfully" };
                        else
                            return new Response() { Status = false, Message = "Menu item creation failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response UpdateMenuItem(MenuItem m)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = $"UPDATE MenuItems SET CategoryId = {m.CategoryId}, ItemName = '{m.ItemName}', Description = '{m.Description}', Price = {m.Price}, IsAvailable = '{m.IsAvailable}', UpdatedAt = GETDATE() WHERE MenuItemId = {m.MenuItemId}";
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "Menu item updated successfully" };
                        else
                            return new Response() { Status = false, Message = "Menu item update failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response DeleteMenuItem(int menuItemId)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "DELETE FROM MenuItems WHERE MenuItemId = " + menuItemId;
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "Menu item deleted successfully" };
                        else
                            return new Response() { Status = false, Message = "Menu item deletion failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }
        }
    }


