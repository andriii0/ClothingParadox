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
        // set is public because user info is changeable (Desktop UserInfoForm)
        public int Id { get; set; }
        public string Name { get;  set; }
        public DateOnly? DateOfBirth { get;  set; }   //DateOnly
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? PasswordHash { get; set; } //saving hashed password so set is public 
        public string? PasswordSalt { get; set; }
        public List<Order>? orders { get; private set; }
        public Role Role { get; set; }


        public User(int id, string name, DateOnly? dateOfBirth, string phoneNumber, string email, string? address, string? city, string? country, string? postalCode, string? passwordHash, string? passwordSalt, List<Order>? orders, Role role)
        {
            this.Id = id;
            this.Name = name;
            this.DateOfBirth = dateOfBirth;
            this.PhoneNumber = phoneNumber;
            this.Email = email;
            this.Address = address;
            this.City = city;
            this.Country = country;
            this.PostalCode = postalCode;
            this.PasswordHash = passwordHash;
            this.PasswordSalt = passwordSalt;
            this.orders = orders ?? new List<Order>();
            this.Role = role;
        }
    }
}
