using BLLClassLibrary.Interfaces.DALInterfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALClassLibrary
{
    public class ProductImageDB : MainDB, IProductImageDAL
    {
        private const string ADD_PRODUCT_IMAGE = "INSERT INTO ProductImages (ProductId, ImageUrl) VALUES (@ProductId, @ImageUrl);";
        private const string DELETE_PRODUCT_IMAGE = "DELETE FROM ProductImages WHERE Id = @ImageId;";
        private const string GET_IMAGE_ID_BY_URL = "SELECT Id FROM ProductImages WHERE ImageUrl = @ImageUrl;";
        private const string GET_PRODUCT_IMAGES = "SELECT * FROM ProductImages WHERE ProductId = @ProductId;";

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
