using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;

namespace DALClassLibrary
{
    public class TagDB: MainDB, ITagDAL
    {
        private const string ADD_PRODUCT_TAG  = "INSERT INTO ProductTags (ProductId, TagId) VALUES (@ProductId, @TagId)";
        private const string GET_PRODUCT_TAGS = "SELECT Tags.* FROM Tags INNER JOIN ProductTags ON Tags.Id = ProductTags.TagId WHERE ProductTags.ProductId = @ProductId;";
        private const string GET_ALL_TAGS = "SELECT * FROM Tags;";

        public bool AddTag(Tag tag)
        {
            throw new NotImplementedException();
        }

        public bool UpdateTag(Tag tag)
        {
            throw new NotImplementedException();
        }

        public bool DeleteTag(Tag tag)
        {
            throw new NotImplementedException();
        }
        public bool AddTagToProduct(int productId, int tagId)
        {
            bool result = false;

            try
            {
                using (SqlCommand cmd = GetCommand(ADD_PRODUCT_TAG))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    cmd.Parameters.AddWithValue("@TagId", tagId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    result = rowsAffected > 0; 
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

            return result;
        }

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
        public List<Tag> GetAllTags()
        {
            List<Tag> tags = new List<Tag>();

            try
            {
                using (SqlCommand cmd = GetCommand(GET_ALL_TAGS))
                {
                    OpenConnection();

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
                throw new Exception("Error fetching all tags.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return tags;
        }
    }
}
