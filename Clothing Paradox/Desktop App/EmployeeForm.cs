using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLLClassLibrary.Entities;

namespace Desktop_App
{
    public partial class EmployeeForm : Form
    {
        private User employee;
        public EmployeeForm(User employee)
        {
            InitializeComponent();
            this.employee = employee;
        }
    }
}
