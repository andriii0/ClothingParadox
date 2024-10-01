using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;

namespace BLLClassLibrary.Interfaces.DALInterfaces
{
    public interface IEmployeeDAL
    {
        public int? CreateEmployee(Employee employee, byte[] password);
        public Account? AuthorizeEmployee(string email, string password);
        public Employee ReadEmployeeById(int id);
        public Employee[] ReadSeveralEmployees(int quantity, int offset);
        public bool UpdateEmployee(Employee employee);
        public bool DeleteEmployee(Employee employee);
    }
}
