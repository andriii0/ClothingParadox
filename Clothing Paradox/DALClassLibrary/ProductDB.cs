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
        private const string ADD_PRODUCT = "INSERT INTO Products (Name, Brand, Description, MadeOf, OriginCountry, Size, AmountInStock, IsVintage, Condition, CollectionName, Price, ReleaseDate, SalesCount) OUTPUT INSERTED.Id VALUES (@Name, @Brand, @Description, @MadeOf, @OriginCountry, @Size, @AmountInStock, @IsVintage, @Condition, @CollectionName, @Price, @ReleaseDate, @SalesCount);";
        private const string UPDATE_PRODUCT = "UPDATE Products SET Name = @Name, Brand = @Brand, Description = @Description, MadeOf = @MadeOf, OriginCountry = @OriginCountry, Size = @Size, AmountInStock = @AmountInStock, IsVintage = @IsVintage, Condition = @Condition, ReleaseDate = @ReleaseDate, CollectionName = @CollectionName, Price = @Price, SalesCount = @SalesCount WHERE Id = @Id;";
        private const string DELETE_PRODUCT = "DELETE FROM Products WHERE Id = @Id;";
        private const string READ_PRODUCT = "SELECT * FROM Products WHERE Id = @Id;";
        private const string GET_ALL_PRODUCTS = "SELECT * FROM Products;";
        private const string GET_PRODUCT_IMAGES = "SELECT * FROM ProductImages WHERE ProductId = @ProductId;";
        private const string SEARCH_PRODUCTS = @"
            SELECT * 
            FROM Products
            WHERE 
                (@Search IS NULL OR 
                 Name LIKE '%' + @Search + '%' OR 
                 Brand LIKE '%' + @Search + '%' OR
                 CollectionName LIKE '%' + @Search + '%')
                AND 
                (@IsVintage IS NULL OR IsVintage = @IsVintage);
        ";

        private const string SEARCH_PRODUCTS_PAGED = @"
            SELECT * 
            FROM Products
            WHERE 
                (@Search IS NULL OR 
                 Name LIKE '%' + @Search + '%' OR 
                 Brand LIKE '%' + @Search + '%' OR
                 CollectionName LIKE '%' + @Search + '%')
                AND 
                (@IsVintage IS NULL OR IsVintage = @IsVintage)
            ORDER BY Id
            OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
        ";


        private const string PRODUCT_EXISTS = @"
            SELECT COUNT(*)
            FROM Products
            WHERE Name = @Name AND Brand = @Brand;
        ";

        private const string COUNT_PRODUCTS_BY_SEARCH = "SELECT COUNT(*) FROM Products WHERE (@Search IS NULL OR Name LIKE @Search OR Brand LIKE @Search OR CollectionName LIKE @Search) AND (@IsVintage IS NULL OR IsVintage = @IsVintage);";

        private const string ADD_PRODUCT_IMAGE = "INSERT INTO ProductImages (ProductId, ImageUrl) VALUES (@ProductId, @ImageUrl);";
        private const string DELETE_PRODUCT_IMAGE = "DELETE FROM ProductImages WHERE Id = @ImageId;";
        private const string GET_IMAGE_ID_BY_URL = "SELECT Id FROM ProductImages WHERE ImageUrl = @ImageUrl;";

        private ITagDAL tagDb;

        public ProductDB(ITagDAL tagDb)
        {
            this.tagDb = tagDb;
        }

        public bool AddProduct(Product product)
        {
            bool isAdded = false;

            try
            {
                using (SqlCommand cmd = GetCommand(ADD_PRODUCT))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Brand", product.Brand);
                    cmd.Parameters.AddWithValue("@Description", product.Description);
                    cmd.Parameters.AddWithValue("@MadeOf", product.MadeOf);
                    cmd.Parameters.AddWithValue("@OriginCountry", product.OriginCountry);
                    cmd.Parameters.AddWithValue("@Size", product.Size);
                    cmd.Parameters.AddWithValue("@AmountInStock", product.AmountInStock);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@SalesCount", product.SalesCount);
                    cmd.Parameters.AddWithValue("@ReleaseDate", product.ReleaseDate.HasValue ? (object)product.ReleaseDate.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value);

                    if (product is VintageProduct vintageProduct)
                    {
                        cmd.Parameters.AddWithValue("@IsVintage", true);
                        cmd.Parameters.AddWithValue("@Condition", (int)vintageProduct.Condition);
                        cmd.Parameters.AddWithValue("@CollectionName", DBNull.Value);
                    }
                    else if (product is DefaultProduct newProduct)
                    {
                        cmd.Parameters.AddWithValue("@IsVintage", false);
                        cmd.Parameters.AddWithValue("@Condition", DBNull.Value);
                        cmd.Parameters.AddWithValue("@CollectionName", newProduct.CollectionName ?? (object)DBNull.Value);
                    }
                    int productId = (int)cmd.ExecuteScalar();
                    isAdded = productId > 0;

                    if (isAdded && product.Images != null)
                    {
                        foreach (string imageUrl in product.Images)
                        {
                            AddProductImage(productId, imageUrl);
                        }
                        if (product.Tags != null)
                        {
                            foreach (Tag tag in product.Tags)
                            {
                                tagDb.AddTagToProduct(productId, tag.Id);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error adding product to database.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return isAdded;
        }


        public bool UpdateProduct(Product product)
        {
            bool isUpdated = false;

            try
            {
                using (SqlCommand cmd = GetCommand(UPDATE_PRODUCT))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Id", product.Id);
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Brand", product.Brand);
                    cmd.Parameters.AddWithValue("@Description", product.Description);
                    cmd.Parameters.AddWithValue("@MadeOf", product.MadeOf);
                    cmd.Parameters.AddWithValue("@OriginCountry", product.OriginCountry);
                    cmd.Parameters.AddWithValue("@Size", (int)product.Size);
                    cmd.Parameters.AddWithValue("@AmountInStock", product.AmountInStock);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@SalesCount", product.SalesCount);
                    cmd.Parameters.AddWithValue("@ReleaseDate", product.ReleaseDate.HasValue ? (object)product.ReleaseDate.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value);

                    if (product is VintageProduct vintageProduct)
                    {
                        cmd.Parameters.AddWithValue("@IsVintage", true);
                        cmd.Parameters.AddWithValue("@Condition", (int)vintageProduct.Condition);
                        cmd.Parameters.AddWithValue("@CollectionName", DBNull.Value);
                    }
                    else if (product is DefaultProduct newProduct)
                    {
                        cmd.Parameters.AddWithValue("@IsVintage", false);
                        cmd.Parameters.AddWithValue("@Condition", DBNull.Value);
                        cmd.Parameters.AddWithValue("@CollectionName", newProduct.CollectionName ?? (object)DBNull.Value);
                    }

                    int rowsAffected = cmd.ExecuteNonQuery();
                    isUpdated = rowsAffected > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error updating product in database.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return isUpdated;
        }

        public bool DeleteProduct(Product product)
        {
            bool isDeleted = false;

            try
            {
                using (SqlCommand cmd = GetCommand(DELETE_PRODUCT))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@Id", product.Id);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    isDeleted = rowsAffected > 0;

                    if (isDeleted && product.Tags != null)
                    {
                        foreach (Tag tag in product.Tags)
                        {
                            tagDb.RemoveTagFromProduct(product.Id, tag.Id);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error deleting product from database.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return isDeleted;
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
                            string description = reader["Description"].ToString();
                            string madeOf = reader["MadeOf"].ToString();
                            string originCountry = reader["OriginCountry"].ToString();
                            Size size = (Size)(int)reader["Size"];
                            int amountInStock = (int)reader["AmountInStock"];
                            decimal price = (decimal)reader["Price"];
                            bool isVintage = (bool)reader["IsVintage"];
                            int salesCount = (int)reader["SalesCount"];

                            DateOnly? releaseDate = reader["ReleaseDate"] != DBNull.Value
                                ? DateOnly.FromDateTime((DateTime)reader["ReleaseDate"])
                                : null;

                            if (isVintage)
                            {
                                string conditionString = reader["Condition"].ToString();
                                Condition condition = (Condition)Enum.Parse(typeof(Condition), conditionString);
                                product = new VintageProduct(condition, id, name, brand, description, madeOf, originCountry, size, amountInStock, price, new List<Tag>(), GetProductImages(id), salesCount, releaseDate);
                            }
                            else
                            {
                                string? collectionName = reader["CollectionName"].ToString();
                                product = new DefaultProduct(collectionName, id, name, brand, description, madeOf, originCountry, size, amountInStock, price, new List<Tag>(), GetProductImages(id), salesCount, releaseDate);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error retrieving product information from database.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return product;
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
                            string description = reader["Description"].ToString();
                            string madeOf = reader["MadeOf"].ToString();
                            string originCountry = reader["OriginCountry"].ToString();
                            Size size = (Size)(int)reader["Size"];
                            int amountInStock = (int)reader["AmountInStock"];
                            decimal price = (decimal)reader["Price"];
                            bool isVintage = (bool)reader["IsVintage"];
                            int salesCount = (int)reader["SalesCount"];

                            DateOnly? releaseDate = reader["ReleaseDate"] != DBNull.Value
                                ? DateOnly.FromDateTime((DateTime)reader["ReleaseDate"])
                                : null;

                            Product product;

                            if (isVintage)
                            {
                                string conditionString = reader["Condition"].ToString();
                                Condition condition = (Condition)Enum.Parse(typeof(Condition), conditionString);
                                product = new VintageProduct(condition, id, name, brand, description, madeOf, originCountry, size, amountInStock, price, new List<Tag>(), GetProductImages(id), salesCount, releaseDate);
                            }

                            else
                            {
                                string? collectionName = reader["CollectionName"].ToString();
                                product = new DefaultProduct(collectionName, id, name, brand, description, madeOf, originCountry, size, amountInStock, price, new List<Tag>(), GetProductImages(id), salesCount, releaseDate);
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

        public List<Product> SearchProducts(string search, bool? isVintage)
        {
            List<Product> products = new List<Product>();

            try
            {
                using (SqlCommand cmd = GetCommand(SEARCH_PRODUCTS))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Search", string.IsNullOrEmpty(search) ? (object)DBNull.Value : $"%{search}%");

                    if (isVintage.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@IsVintage", isVintage.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@IsVintage", DBNull.Value);
                    }

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = (int)reader["Id"];
                            string name = reader["Name"].ToString();
                            string brand = reader["Brand"].ToString();
                            string description = reader["Description"].ToString();
                            string madeOf = reader["MadeOf"].ToString();
                            string originCountry = reader["OriginCountry"].ToString();
                            Size size = (Size)(int)reader["Size"];
                            int amountInStock = (int)reader["AmountInStock"];
                            decimal price = (decimal)reader["Price"];
                            bool isVintageResult = (bool)reader["IsVintage"];
                            int salesCount = (int)reader["SalesCount"];

                            DateOnly? releaseDate = reader["ReleaseDate"] != DBNull.Value
                                ? DateOnly.FromDateTime((DateTime)reader["ReleaseDate"])
                                : null;

                            Product product;

                            if (isVintageResult)
                            {
                                string conditionString = reader["Condition"].ToString();
                                Condition condition = (Condition)Enum.Parse(typeof(Condition), conditionString);
                                product = new VintageProduct(condition, id, name, brand, description, madeOf, originCountry, size, amountInStock, price, new List<Tag>(), GetProductImages(id), salesCount, releaseDate);
                            }
                            else
                            {
                                string? collectionName = reader["CollectionName"].ToString();
                                product = new DefaultProduct(collectionName, id, name, brand, description, madeOf, originCountry, size, amountInStock, price, new List<Tag>(), GetProductImages(id), salesCount, releaseDate);
                            }

                            products.Add(product);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error searching for products in database.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return products;
        }
        public List<Product> SearchProductsPaged(string search, bool? isVintage, int skip, int take)
        {
            List<Product> products = new List<Product>();

            try
            {
                using (SqlCommand cmd = GetCommand(SEARCH_PRODUCTS_PAGED))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Search", string.IsNullOrEmpty(search) ? (object)DBNull.Value : $"%{search}%");
                    cmd.Parameters.AddWithValue("@IsVintage", isVintage.HasValue ? (object)isVintage.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Skip", skip);
                    cmd.Parameters.AddWithValue("@Take", take);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = (int)reader["Id"];
                            string name = reader["Name"].ToString();
                            string brand = reader["Brand"].ToString();
                            string description = reader["Description"].ToString();
                            string madeOf = reader["MadeOf"].ToString();
                            string originCountry = reader["OriginCountry"].ToString();
                            Size size = (Size)(int)reader["Size"];
                            int amountInStock = (int)reader["AmountInStock"];
                            decimal price = (decimal)reader["Price"];
                            bool isVintageResult = (bool)reader["IsVintage"];
                            int salesCount = (int)reader["SalesCount"];

                            DateOnly? releaseDate = reader["ReleaseDate"] != DBNull.Value
                                ? DateOnly.FromDateTime((DateTime)reader["ReleaseDate"])
                                : null;

                            Product product;

                            if (isVintageResult)
                            {
                                string conditionString = reader["Condition"].ToString();
                                Condition condition = (Condition)Enum.Parse(typeof(Condition), conditionString);
                                product = new VintageProduct(condition, id, name, brand, description, madeOf, originCountry, size, amountInStock, price, new List<Tag>(), GetProductImages(id), salesCount, releaseDate);
                            }
                            else
                            {
                                string? collectionName = reader["CollectionName"].ToString();
                                product = new DefaultProduct(collectionName, id, name, brand, description, madeOf, originCountry, size, amountInStock, price, new List<Tag>(), GetProductImages(id), salesCount, releaseDate);
                            }

                            products.Add(product);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error searching for paged products in database.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return products;
        }
        public bool ProductExists(string name, string brand)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(PRODUCT_EXISTS))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Brand", brand);

                    int productCount = (int)cmd.ExecuteScalar();
                    return productCount > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error checking product existence in the database.", ex);
            }
            finally
            {
                CloseConnection();
            }
        }

        public int CountProductsBySearch(string search, bool? isVintage)
        {
            try
            {
                OpenConnection();

                using (SqlCommand cmd = GetCommand(COUNT_PRODUCTS_BY_SEARCH))
                {
                    cmd.Parameters.AddWithValue("@Search", string.IsNullOrEmpty(search) ? (object)DBNull.Value : $"%{search}%");
                    cmd.Parameters.AddWithValue("@IsVintage", isVintage.HasValue ? (object)isVintage.Value : DBNull.Value);

                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while counting products: " + ex.Message);
            }
            finally
            {
                CloseConnection();
            }
        }

        // Image management methods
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
                throw new Exception("Error retrieving product images from database.", ex);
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
                throw new Exception("Error adding product image to database.", ex);
            }
            finally
            {
                CloseConnection();
            }
        }
        public void DeleteProductImage(int imageId)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(DELETE_PRODUCT_IMAGE))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@ImageId", imageId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error deleting product image from database.", ex);
            }
            finally
            {
                CloseConnection();
            }
        }

        public int GetImageIdByUrl(string imageUrl)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(GET_IMAGE_ID_BY_URL))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@ImageUrl", imageUrl);

                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error retrieving image ID from database.", ex);
            }
            finally
            {
                CloseConnection();
            }
        }


    }
}
