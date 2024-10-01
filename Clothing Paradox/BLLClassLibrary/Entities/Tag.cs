using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class Tag
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Type { get; private set; }

        public Tag(int id, string name, string Type)
        {
            this.Id = id;
            this.Name = name;
            this.Type = Type;
        }

    }
}