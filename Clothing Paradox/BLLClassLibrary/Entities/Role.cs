using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class Role
    {
        public int id { get; private set; }
        public string name { get; private set; }

        public Role(int id, string name)
        {
            this.id = id;
            this.name = name;
        }
    }
}
