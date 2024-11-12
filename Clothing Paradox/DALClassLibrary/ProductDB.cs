using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Interfaces.DALInterfaces;
using DALClassLibrary;

namespace DAL
{
    public class ProductDB : MainDB, IProductDAL
    {
        private const string ADD_PRODUCT = "INSERT INTO Products (Name, Brand, MadeOf, OriginCountry, Size, AmountInStock, IsVintage, Condition, ReleaseDate) OUTPUT INSERTED.Id VALUES (@Name, @Brand, @MadeOf, @OriginCountry, @Size, @AmountInStock, @IsVintage, @Condition, @ReleaseDate);";
        private const string UPDATE_PRODUCT = "UPDATE Products SET Name = @Name, Brand = @Brand, MadeOf = @MadeOf, OriginCountry = @OriginCountry, Size = @Size, AmountInStock = @AmountInStock, IsVintage = @IsVintage, Condition = @Condition, ReleaseDate = @ReleaseDate WHERE Id = @Id;";
        private const string DELETE_PRODUCT = "DELETE FROM Products WHERE Id = @Id;";
        private const string READ_PRODUCT = "SELECT * FROM Products WHERE Id = @Id;";
        private const string GET_PRODUCT_IMAGES = "SELECT * FROM ProductImages WHERE ProductId = @ProductId;";
        private const string ADD_PRODUCT_IMAGE = "INSERT INTO ProductImages (ProductId, ImageUrl) VALUES (@ProductId, @ImageUrl);";
        private const string GET_PRODUCT_TAGS = "SELECT Tags.* FROM Tags INNER JOIN ProductTags ON Tags.Id = ProductTags.TagId WHERE ProductTags.ProductId = @ProductId;";
        private const string GET_ALL_PRODUCTS = "SELECT * FROM Products;";

        public int? AddProduct(Product product)
        {
            int? newProductId = null;

            try
            {
                using (SqlCommand cmd = GetCommand(ADD_PRODUCT))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Brand", product.Brand);
                    cmd.Parameters.AddWithValue("@MadeOf", product.MadeOf);
                    cmd.Parameters.AddWithValue("@OriginCountry", product.OriginCountry);
                    cmd.Parameters.AddWithValue("@Size", product.Size);
                    cmd.Parameters.AddWithValue("@AmountInStock", product.AmountInStock);

                    if (product is VintageProduct vintageProduct)
                    {
                        cmd.Parameters.AddWithValue("@IsVintage", true);
                        cmd.Parameters.AddWithValue("@Condition", vintageProduct.Condition.ToString());
                        cmd.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);
                    }
                    else if (product is NewProduct newProduct)
                    {
                        cmd.Parameters.AddWithValue("@IsVintage", false);
                        cmd.Parameters.AddWithValue("@ReleaseDate", newProduct.ReleaseDate);
                        cmd.Parameters.AddWithValue("@Condition", DBNull.Value);
                    }

                    newProductId = (int?)cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                newProductId = null;
                throw new Exception("Something went wrong...", ex);
            }
            finally
            {
                CloseConnection();
            }

            return newProductId;
        }

