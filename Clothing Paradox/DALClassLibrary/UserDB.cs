using System;
using System.Data.SqlClient;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Interfaces.DALInterfaces;
using DALClassLibrary;

namespace DAL
{
    public class UserDB : MainDB, IUserDAL
    {
        private const string CREATE_USER = "INSERT INTO Users (Id, Name, DateOfBirth, PhoneNumber, Email, Address, Password, Role) OUTPUT INSERTED.Id VALUES (@Id, @Name, @DateOfBirth, @PhoneNumber, @Email, @Address, @Password, @Role);";
        private const string READ_USER = "SELECT Id, Name, DateOfBirth, PhoneNumber, Email, Address, Role FROM Users WHERE Id = @Id;";
        private const string UPDATE_USER = "UPDATE Users SET Name = @Name, DateOfBirth = @DateOfBirth, PhoneNumber = @PhoneNumber, Email = @Email, Address = @Address, Role = @Role WHERE Id = @Id;";
        private const string DELETE_USER = "DELETE FROM Users WHERE Id = @Id;";
        private const string CHECK_PASSWORD = "SELECT Password FROM Users WHERE Id = @Id;";
        private const string READ_USER_BY_EMAIL= "SELECT Id, Name, DateOfBirth, PhoneNumber, Email, Address, Password, Role FROM Users WHERE Email = @Email;";
        private const string GET_ALL_USERS = "SELECT Id, Name, DateOfBirth, PhoneNumber, Email, Address, Password, Role FROM Users;";

        public int? AddUser(User user, int password)
        {
            int? newUserId = null;
            try
            {
                using (SqlCommand cmd = GetCommand(CREATE_USER))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Id", user.Id);
                    cmd.Parameters.AddWithValue("@Name", user.Name);
                    cmd.Parameters.AddWithValue("@DateOfBirth", (object)user.DateOfBirth ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Address", (object)user.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Password", password);

                    Role role = user is Customer ? Role.Customer : ((Employee)user).Role;
                    cmd.Parameters.AddWithValue("@Role", role.ToString());

                    newUserId = (int?)cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                newUserId = null;
                throw new Exception("Something went wrong...");
            }
            finally
            {
                CloseConnection();
            }
            return newUserId;
        }


        public int? UpdateUser(User user)
        {
            int? updatedUserId = null;
            try
            {
                using (SqlCommand cmd = GetCommand(UPDATE_USER))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Id", user.Id);
                    cmd.Parameters.AddWithValue("@Name", user.Name);
                    cmd.Parameters.AddWithValue("@DateOfBirth", (object)user.DateOfBirth ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Address", (object)user.Address ?? DBNull.Value);

                    Role role = user is Customer ? Role.Customer : ((Employee)user).Role;
                    cmd.Parameters.AddWithValue("@Role", role.ToString());

                    int rowsAffected = cmd.ExecuteNonQuery();
                    updatedUserId = rowsAffected > 0 ? user.Id : (int?)null;
                }
            }
            catch (SqlException ex)
            {
                updatedUserId = null;
                throw new Exception("Something went wrong...");
            }
            finally
            {
                CloseConnection();
            }
            return updatedUserId;
        }


        public int? DeleteUser(User user)
        {
            int? deletedUserId = null;
            try
            {
                using (SqlCommand cmd = GetCommand(DELETE_USER))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Id", user.Id);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    deletedUserId = rowsAffected > 0 ? user.Id : (int?)null;
                }
            }
            catch (SqlException ex)
            {
                deletedUserId = null;
                throw new Exception("Something went wrong...");
            }
            finally
            {
                CloseConnection();
            }
            return deletedUserId;
        }

        public User GetUserInfo(int id)
        {
            User? user = null;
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
                            string name = reader["Name"].ToString();
                            DateOnly? dateOfBirth = reader["DateOfBirth"] as DateOnly?;
                            string phoneNumber = reader["PhoneNumber"].ToString();
                            string email = reader["Email"].ToString();
                            string address = reader["Address"] as string;
                            string password = ""; 

                            Role role = (Role)Enum.Parse(typeof(Role), reader["Role"].ToString());

                            if (role == Role.Admin || role == Role.SalesManager)
                            {
                                user = new Employee(id, name, dateOfBirth, phoneNumber, email, address, password, role);
                            }
                            else
                            {
                                user = new Customer(id, name, dateOfBirth, phoneNumber, email, address, password);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                user = null;
                throw new Exception("Something went wrong...");
            }
            finally
            {
                CloseConnection();
            }
            return user;
        }
        public User GetUserInfoByEmail(string email)
        {
            User? user = null;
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
                            int id = (int)reader["Id"];
                            string name = reader["Name"].ToString();
                            DateOnly? dateOfBirth = reader["DateOfBirth"] != DBNull.Value
                                ? DateOnly.FromDateTime(DateTime.Parse(reader["DateOfBirth"].ToString()))
                                : null;
                            string phoneNumber = reader["PhoneNumber"].ToString();
                            string address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : null;
                            string password = reader["Password"].ToString();

                            Role role = (Role)Enum.Parse(typeof(Role), reader["Role"].ToString());

                            if (role == Role.Customer)
                            {
                                user = new Customer(id, name, dateOfBirth, phoneNumber, email, address, password);
                            }
                            else
                            {
                                user = new Employee(id, name, dateOfBirth, phoneNumber, email, address, password, role);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                user = null;
                throw new Exception("Something went wrong...", ex);
            }
            finally
            {
                CloseConnection();
            }

            return user;
        }


        public bool CheckPassword(User user, string password)
        {
            bool isPasswordCorrect = false;
            try
            {
                using (SqlCommand cmd = GetCommand(CHECK_PASSWORD))
                {
                    OpenConnection();

                    cmd.Parameters.AddWithValue("@Id", user.Id);

                    object result = cmd.ExecuteScalar();
                    if (result != null && result.ToString() == password)
                    {
                        isPasswordCorrect = true;
                    }

                }
            }
            catch (SqlException ex)
            {
                isPasswordCorrect = false;
                throw new Exception("Something went wrong...");
            }
            finally
            {
                CloseConnection();
            }
            return isPasswordCorrect;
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
                            int id = (int)reader["Id"];
                            string name = reader["Name"].ToString();
                            DateOnly? dateOfBirth = reader["DateOfBirth"] != DBNull.Value
                                ? DateOnly.FromDateTime(DateTime.Parse(reader["DateOfBirth"].ToString()))
                                : null;
                            string phoneNumber = reader["PhoneNumber"].ToString();
                            string email = reader["Email"].ToString();
                            string address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : null;
                            string password = reader["Password"].ToString();
                            Role role = (Role)Enum.Parse(typeof(Role), reader["Role"].ToString());

                            if (role == Role.Customer)
                            {
                                users.Add(new Customer(id, name, dateOfBirth, phoneNumber, email, address, password));
                            }
                            else
                            {
                                users.Add(new Employee(id, name, dateOfBirth, phoneNumber, email, address, password, role));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Something went wrong while retrieving users", ex);
            }
            finally
            {
                CloseConnection();
            }

            return users;
        }

    }
}
