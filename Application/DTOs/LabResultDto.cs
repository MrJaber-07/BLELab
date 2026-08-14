using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class LabResultDto
    {
        public int Id { get; set; }

        public int PatientId { get; set; }

        public string TestType { get; set; } = string.Empty;

        public DateTime CollectionDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public string? Remarks { get; set; }
    }
}