        public int? UpdateProduct(Product product)
        {
            int? updatedProductId = null;

            try
            {
                using (SqlCommand cmd = GetCommand(UPDATE_PRODUCT))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Id", product.Id);
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Brand", product.Brand);
                    cmd.Parameters.AddWithValue("@MadeOf", product.MadeOf);
                    cmd.Parameters.AddWithValue("@OriginCountry", product.OriginCountry);
                    cmd.Parameters.AddWithValue("@Size", product.Size);
                    cmd.Parameters.AddWithValue("@AmountInStock", product.AmountInStock);

                    if (product is VintageProduct vintageProduct)
                    {
                        cmd.Parameters.AddWithValue("@IsVintage", true);
                        cmd.Parameters.AddWithValue("@Condition", vintageProduct.Condition.ToString());
                        cmd.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);
                    }
                    else if (product is NewProduct newProduct)
                    {
                        cmd.Parameters.AddWithValue("@IsVintage", false);
                        cmd.Parameters.AddWithValue("@ReleaseDate", newProduct.ReleaseDate);
                        cmd.Parameters.AddWithValue("@Condition", DBNull.Value);
                    }

                    int rowsAffected = cmd.ExecuteNonQuery();
                    updatedProductId = rowsAffected > 0 ? product.Id : (int?)null;
                }
            }
            catch (SqlException ex)
            {
                updatedProductId = null;
                throw new Exception("Something went wrong...", ex);
            }
            finally
            {
                CloseConnection();
            }

            return updatedProductId;
        }

        public void DeleteProduct(Product product)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(DELETE_PRODUCT))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@Id", product.Id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Something went wrong...", ex);
            }
            finally
            {
                CloseConnection();
            }
        }

        public Product GetProductInfo(int id)
        {
            Product product = null;

            try
            {
                using (SqlCommand cmd = GetCommand(READ_PRODUCT))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string name = reader["Name"].ToString();
                            string brand = reader["Brand"].ToString();
                            string madeOf = reader["MadeOf"].ToString();
                            string originCountry = reader["OriginCountry"].ToString();
                            Size size = (Size)(int)reader["Size"];
                            int amountInStock = (int)reader["AmountInStock"];
                            bool isVintage = reader["IsVintage"] != DBNull.Value && (bool)reader["IsVintage"];

                            if (isVintage)
                            {
                                Condition condition = (Condition)Enum.Parse(typeof(Condition), reader["Condition"].ToString());
                                product = new VintageProduct(condition, id, name, brand, madeOf, originCountry, size, amountInStock, new List<Tag>(), new List<string>());
                            }
                            else
                            {
                                DateTime? releaseDate = null;
                                if (reader["ReleaseDate"] != DBNull.Value)
                                {
                                    releaseDate = reader.GetDateTime(reader.GetOrdinal("ReleaseDate"));
                                }

                                product = new NewProduct(
                                    releaseDate.HasValue ? DateOnly.FromDateTime(releaseDate.Value) : default(DateOnly),
                                    id, name, brand, madeOf, originCountry, size, amountInStock, new List<Tag>(), new List<string>()
                                );
                            }

                            product.Images = GetProductImages(id);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Something went wrong...", ex);
            }
            finally
            {
                CloseConnection();
            }

            return product;
        }

        public List<string> GetProductImages(int productId)
        {
            List<string> images = new List<string>();

            try
            {
                using (SqlCommand cmd = GetCommand(GET_PRODUCT_IMAGES))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@ProductId", productId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            images.Add(reader["ImageUrl"].ToString());
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error fetching product images.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return images;
        }

        public void AddProductImage(int productId, string imageUrl)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(ADD_PRODUCT_IMAGE))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    cmd.Parameters.AddWithValue("@ImageUrl", imageUrl);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error adding product image.", ex);
            }
            finally
            {
                CloseConnection();
            }
        }

        //to be removed later on
        public List<Tag> GetProductTags(int id)
        {
            List<Tag> tags = new List<Tag>();

            try
            {
                using (SqlCommand cmd = GetCommand(GET_PRODUCT_TAGS))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@ProductId", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int tagId = (int)reader["Id"];
                            string tagName = reader["Name"].ToString();

                            tags.Add(new Tag(tagId, tagName));
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error fetching product tags.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return tags;
        }

        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            try
            {
                using (SqlCommand cmd = GetCommand(GET_ALL_PRODUCTS))
                {
                    OpenConnection();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = (int)reader["Id"];
                            string name = reader["Name"].ToString();
                            string brand = reader["Brand"].ToString();
                            string madeOf = reader["MadeOf"].ToString();
                            string originCountry = reader["OriginCountry"].ToString();
                            Size size = (Size)(int)reader["Size"];
                            int amountInStock = (int)reader["AmountInStock"];
                            bool isVintage = reader["IsVintage"] != DBNull.Value && (bool)reader["IsVintage"];
                            Product product;

                            if (isVintage)
                            {
                                Condition condition = (Condition)Enum.Parse(typeof(Condition), reader["Condition"].ToString());
                                product = new VintageProduct(condition, id, name, brand, madeOf, originCountry, size, amountInStock, new List<Tag>(), GetProductImages(id));
                            }
                            else
                            {
                                DateTime? releaseDate = null;
                                if (reader["ReleaseDate"] != DBNull.Value)
                                {
                                    releaseDate = reader.GetDateTime(reader.GetOrdinal("ReleaseDate"));
                                }

                                product = new NewProduct(
                                    releaseDate.HasValue ? DateOnly.FromDateTime(releaseDate.Value) : default(DateOnly),
                                    id, name, brand, madeOf, originCountry, size, amountInStock, new List<Tag>(), GetProductImages(id)
                                );
                            }

                            products.Add(product);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error fetching all products.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return products;
        }
    }
}
