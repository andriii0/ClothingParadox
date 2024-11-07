using BLLClassLibrary.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; private set; }
        public DateOnly? DateOfBirth { get; private set; }   //DateOnly
        public string PhoneNumber { get; private set; }
        public string Email { get; private set; }
        public string? Address { get; private set; }
        public string PasswordHash { get; set; } //saving hashed password so set is public 
        public List<Order>? orders { get; private set; }
        public Role Role { get; private set; }


        public User(int id, string name, DateOnly? dateOfBirth, string phoneNumber, string email, string? address, string passwordHash, List<Order>? orders, Role role)
        {
            this.Id = id;
            this.Name = name;
            this.DateOfBirth = dateOfBirth;
            this.PhoneNumber = phoneNumber;
            this.Email = email;
            this.Address = address;
            this.PasswordHash = passwordHash;
            orders = orders ?? new List<Order>();
            this.Role = role;
        }
    }
}
