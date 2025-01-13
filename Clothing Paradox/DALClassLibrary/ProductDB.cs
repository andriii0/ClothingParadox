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
            ORDER BY Id DESC
            OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
        ";

        private const string SEARCH_PRODUCTS_PAGED_BY_PARAMS = @"
            SELECT DISTINCT P.*
            FROM Products P
            INNER JOIN ProductTags PT ON P.Id = PT.ProductId
            INNER JOIN Tags T ON PT.TagId = T.Id
            WHERE 
                (@Name IS NULL OR P.Name LIKE '%' + @Name + '%') AND
                (@Brand IS NULL OR P.Brand LIKE '%' + @Brand + '%') AND
                (@CollectionName IS NULL OR P.CollectionName LIKE '%' + @CollectionName + '%') AND
                (@IncludeVintage IS NULL OR @IncludeVintage = 1 OR (@IncludeVintage = 0 AND P.IsVintage = 0)) AND
                (@Condition IS NULL OR P.Condition = @Condition) AND
                (@Tags IS NULL OR 
                (
                    SELECT COUNT(DISTINCT TagId) 
                    FROM ProductTags PT2 
                    INNER JOIN Tags T2 ON PT2.TagId = T2.Id 
                    WHERE PT2.ProductId = P.Id AND T2.Name IN (SELECT value FROM STRING_SPLIT(@Tags, ','))
                ) = (SELECT COUNT(value) FROM STRING_SPLIT(@Tags, ',')))
            ORDER BY P.Id DESC 
            OFFSET ISNULL(@Skip, 0) ROWS FETCH NEXT ISNULL(@Take, 10) ROWS ONLY;

        ";

        private const string PRODUCT_EXISTS = @"
            SELECT COUNT(*)
            FROM Products
            WHERE Name = @Name AND Brand = @Brand;
        ";

        private const string COUNT_PRODUCTS_BY_SEARCH = "SELECT COUNT(*) FROM Products WHERE (@Search IS NULL OR Name LIKE @Search OR Brand LIKE @Search OR CollectionName LIKE @Search) AND (@IsVintage IS NULL OR IsVintage = @IsVintage);";
        private const string COUNT_PRODUCTS_BY_PARAMS = @"
            SELECT COUNT(DISTINCT P.Id)
            FROM Products P
            LEFT JOIN ProductTags PT ON P.Id = PT.ProductId
            LEFT JOIN Tags T ON PT.TagId = T.Id
            WHERE
                (@Name IS NULL OR P.Name LIKE '%' + @Name + '%') AND
                (@Brand IS NULL OR P.Brand LIKE '%' + @Brand + '%') AND
                (@CollectionName IS NULL OR P.CollectionName LIKE '%' + @CollectionName + '%') AND
                (@IncludeVintage IS NULL OR @IncludeVintage = 1 OR (@IncludeVintage = 0 AND P.IsVintage = 0)) AND
                (@Condition IS NULL OR P.Condition = @Condition) AND
                (@Tags IS NULL OR NOT EXISTS (
                    SELECT 1
                    FROM STRING_SPLIT(@Tags, ',') AS TagFilter
                    WHERE TagFilter.value NOT IN (
                        SELECT T2.Name
                        FROM ProductTags PT2
                        INNER JOIN Tags T2 ON PT2.TagId = T2.Id
                        WHERE PT2.ProductId = P.Id
                    )
                ));
        ";


        private ITagDAL tagDb;
        private IProductImageDAL imageDal;
        private IDiscountDAL discountDal;

        public ProductDB(ITagDAL tagDb, IProductImageDAL imageDal, IDiscountDAL discountDal)
        {
            this.tagDb = tagDb;
            this.imageDal = imageDal;
            this.discountDal = discountDal;
        }

        private Product CreateProductFromReader(SqlDataReader reader)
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

            Discount? discount = discountDal.GetDiscountByProductId(id);

            if (isVintageResult)
            {
                string conditionString = reader["Condition"].ToString();
                Condition condition = (Condition)Enum.Parse(typeof(Condition), conditionString);
                return new VintageProduct(
                    condition,
                    id,
                    name,
                    brand,
                    description,
                    madeOf,
                    originCountry,
                    size,
                    amountInStock,
                    price,
                    tagDb.GetProductTags(id),
                    imageDal.GetProductImages(id),
                    salesCount,
                    releaseDate, discount: discountDal.GetDiscountByProductId(id)
                    );
            }
            else
            {
                string? collectionName = reader["CollectionName"].ToString();
                return new DefaultProduct(
                    collectionName,
                    id,
                    name,
                    brand,
                    description,
                    madeOf,
                    originCountry,
                    size,
                    amountInStock,
                    price,
                    tagDb.GetProductTags(id),
                    imageDal.GetProductImages(id),
                    salesCount,
                    releaseDate, discount: discountDal.GetDiscountByProductId(id)
                );
            }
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
                            imageDal.AddProductImage(productId, imageUrl);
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

                    var existingTagIds = tagDb.GetProductTags(product.Id).Select(t => t.Id);
                    var productTagIds = product.Tags.Select(t => t.Id);

                    var tagsToAdd = productTagIds.Except(existingTagIds);

                    var tagsToRemove = existingTagIds.Except(productTagIds);

                    foreach (var tagId in tagsToAdd)
                    {
                        tagDb.AddTagToProduct(product.Id, tagId);
                    }

                    foreach (var tagId in tagsToRemove)
                    {
                        tagDb.RemoveTagFromProduct(product.Id, tagId);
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
                OpenConnection();

                if (product.Tags != null && product.Tags.Count > 0)
                {
                    foreach (Tag tag in product.Tags)
                    {
                        tagDb.RemoveTagFromProduct(product.Id, tag.Id);
                    }
                }

                imageDal.DeleteProductImages(product.Id);

                using (SqlCommand cmd = GetCommand(DELETE_PRODUCT))
                {
                    cmd.Parameters.AddWithValue("@Id", product.Id);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    isDeleted = rowsAffected > 0;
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
                            product = CreateProductFromReader(reader);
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
                            products.Add(CreateProductFromReader(reader));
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
                            products.Add(CreateProductFromReader(reader));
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

        public List<Product> SearchProductsPaged(
            string? name = null,
            string? brand = null,
            string? collectionName = null,
            bool? includeVintage = null,
            Condition? condition = null,
            List<Tag>? tags = null,
            int skip = 0,
            int take = 10)
        {
            List<Product> products = new List<Product>();

            try
            {
                using (SqlCommand cmd = GetCommand(SEARCH_PRODUCTS_PAGED_BY_PARAMS))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Name", string.IsNullOrEmpty(name) ? (object)DBNull.Value : name);
                    cmd.Parameters.AddWithValue("@Brand", string.IsNullOrEmpty(brand) ? (object)DBNull.Value : brand);
                    cmd.Parameters.AddWithValue("@CollectionName", string.IsNullOrEmpty(collectionName) ? (object)DBNull.Value : collectionName);
                    cmd.Parameters.AddWithValue("@IncludeVintage", includeVintage.HasValue ? (object)includeVintage.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Condition", condition.HasValue ? (object)condition.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Tags", tags == null || tags.Count == 0 ? (object)DBNull.Value : string.Join(",", tags.Select(tag => tag.Name)));
                    cmd.Parameters.AddWithValue("@Skip", skip);
                    cmd.Parameters.AddWithValue("@Take", take);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(CreateProductFromReader(reader));
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error searching for paged products with filters in database.", ex);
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
        public int CountProductsBySearch(
            string? name = null,
            string? brand = null,
            string? collectionName = null,
            bool? includeVintage = null,
            Condition? condition = null,
            List<Tag>? tags = null)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(COUNT_PRODUCTS_BY_PARAMS))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Name", string.IsNullOrEmpty(name) ? (object)DBNull.Value : name);
                    cmd.Parameters.AddWithValue("@Brand", string.IsNullOrEmpty(brand) ? (object)DBNull.Value : brand);
                    cmd.Parameters.AddWithValue("@CollectionName", string.IsNullOrEmpty(collectionName) ? (object)DBNull.Value : collectionName);
                    cmd.Parameters.AddWithValue("@IncludeVintage", includeVintage.HasValue ? (object)(includeVintage.Value ? 1 : 0) : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Condition", condition.HasValue ? (object)condition.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Tags", tags == null || tags.Count == 0 ? (object)DBNull.Value : string.Join(",", tags.Select(tag => tag.Name)));

                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error counting products with filters in database.", ex);
            }
            finally
            {
                CloseConnection();
            }
        }
    }
}
