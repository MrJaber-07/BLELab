using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class UpdateStatusDto
    {
        public string Status { get; set; } = string.Empty;

        public string? Remarks { get; set; }
    }
}
