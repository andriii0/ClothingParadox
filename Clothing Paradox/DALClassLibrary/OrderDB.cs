using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Interfaces.DALInterfaces;

namespace DALClassLibrary
{
    public class OrderDB : MainDB, IOrderDAL
    {
        private IProductDAL productDal;
        private IProductImageDAL imageDal;

        private const string ADD_ORDER = @"
            INSERT INTO Orders (CustomerId, OrderDate, OrderStatus) 
            OUTPUT INSERTED.OrderId 
            VALUES (@CustomerId, @OrderDate, @OrderStatus);
        ";

        private const string ADD_ORDER_PRODUCT = @"
            INSERT INTO OrderProducts (OrderId, ProductId) 
            VALUES (@OrderId, @ProductId);
        ";

        private const string UPDATE_ORDER = @"
            UPDATE Orders 
            SET OrderDate = @OrderDate, OrderStatus = @OrderStatus 
            WHERE OrderId = @OrderId;
        ";

        private const string DELETE_ORDER = @"
            DELETE FROM Orders WHERE OrderId = @OrderId;
        ";

        private const string GET_ORDER_INFO = @"
            SELECT * FROM Orders WHERE OrderId = @OrderId;
        ";

        private const string GET_ORDER_PRODUCTS = @"
            SELECT p.* FROM Products p
            INNER JOIN OrderProducts op ON p.Id = op.ProductId
            WHERE op.OrderId = @OrderId;
        ";

        public OrderDB(IProductDAL productDal, IProductImageDAL imageDal)
        {
            this.productDal = productDal;
            this.imageDal = imageDal;
        }

        public void AddOrder(Order order, User user)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(ADD_ORDER))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@CustomerId", user.Id);
                    cmd.Parameters.AddWithValue("@OrderDate", order.date);
                    cmd.Parameters.AddWithValue("@OrderStatus", order.orderStatus.ToString());

                    int orderId = (int)cmd.ExecuteScalar();

                    foreach (var product in order.Products)
                    {
                        using (SqlCommand prodCmd = GetCommand(ADD_ORDER_PRODUCT))
                        {
                            prodCmd.Parameters.AddWithValue("@OrderId", orderId);
                            prodCmd.Parameters.AddWithValue("@ProductId", product.Id);
                            prodCmd.ExecuteNonQuery();
                        }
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
                    cmd.Parameters.AddWithValue("@OrderId", order.orderId);
                    cmd.Parameters.AddWithValue("@OrderDate", order.date);
                    cmd.Parameters.AddWithValue("@OrderStatus", order.orderStatus.ToString());
                    cmd.ExecuteNonQuery();
                }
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
                    cmd.Parameters.AddWithValue("@OrderId", order.orderId);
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
                            DateTime date = (DateTime)reader["OrderDate"];
                            OrderStatus status = (OrderStatus)Enum.Parse(typeof(OrderStatus), reader["OrderStatus"].ToString());

                            List<Product> products = GetOrderProducts(id);
                            order = new Order(id, date, status, products);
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

            return order != null ? $"Order ID: {order.orderId}, Date: {order.date}, Status: {order.orderStatus}, Products: {order.Products.Count}" : "Order not found";
        }

        private List<Product> GetOrderProducts(int orderId)
        {
            List<Product> products = new List<Product>();

            try
            {
                using (SqlCommand cmd = GetCommand(GET_ORDER_PRODUCTS))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int productId = (int)reader["Id"];
                            string name = reader["Name"].ToString();
                            string brand = reader["Brand"].ToString();
                            string description = reader["Description"].ToString();
                            string madeOf = reader["MadeOf"].ToString();
                            string originCountry = reader["OriginCountry"].ToString();
                            int size = (int)reader["Size"];
                            int amountInStock = (int)reader["AmountInStock"];
                            decimal price = (decimal)reader["Price"]; 
                            string? imageId = reader["ImageId"] != DBNull.Value ? (string?)reader["ImageId"] : null;
                            bool isVintage = (bool)reader["IsVintage"];
                            int salesCount = (int)reader["SalesCount"];

                            DateOnly? releaseDate = reader["ReleaseDate"] != DBNull.Value
                                ? DateOnly.FromDateTime((DateTime)reader["ReleaseDate"])
                                : null;

                            List<string> images = imageDal.GetProductImages(productId);

                            Product product;

                            if (isVintage)
                            {
                                Condition condition = (Condition)Enum.Parse(typeof(Condition), reader["Condition"].ToString());
                                product = new VintageProduct(condition, productId, name, brand, description, madeOf, originCountry, (Size)size, amountInStock, price, new List<Tag>(), images, salesCount, releaseDate);
                            }
                            else
                            {
                                string? collectionName = reader["CollectionName"].ToString();
                                product = new DefaultProduct(collectionName, productId, name, brand, description, madeOf, originCountry, (Size)size, amountInStock, price, new List<Tag>(), images, salesCount, releaseDate);
                            }

                            products.Add(product);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error fetching order products", ex);
            }

            return products;
        }


    }
}
