using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Interfaces.DALInterfaces;
using DALClassLibrary;

namespace DAL
{
    public class UserDB : MainDB, IUserDAL
    {
        private const string CREATE_USER = "INSERT INTO Users (Name, DateOfBirth, PhoneNumber, Email, Address, City, Country, PostalCode, Password, PasswordSalt, Role) OUTPUT INSERTED.Id VALUES (@Name, @DateOfBirth, @PhoneNumber, @Email, @Address, @City, @Country, @PostalCode, @Password, @PasswordSalt, @Role);";
        private const string READ_USER = "SELECT Id, Name, DateOfBirth, PhoneNumber, Email, Address, City, Country, PostalCode, Password, PasswordSalt, Role FROM Users WHERE Id = @Id;";
        private const string READ_USER_BY_EMAIL = "SELECT Id, Name, DateOfBirth, PhoneNumber, Email, Address, City, Country, PostalCode, Password, PasswordSalt, Role FROM Users WHERE Email = @Email;";
        private const string UPDATE_USER = "UPDATE Users SET Name = @Name, DateOfBirth = @DateOfBirth, PhoneNumber = @PhoneNumber, Email = @Email, Address = @Address, City = @City, Country = @Country, PostalCode = @PostalCode, Role = @Role, Password = @Password, PasswordSalt = @PasswordSalt WHERE Id = @Id;";
        private const string DELETE_USER = "DELETE FROM Users WHERE Id = @Id;";
        private const string GET_ALL_USERS = "SELECT Id, Name, DateOfBirth, PhoneNumber, Email, Address, City, Country, PostalCode, Password, PasswordSalt, Role FROM Users;";
        private const string COUNT_USERS = "SELECT COUNT(*) FROM Users;";


        private IOrderDAL orderDal;

        public UserDB(IOrderDAL orderDal)
        {
            this.orderDal = orderDal;
        }

        public bool AddUser(User user)
        {
            bool success = false;
            try
            {
                using (SqlCommand cmd = GetCommand(CREATE_USER))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Name", user.Name);
                    cmd.Parameters.AddWithValue("@DateOfBirth", user.DateOfBirth.HasValue ? (object)user.DateOfBirth.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Address", (object)user.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@City", (object)user.City ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Country", (object)user.Country ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PostalCode", (object)user.PostalCode ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Password", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@PasswordSalt", user.PasswordSalt);
                    cmd.Parameters.AddWithValue("@Role", user.Role.ToString());

                    int rowsAffected = cmd.ExecuteNonQuery();
                    success = rowsAffected > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("User with this email already exists", ex);
            }
            finally
            {
                CloseConnection();
            }
            return success;
        }

        public bool UpdateUser(User user)
        {
            bool success = false;
            try
            {
                using (SqlCommand cmd = GetCommand(UPDATE_USER))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Id", user.Id);
                    cmd.Parameters.AddWithValue("@Name", user.Name);
                    cmd.Parameters.AddWithValue("@DateOfBirth",
                        user.DateOfBirth.HasValue
                            ? (object)user.DateOfBirth.Value.ToDateTime(TimeOnly.MinValue)
                            : DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Address", (object)user.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@City", (object)user.City ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Country", (object)user.Country ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PostalCode", (object)user.PostalCode ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Role", user.Role.ToString());
                    cmd.Parameters.AddWithValue("@Password", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@PasswordSalt", user.PasswordSalt);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    success = rowsAffected > 0;
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("User with this email already exists", ex);
            }
            finally
            {
                CloseConnection();
            }
            return success;
        }

        public bool DeleteUser(User user)
        {
            bool success = false;
            try
            {
                using (SqlCommand cmd = GetCommand(DELETE_USER))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@Id", user.Id);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    success = rowsAffected > 0;
                }
            }
            finally
            {
                CloseConnection();
            }
            return success;
        }

        public User GetUserInfo(int id)
        {
            User user = null;
            try
            {
                using (SqlCommand cmd = GetCommand(READ_USER))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = CreateUserFromReader(reader, true);
                        }
                    }
                }
            }
            finally
            {
                CloseConnection();
            }
            return user;
        }

        public User GetUserInfoByEmail(string email)
        {
            User user = null;
            try
            {
                using (SqlCommand cmd = GetCommand(READ_USER_BY_EMAIL))
                {
                    OpenConnection();
                    cmd.Parameters.AddWithValue("@Email", email);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = CreateUserFromReader(reader, true);
                        }
                    }
                }
            }
            finally
            {
                CloseConnection();
            }
            return user;
        }

        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            try
            {
                using (SqlCommand cmd = GetCommand(GET_ALL_USERS))
                {
                    OpenConnection();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(CreateUserFromReader(reader, false));
                        }
                    }
                }
            }
            finally
            {
                CloseConnection();
            }
            return users;
        }

        public int GetUserCount()
        {
            int userCount = 0;

            try
            {
                using (SqlCommand cmd = GetCommand(COUNT_USERS))
                {
                    OpenConnection();
                    userCount = (int)cmd.ExecuteScalar();
                }
            }
            finally
            {
                CloseConnection();
            }

            return userCount;
        }

        private User CreateUserFromReader(SqlDataReader reader, bool includePasswordData)
        {
            int id = (int)reader["Id"];
            string name = reader["Name"].ToString();
            DateOnly? dateOfBirth = reader["DateOfBirth"] != DBNull.Value ? DateOnly.FromDateTime((DateTime)reader["DateOfBirth"]) : null;
            string phoneNumber = reader["PhoneNumber"].ToString();
            string email = reader["Email"].ToString();
            string address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : null;
            string city = reader["City"] != DBNull.Value ? reader["City"].ToString() : null;
            string country = reader["Country"] != DBNull.Value ? reader["Country"].ToString() : null;
            string postalCode = reader["PostalCode"] != DBNull.Value ? reader["PostalCode"].ToString() : null;
            Role role = (Role)Enum.Parse(typeof(Role), reader["Role"].ToString());

            if (includePasswordData)
            {
                string passwordHash = reader["Password"].ToString();
                string passwordSalt = reader["PasswordSalt"].ToString();
                return new User(id, name, dateOfBirth, phoneNumber, email, address, city, country, postalCode, passwordHash, passwordSalt, orderDal.GetUserOrders(id), role);
            }
            else
            {
                return new User(id, name, dateOfBirth, phoneNumber, email, address, city, country, postalCode, null, null, orderDal.GetUserOrders(id), role);
            }
        }
    }
}
