using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO
{
    public class CheckInResponseDto
    {
        public string? Fullname {  get; set; }
        public double? Confidence { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public string? Time { get; set; }
    }
}
