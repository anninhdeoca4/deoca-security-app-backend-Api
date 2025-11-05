using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Entities
{
    public class Position
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        // Navigation property
        public ICollection<Employee>? Employees { get; set; }
    }
}
