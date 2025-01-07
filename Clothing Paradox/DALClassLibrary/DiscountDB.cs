using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALClassLibrary
{
    public class DiscountDB : MainDB, IDiscountDAL
    {
        private const string GET_ALL_DISCOUNTS = "SELECT * FROM Discounts;";
        private const string GET_DISCOUNT_BY_ID = "SELECT * FROM Discounts WHERE Id = @Id;";
        private const string GET_DISCOUNT_BY_PRODUCT_ID = "SELECT * FROM Discounts WHERE ProductID = @ProductID;";
        private const string CREATE_DISCOUNT = @"
            INSERT INTO Discounts (Name, Value, IsPercentage, ProductID) 
            VALUES (@Name, @Value, @IsPercentage, @ProductID);
            SELECT SCOPE_IDENTITY();
        ";
        private const string UPDATE_DISCOUNT = @"
            UPDATE Discounts 
            SET Name = @Name, Value = @Value, IsPercentage = @IsPercentage, ProductID = @ProductID
            WHERE Id = @Id;
        ";
        private const string DELETE_DISCOUNT = "DELETE FROM Discounts WHERE Id = @Id;";

        public List<Discount> GetAllDiscounts()
        {
            var discounts = new List<Discount>();

            try
            {
                using (SqlCommand cmd = GetCommand(GET_ALL_DISCOUNTS))
                {
                    OpenConnection();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            discounts.Add(new Discount(
                                (int)reader["Id"],
                                reader["Name"].ToString(),
                                (decimal)reader["Value"],
                                (bool)reader["IsPercentage"],
                                reader["ProductID"] != DBNull.Value ? (int)reader["ProductID"] : 0
                            ));
                        }
                    }
                }
            }
            finally
            {
                CloseConnection();
            }

            return discounts;
        }

        public Discount? GetDiscountById(int id)
        {
            Discount? discount = null;

            try
            {
                using (SqlCommand cmd = GetCommand(GET_DISCOUNT_BY_ID))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            discount = new Discount(
                                (int)reader["Id"],
                                reader["Name"].ToString(),
                                (decimal)reader["Value"],
                                (bool)reader["IsPercentage"],
                                reader["ProductID"] != DBNull.Value ? (int)reader["ProductID"] : 0
                            );
                        }
                    }
                }
            }
            finally
            {
                CloseConnection();
            }

            return discount;
        }

        public bool CreateDiscount(Discount discount)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(CREATE_DISCOUNT))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@Name", discount.Name);
                    cmd.Parameters.AddWithValue("@Value", discount.Value);
                    cmd.Parameters.AddWithValue("@IsPercentage", discount.IsPercentage);
                    cmd.Parameters.AddWithValue("@ProductID", discount.ProductId > 0 ? (object)discount.ProductId : DBNull.Value);
                    discount.Id = Convert.ToInt32(cmd.ExecuteScalar());
                    return discount.Id > 0;
                }
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool UpdateDiscount(Discount discount)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(UPDATE_DISCOUNT))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@Id", discount.Id);
                    cmd.Parameters.AddWithValue("@Name", discount.Name);
                    cmd.Parameters.AddWithValue("@Value", discount.Value);
                    cmd.Parameters.AddWithValue("@IsPercentage", discount.IsPercentage);
                    cmd.Parameters.AddWithValue("@ProductID", discount.ProductId > 0 ? (object)discount.ProductId : DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                CloseConnection();
            }
        }

        public bool DeleteDiscount(int id)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(DELETE_DISCOUNT))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                CloseConnection();
            }
        }
        public Discount? GetDiscountByProductId(int productId)
        {
            Discount? discount = null;

            try
            {
                using (SqlCommand cmd = GetCommand(GET_DISCOUNT_BY_PRODUCT_ID))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@ProductID", productId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            discount = new Discount(
                                (int)reader["Id"],
                                reader["Name"].ToString(),
                                (decimal)reader["Value"],
                                (bool)reader["IsPercentage"],
                                productId
                            );
                        }
                    }
                }
            }
            finally
            {
                CloseConnection();
            }

            return discount;
        }
        public List<Discount> GetDiscountsByProductId(int productId)
        {
            var discounts = new List<Discount>();

            try
            {
                using (SqlCommand cmd = GetCommand(GET_DISCOUNT_BY_PRODUCT_ID))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@ProductID", productId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            discounts.Add(new Discount(
                                (int)reader["Id"],
                                reader["Name"].ToString(),
                                (decimal)reader["Value"],
                                (bool)reader["IsPercentage"],
                                productId
                            ));
                        }
                    }
                }
            }
            finally
            {
                CloseConnection();
            }

            return discounts;
        }

    }
}