using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class LabTestResultDto
    {
        public int Id { get; set; }
        public string SampleName { get; set; }
        public decimal PhLevel { get; set; }
        public string LabLocation { get; set; }
        public string ValidationStatus { get; set; }

        public string Region => LabLocation?.ToLower() switch
        {
            "delhi" => "North Zone",
            "mumbai" or "pune" => "West Zone",
            "bangalore" or "chennai" => "South Zone",
            "kolkata" => "East Zone",
            _ => "Central Hub"
        };
    }
}
