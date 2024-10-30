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
        private const string CREATE_USER = "INSERT INTO Users (Id, Name, DateOfBirth, PhoneNumber, Email, Address, Password) OUTPUT INSERTED.Id VALUES (@Id, @Name, @DateOfBirth, @PhoneNumber, @Email, @Address, @Password);";
        private const string READ_USER = "SELECT Id, Name, DateOfBirth, PhoneNumber, Email, Address, Password FROM Users WHERE Id = @Id;";
        private const string UPDATE_USER = "UPDATE Users SET Name = @Name, DateOfBirth = @DateOfBirth, PhoneNumber = @PhoneNumber, Email = @Email, Address = @Address WHERE Id = @Id;";
        private const string DELETE_USER = "DELETE FROM Users WHERE Id = @Id;";
        private const string READ_USER_BY_EMAIL = "SELECT Id, Name, DateOfBirth, PhoneNumber, Email, Address, Password FROM Users WHERE Email = @Email;";
        private const string GET_ALL_USERS = "SELECT Id, Name, DateOfBirth, PhoneNumber, Email, Address, Password FROM Users;";
        private const string ADD_EMPLOYEE_ROLE = "INSERT INTO Employees (Id, Role) VALUES (@Id, @Role);";
        private const string GET_EMPLOYEE_ROLE = "SELECT Role FROM Employees WHERE Id = @Id;";
        private const string UPDATE_EMPLOYEE_ROLE = "IF EXISTS (SELECT 1 FROM Employees WHERE Id = @Id) UPDATE Employees SET Role = @Role WHERE Id = @Id ELSE INSERT INTO Employees (Id, Role) VALUES (@Id, @Role);";
        private const string DELETE_EMPLOYEE_ROLE = "DELETE FROM Employees WHERE Id = @Id;";

        public int? AddUser(User user)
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
                    cmd.Parameters.AddWithValue("@Password", user.PasswordHash);

                    newUserId = (int?)cmd.ExecuteScalar();
                }

                if (user is Employee employee)
                {
                    AddEmployeeRole(newUserId.Value, employee.Role);
                }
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

                    int rowsAffected = cmd.ExecuteNonQuery();
                    updatedUserId = rowsAffected > 0 ? user.Id : (int?)null;
                }

                if (user is Employee employee)
                {
                    UpdateEmployeeRole(employee.Id, employee.Role);
                }
                else
                {
                    DeleteEmployeeRole(user.Id);
                }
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
            finally
            {
                CloseConnection();
            }
            return deletedUserId;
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
                            user = CreateUserFromReader(reader);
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
                            user = CreateUserFromReader(reader);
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
                            users.Add(CreateUserFromReader(reader));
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

        private User CreateUserFromReader(SqlDataReader reader)
        {
            int id = (int)reader["Id"];
            string name = reader["Name"].ToString();
            DateOnly? dateOfBirth = reader["DateOfBirth"] != DBNull.Value ? DateOnly.FromDateTime((DateTime)reader["DateOfBirth"]) : null;
            string phoneNumber = reader["PhoneNumber"].ToString();
            string email = reader["Email"].ToString();
            string address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : null;
            string passwordHash = reader["Password"].ToString();

            Role? role = GetEmployeeRole(id);

            return role.HasValue
                ? new Employee(id, name, dateOfBirth, phoneNumber, email, address, passwordHash, role.Value)
                : new Customer(id, name, dateOfBirth, phoneNumber, email, address, passwordHash);
        }

        //employees role methods
        private Role? GetEmployeeRole(int userId)
        {
            Role? role = null;
            using (SqlCommand cmd = GetCommand(GET_EMPLOYEE_ROLE))
            {
                OpenConnection();
                cmd.Parameters.AddWithValue("@Id", userId);

                object result = cmd.ExecuteScalar();
                role = result != null ? (Role)Enum.Parse(typeof(Role), result.ToString()) : (Role?)null;
            }
            return role;
        }

        public void AddEmployeeRole(int userId, Role role)
        {
            using (SqlCommand cmd = GetCommand(ADD_EMPLOYEE_ROLE))
            {
                OpenConnection();
                cmd.Parameters.AddWithValue("@Id", userId);
                cmd.Parameters.AddWithValue("@Role", role.ToString());
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateEmployeeRole(int userId, Role role)
        {
            using (SqlCommand cmd = GetCommand(UPDATE_EMPLOYEE_ROLE))
            {
                OpenConnection();
                cmd.Parameters.AddWithValue("@Id", userId);
                cmd.Parameters.AddWithValue("@Role", role.ToString());
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteEmployeeRole(int userId)
        {

            using (SqlCommand cmd = GetCommand(DELETE_EMPLOYEE_ROLE))
            {
                OpenConnection();
                cmd.Parameters.AddWithValue("@Id", userId);
                cmd.ExecuteNonQuery();
            }
        }

    }
}
