using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class WeatherInfoDto
    {
        public string Location { get; set; } = string.Empty;

        public double Temperature { get; set; }

        public string Condition { get; set; } = string.Empty;
    }
}
