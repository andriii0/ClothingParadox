using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Interfaces.DALInterfaces;
using BLLClassLibrary.Managers;

namespace DALClassLibrary
{
    public class OrderDB : MainDB, IOrderDAL
    {
        private IProductDAL productDal;

        private const string ADD_ORDER = @"
            INSERT INTO Orders (CustomerId, OrderDate, TotalAmount, OrderStatus, Address, City, Country, PostalCode) 
            OUTPUT INSERTED.Id 
            VALUES (@CustomerId, @OrderDate, @TotalAmount, @OrderStatus, @Address, @City, @Country, @PostalCode);
        ";

        private const string UPDATE_ORDER = @"
            UPDATE Orders 
            SET OrderDate = @OrderDate, TotalAmount = @TotalAmount, OrderStatus = @OrderStatus, 
                Address = @Address, City = @City, Country = @Country, PostalCode = @PostalCode
            WHERE Id = @OrderId;
        ";

        private const string DELETE_ORDER = @"
            DELETE FROM Orders WHERE Id = @OrderId;
        ";

        private const string GET_ORDER_INFO = @"
            SELECT * FROM Orders WHERE Id = @OrderId;
        ";

        private const string ADD_ORDER_PRODUCT = @"
            INSERT INTO OrderProducts (OrderId, ProductId, Quantity, ProductName, ProductSize, Price, Discount) 
            VALUES (@OrderId, @ProductId, @Quantity, @ProductName, @ProductSize, @Price, @Discount);
        ";


        private const string GET_ORDER_PRODUCTS = @"
            SELECT ProductId, Quantity FROM OrderProducts WHERE OrderId = @OrderId;
        ";
        private const string GET_USER_ORDERS = @"
                SELECT 
                Id, 
                CustomerId, 
                OrderDate, 
                TotalAmount, 
                OrderStatus, 
                Address, 
                City, 
                Country, 
                PostalCode
            FROM Orders 
            WHERE CustomerId = @CustomerId;
        ";


        public OrderDB(IProductDAL productDal)
        {
            this.productDal = productDal;
        }

        public void AddOrder(Order order, User user)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(ADD_ORDER))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@CustomerId", user.Id);
                    cmd.Parameters.AddWithValue("@OrderDate", order.Date);
                    cmd.Parameters.AddWithValue("@TotalAmount", order.TotalAmount);
                    cmd.Parameters.AddWithValue("@OrderStatus", order.OrderStatus.ToString());
                    cmd.Parameters.AddWithValue("@Address", order.Address);
                    cmd.Parameters.AddWithValue("@City", order.City);
                    cmd.Parameters.AddWithValue("@Country", order.Country);
                    cmd.Parameters.AddWithValue("@PostalCode", order.PostalCode);

                    int orderId = (int)cmd.ExecuteScalar();
                    order.OrderId = orderId;

                    foreach (var productEntry in order.Products)
                    {
                        AddOrderProduct(orderId, productEntry.Key.Id, productEntry.Value);

                        productEntry.Key.AmountInStock -= productEntry.Value;

                        productDal.UpdateProduct(productEntry.Key);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error adding order", ex);
            }
            finally
            {
                CloseConnection();
            }
        }

        public void UpdateOrder(Order order)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(UPDATE_ORDER))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@OrderId", order.OrderId);
                    cmd.Parameters.AddWithValue("@OrderDate", order.Date);
                    cmd.Parameters.AddWithValue("@TotalAmount", order.TotalAmount);
                    cmd.Parameters.AddWithValue("@OrderStatus", order.OrderStatus.ToString());
                    cmd.Parameters.AddWithValue("@Address", order.Address);
                    cmd.Parameters.AddWithValue("@City", order.City);
                    cmd.Parameters.AddWithValue("@Country", order.Country);
                    cmd.Parameters.AddWithValue("@PostalCode", order.PostalCode);
                    cmd.ExecuteNonQuery();
                }

                // TODO update products in order 
            }
            catch (SqlException ex)
            {
                throw new Exception("Error updating order", ex);
            }
            finally
            {
                CloseConnection();
            }
        }

        public void DeleteOrder(Order order)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(DELETE_ORDER))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@OrderId", order.OrderId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error deleting order", ex);
            }
            finally
            {
                CloseConnection();
            }
        }

        public string GetOrderInfo(int id)
        {
            Order order = null;

            try
            {
                using (SqlCommand cmd = GetCommand(GET_ORDER_INFO))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@OrderId", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            order = CreateOrderFromReader(reader, id);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error fetching order info", ex);
            }
            finally
            {
                CloseConnection();
            }

            return order != null
                ? $"Order ID: {order.OrderId}, Date: {order.Date}, Status: {order.OrderStatus}, Total: {order.TotalAmount}, Address: {order.Address}, City: {order.City}, Country: {order.Country}, PostalCode: {order.PostalCode}, Products: {order.Products.Count}"
                : "Order not found";
        }

        private Order CreateOrderFromReader(SqlDataReader reader, int orderId)
        {
            int customerId = reader["CustomerId"] != DBNull.Value ? (int)reader["CustomerId"] : 0;
            DateTime date = (DateTime)reader["OrderDate"];
            decimal totalAmount = (decimal)reader["TotalAmount"];
            OrderStatus status = (OrderStatus)Enum.Parse(typeof(OrderStatus), reader["OrderStatus"].ToString());
            string address = reader["Address"]?.ToString() ?? "";
            string city = reader["City"]?.ToString() ?? "";
            string country = reader["Country"]?.ToString() ?? "";
            string postalCode = reader["PostalCode"]?.ToString() ?? "";

            Dictionary<Product, int> products = GetOrderProducts(orderId);

            return new Order(orderId, customerId, date, status, products, totalAmount, address, city, country, postalCode);
        }

        private void AddOrderProduct(int orderId, int productId, int quantity)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(ADD_ORDER_PRODUCT))
                {
                    OpenConnection();

                    var product = productDal.GetProductInfo(productId);

                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@ProductName", product.Name);
                    cmd.Parameters.AddWithValue("@ProductSize", product.Size);
                    cmd.Parameters.AddWithValue("@Price", product.GetPriceWithDiscount());
                    cmd.Parameters.AddWithValue("@Discount", product.discount != null ? product.discount.Value : DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error adding product to order", ex);
            }
            finally
            {
                CloseConnection();
            }
        }


        private Dictionary<Product, int> GetOrderProducts(int orderId)
        {
            var products = new Dictionary<Product, int>();

            try
            {
                using (SqlCommand cmd = GetCommand(GET_ORDER_PRODUCTS))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int productId = (int)reader["ProductId"];
                            int quantity = (int)reader["Quantity"];

                            Product product = productDal.GetProductInfo(productId);
                            if (product != null)
                            {
                                products[product] = quantity;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error fetching order products", ex);
            }
            finally
            {
                CloseConnection();
            }

            return products;
        }
        public List<Order> GetUserOrders(int userId)
        {
            var orders = new List<Order>();

            try
            {
                using (SqlCommand cmd = GetCommand(GET_USER_ORDERS))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@CustomerId", userId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int orderId = (int)reader["Id"];
                            Order order = CreateOrderFromReader(reader, orderId);
                            orders.Add(order);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error fetching user orders", ex);
            }
            finally
            {
                CloseConnection();
            }

            return orders;
        }

    }
}
