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
        public Role Role {get; private set; }

        public Employee(int id, string name, DateOnly? dateOfBirth, string phoneNumber, string email, string? address, string passwordHash, Role role) : base(id, name, dateOfBirth, phoneNumber, email, address, passwordHash)
        {
            this.Role = role;
        }

    }
}
