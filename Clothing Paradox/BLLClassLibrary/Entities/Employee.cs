using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Enums;

namespace BLLClassLibrary.Entities
{
    public class Employee: User
    {
        private List<Role> roles;

        public Employee(int id, string name, DateOnly dateOfBirth, string phoneNumber, string email, string? address, int password, List<Role> roles) : base(id, name, dateOfBirth, phoneNumber, email, address, password)
        {
            this.roles = roles ?? new List<Role>();
        }

        public void AddRole(Role role)
        {
            if (!roles.Contains(role))
            {
                roles.Add(role);
            }
        }

        public void RemoveRole(Role role)
        {
            roles.Remove(role);
        }
    }
}
