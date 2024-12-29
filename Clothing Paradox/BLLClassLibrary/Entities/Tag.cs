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

        public Tag(int id, string name)
        {
            this.Id = id;
            this.Name = name;
        }

        public override bool Equals(object obj)
        {
            if (obj is Tag otherTag)
            {
                return this.Id == otherTag.Id;
            }
            return false;
        }
        public override int GetHashCode()
        {
            return Id.GetHashCode(); 
        }
    }
}