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

        public void AddTag(Tag tag)
        {
            throw new NotImplementedException();
        }

        public void UpdateTag(Tag tag)
        {
            throw new NotImplementedException();
        }

        public void DeleteTag(Tag tag)
        {
            throw new NotImplementedException();
        }
        public void AddTagToProduct(int productId, int tagId)
        {
            try
            {
                using (SqlCommand cmd = GetCommand(ADD_PRODUCT_TAG))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    cmd.Parameters.AddWithValue("@TagId", tagId);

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

    }
}
