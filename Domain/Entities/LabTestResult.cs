using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class LabTestResult
    {
        public int Id { get; set; }
        public string SampleName { get; set; } = string.Empty;
        public decimal PhLevel { get; set; }
        public string LabLocation { get; set; } = string.Empty;
        public string ValidationStatus { get; set; } = "Pending";
    }
}
