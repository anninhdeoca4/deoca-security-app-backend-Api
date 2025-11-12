using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO
{
    public class CheckInRequest
    {
        public required string Code { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
