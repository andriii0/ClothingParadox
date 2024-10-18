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

    }
}
