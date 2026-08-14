using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class WeatherDto
    {
        public string Location { get; set; }
        public decimal Temperature { get; set; }
        public string Condition { get; set; }
    }
}
