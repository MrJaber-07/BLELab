using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IPdfReportService
    {
        byte[] GenerateLabReport(LabTestResult sample, string weatherCondition, decimal temperature);
    }
}
