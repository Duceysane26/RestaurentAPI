namespace ResturantA.Data
{



    using Microsoft.Data.SqlClient;
    using ResturantA.Models;

    //namespace RestaurantAPI.Data
    //{
        // ── TABLE HELPER ──────────────────────────────────────────
        public class TableHelper
        {
           
            string connectionString = "Data Source=ABDISAMAD\\SQLEXPRESS;Initial Catalog=RestaurantOrderingDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

            SqlConnection con;
            SqlDataReader dr;
            SqlCommand cmd;
            string query;

            public Response GetAllTables(int tableId)
            {
                try
                {
                    List<RestaurantTable> data = new List<RestaurantTable>();
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "SELECT * FROM RestaurantTables";
                        query += tableId != 0 ? " WHERE TableId = " + tableId : " ORDER BY TableId";
                        cmd = new SqlCommand(query, con);
                        dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                data.Add(new RestaurantTable()
                                {
                                    TableId = Convert.ToInt32(dr["TableId"]),
                                    TableNumber = Convert.ToInt32(dr["TableNumber"]),
                                    Capacity = Convert.ToInt32(dr["Capacity"]),
                                    Location = dr["Location"].ToString(),
                                    Status = dr["Status"].ToString()
                                });
                            }
                            return new Response() { Status = true, Message = "Tables found", Data = data };
                        }
                        else
                        {
                            return new Response() { Status = false, Message = "No tables found" };
                        }
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response CreateTable(RestaurantTable t)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "INSERT INTO RestaurantTables (TableNumber, Capacity, Location) VALUES (" + t.TableNumber + ", " + t.Capacity + ", '" + t.Location + "')";
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "Table created successfully" };
                        else
                            return new Response() { Status = false, Message = "Table creation failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response UpdateTable(RestaurantTable t)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = $"UPDATE RestaurantTables SET Capacity = {t.Capacity}, Location = '{t.Location}', Status = '{t.Status}', UpdatedAt = GETDATE() WHERE TableId = {t.TableId}";
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "Table updated successfully" };
                        else
                            return new Response() { Status = false, Message = "Table update failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response DeleteTable(int tableId)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "DELETE FROM RestaurantTables WHERE TableId = " + tableId;
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "Table deleted successfully" };
                        else
                            return new Response() { Status = false, Message = "Table deletion failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }
        }

        // ── ORDER HELPER ──────────────────────────────────────────
        public class OrderHelper
        {
             string connectionString = "Data Source=ABDISAMAD\\SQLEXPRESS;Initial Catalog=RestaurantOrderingDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        SqlConnection con;
            SqlDataReader dr;
            SqlCommand cmd;
            string query;

        public Response GetAllOrders(int orderId)
        {
            try
            {
                List<Order> data = new List<Order>();

                using (con = new SqlConnection(connectionString))
                {
                    con.Open();

                    query = @"
            SELECT
                O.OrderId,
                O.TableId,
                O.WaiterId,
                O.Status,
                O.Notes,
                O.OrderDate,

                OD.OrderDetailId,
                OD.MenuItemId,
                OD.Quantity,
                OD.UnitPrice,
                OD.Notes AS ItemNotes,

                M.ItemName

            FROM Orders O
            INNER JOIN RestaurantTables T ON O.TableId = T.TableId
            INNER JOIN Users U ON O.WaiterId = U.UserId
            LEFT JOIN OrderDetails OD ON O.OrderId = OD.OrderId
            LEFT JOIN MenuItems M ON OD.MenuItemId = M.MenuItemId";

                    if (orderId != 0)
                        query += " WHERE O.OrderId=@OrderId";

                    query += " ORDER BY O.OrderDate ASC";

                    cmd = new SqlCommand(query, con);

                    if (orderId != 0)
                        cmd.Parameters.AddWithValue("@OrderId", orderId);

                    dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        int id = Convert.ToInt32(dr["OrderId"]);

                        Order order = data.FirstOrDefault(x => x.OrderId == id);

                        if (order == null)
                        {
                            order = new Order
                            {
                                OrderId = id,
                                TableId = Convert.ToInt32(dr["TableId"]),
                                WaiterId = Convert.ToInt32(dr["WaiterId"]),
                                Status = dr["Status"].ToString(),
                                Notes = dr["Notes"].ToString(),
                                OrderDate = dr["OrderDate"].ToString(),
                                Items = new List<OrderDetail>()
                            };

                            data.Add(order);
                        }

                        if (dr["OrderDetailId"] != DBNull.Value)
                        {
                            order.Items.Add(new OrderDetail
                            {
                                OrderDetailId = Convert.ToInt32(dr["OrderDetailId"]),
                                OrderId = id,
                                MenuItemId = Convert.ToInt32(dr["MenuItemId"]),
                                ItemName = dr["ItemName"].ToString(),
                                Quantity = Convert.ToInt32(dr["Quantity"]),
                                UnitPrice = Convert.ToDecimal(dr["UnitPrice"]),
                                Notes = dr["ItemNotes"].ToString()
                            });
                        }
                    }

                    if (data.Count > 0)
                    {
                        return new Response
                        {
                            Status = true,
                            Message = "Orders found",
                            Data = data
                        };
                    }

                    return new Response
                    {
                        Status = false,
                        Message = "No orders found"
                    };
                }
            }
            catch (Exception ex)
            {
                return new Response
                {
                    Status = false,
                    Message = ex.Message
                };
            }
        }

        public Response CreateOrder(Order o)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();

                        // 1. Insert Order
                        query = "INSERT INTO Orders (TableId, WaiterId, Notes) OUTPUT INSERTED.OrderId VALUES (" + o.TableId + ", " + o.WaiterId + ", '" + o.Notes + "')";
                        cmd = new SqlCommand(query, con);
                        int newOrderId = Convert.ToInt32(cmd.ExecuteScalar());

                        // 2. Insert Order Details
                        foreach (var item in o.Items)
                        {
                            query = "INSERT INTO OrderDetails (OrderId, MenuItemId, Quantity, UnitPrice, Notes) VALUES (" + newOrderId + ", " + item.MenuItemId + ", " + item.Quantity + ", (SELECT Price FROM MenuItems WHERE MenuItemId = " + item.MenuItemId + "), '" + item.Notes + "')";
                            cmd = new SqlCommand(query, con);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Mark table as Occupied
                        query = "UPDATE RestaurantTables SET Status = 'Occupied' WHERE TableId = " + o.TableId;
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                        return new Response() { Status = true, Message = "Order created successfully", Data = newOrderId };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response UpdateOrderStatus(int orderId, string status)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = $"UPDATE Orders SET Status = '{status}', UpdatedAt = GETDATE() WHERE OrderId = {orderId}";
                        cmd = new SqlCommand(query, con);
                        if (cmd.ExecuteNonQuery() > 0)
                            return new Response() { Status = true, Message = "Order updated successfully" };
                        else
                            return new Response() { Status = false, Message = "Order update failed" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response CancelOrder(int orderId)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();

                        // 1. Get TableId
                        query = "SELECT TableId FROM Orders WHERE OrderId = " + orderId;
                        cmd = new SqlCommand(query, con);
                        int tableId = Convert.ToInt32(cmd.ExecuteScalar());

                        // 2. Cancel order
                        query = "UPDATE Orders SET Status = 'Cancelled', UpdatedAt = GETDATE() WHERE OrderId = " + orderId;
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                        // 3. Free the table
                        query = "UPDATE RestaurantTables SET Status = 'Available' WHERE TableId = " + tableId;
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                        return new Response() { Status = true, Message = "Order cancelled successfully" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }
        }

        // ── BILL HELPER ───────────────────────────────────────────
        public class BillHelper
        {
            string connectionString = "Data Source=ABDISAMAD\\SQLEXPRESS;Initial Catalog=RestaurantOrderingDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

            SqlConnection con;
            SqlDataReader dr;
            SqlCommand cmd;
            string query;

            public Response GetAllBills(int billId)
            {
                try
                {
                    List<Bill> data = new List<Bill>();
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        query = "SELECT B.BillId, B.OrderId, B.CashierId, B.SubTotal, B.TaxRate, B.DiscountAmount, B.PaymentMethod, B.IsPaid FROM Bills B";
                        query += billId != 0 ? " WHERE B.BillId = " + billId : " ORDER BY B.CreatedAt DESC";
                        cmd = new SqlCommand(query, con);
                        dr = cmd.ExecuteReader();
                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                decimal subTotal = Convert.ToDecimal(dr["SubTotal"]);
                                decimal taxRate = Convert.ToDecimal(dr["TaxRate"]);
                                decimal discount = Convert.ToDecimal(dr["DiscountAmount"]);
                                decimal taxAmount = subTotal * taxRate / 100;

                                data.Add(new Bill()
                                {
                                    BillId = Convert.ToInt32(dr["BillId"]),
                                    OrderId = Convert.ToInt32(dr["OrderId"]),
                                    CashierId = Convert.ToInt32(dr["CashierId"]),
                                    SubTotal = subTotal,
                                    TaxRate = taxRate,
                                    TaxAmount = taxAmount,
                                    DiscountAmount = discount,
                                    TotalAmount = subTotal + taxAmount - discount,
                                    PaymentMethod = dr["PaymentMethod"].ToString(),
                                    IsPaid = Convert.ToBoolean(dr["IsPaid"])
                                });
                            }
                            return new Response() { Status = true, Message = "Bills found", Data = data };
                        }
                        else
                        {
                            return new Response() { Status = false, Message = "No bills found" };
                        }
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }

            public Response GenerateBill(Bill b)
            {
                try
                {
                    using (con = new SqlConnection(connectionString))
                    {
                        con.Open();

                        // 1. Get subtotal from order details
                        query = "SELECT SUM(Quantity * UnitPrice) FROM OrderDetails WHERE OrderId = " + b.OrderId;
                        cmd = new SqlCommand(query, con);
                    //decimal subTotal = Convert.ToDecimal(cmd.ExecuteScalar());
                       object result = cmd.ExecuteScalar();
                       decimal subTotal = (result == null || result == DBNull.Value) ? 0 : Convert.ToDecimal(result);

                    // 2. Insert Bill
                    query = "INSERT INTO Bills (OrderId, CashierId, SubTotal, TaxRate, DiscountAmount, PaymentMethod, IsPaid, PaidAt) VALUES (" + b.OrderId + ", " + b.CashierId + ", " + subTotal + ", " + b.TaxRate + ", " + b.DiscountAmount + ", '" + b.PaymentMethod + "', 1, GETDATE())";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                        // 3. Mark order as Completed
                        query = "UPDATE Orders SET Status = 'Completed', UpdatedAt = GETDATE() WHERE OrderId = " + b.OrderId;
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                        // 4. Free the table
                        query = "UPDATE RestaurantTables SET Status = 'Available' WHERE TableId = (SELECT TableId FROM Orders WHERE OrderId = " + b.OrderId + ")";
                        cmd = new SqlCommand(query, con);
                        cmd.ExecuteNonQuery();

                        return new Response() { Status = true, Message = "Bill generated successfully" };
                    }
                }
                catch (Exception ex)
                {
                    return new Response() { Status = false, Message = ex.Message };
                }
            }
        }
    }


