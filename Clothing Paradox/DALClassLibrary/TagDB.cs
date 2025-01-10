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
        private const string ADD_TAG = "INSERT INTO Tags (Name) VALUES (@Name)";
        private const string DELETE_TAG = "DELETE FROM Tags WHERE Id = @Id";
        private const string UPDATE_TAG = "UPDATE Tags SET Name = @Name WHERE Id = @Id";
        private const string ADD_PRODUCT_TAG  = "INSERT INTO ProductTags (ProductId, TagId) VALUES (@ProductId, @TagId)";
        private const string REMOVE_PRODUCT_TAG = "DELETE FROM ProductTags WHERE ProductId = @ProductId AND TagId = @TagId";
        private const string GET_PRODUCT_TAGS = "SELECT Tags.* FROM Tags INNER JOIN ProductTags ON Tags.Id = ProductTags.TagId WHERE ProductTags.ProductId = @ProductId;";
        private const string GET_ALL_TAGS = "SELECT * FROM Tags;";
        private const string IS_TAG_ASSIGNED_TO_PRODUCT = "SELECT COUNT(*) FROM ProductTags WHERE ProductId = @ProductId AND TagId = @TagId";
        private const string GET_PRODUCT_IDS_BY_TAGS = "SELECT DISTINCT ProductId FROM ProductTags WHERE TagId IN (@TagIds)";

        public bool AddTag(Tag tag)
        {
            bool result = false;

            try
            {
                using (SqlCommand cmd = GetCommand(ADD_TAG))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Name", tag.Name);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    result = rowsAffected > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error adding a tag.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return result;
        }

        public bool UpdateTag(Tag tag)
        {
            bool result = false;

            try
            {
                using (SqlCommand cmd = GetCommand(UPDATE_TAG))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Name", tag.Name);
                    cmd.Parameters.AddWithValue("@Id", tag.Id);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    result = rowsAffected > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error updating the tag.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return result;
        }

        public bool DeleteTag(Tag tag)
        {
            bool result = false;

            try
            {
                using (SqlCommand cmd = GetCommand(DELETE_TAG))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Id", tag.Id);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    result = rowsAffected > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error deleting the tag.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return result;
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

        public bool RemoveTagFromProduct(int productId, int tagId)
        {
            bool result = false;

            try
            {
                using (SqlCommand cmd = GetCommand(REMOVE_PRODUCT_TAG))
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
                throw new Exception("Error removing the tag from the product.", ex);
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
        public bool IsTagAssignedToProduct(int productId, int tagId)
        {
            bool isAssigned = false;

            try
            {
                using (SqlCommand cmd = GetCommand(IS_TAG_ASSIGNED_TO_PRODUCT))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    cmd.Parameters.AddWithValue("@TagId", tagId);

                    int count = (int)cmd.ExecuteScalar();
                    isAssigned = count > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error checking if the tag is assigned to the product.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return isAssigned;
        }
        public List<int> GetProductIdsByTags(List<int> tagIds)
        {
            if (tagIds == null || tagIds.Count == 0)
            {
                throw new ArgumentException("Tag IDs cannot be null or empty.", nameof(tagIds));
            }

            List<int> productIds = new List<int>();

            try
            {
                using (SqlCommand cmd = GetCommand(GET_PRODUCT_IDS_BY_TAGS))
                {
                    OpenConnection();

                    string tagIdsParameter = string.Join(",", tagIds);
                    cmd.CommandText = cmd.CommandText.Replace("@TagIds", tagIdsParameter);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productIds.Add((int)reader["ProductId"]);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Error fetching product IDs by tags.", ex);
            }
            finally
            {
                CloseConnection();
            }

            return productIds;
        }
    }
}