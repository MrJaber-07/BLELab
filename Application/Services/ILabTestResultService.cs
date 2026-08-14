using Application.DTOs;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface ILabTestResultService
    {
        Task<IEnumerable<LabTestResultDto>> GetAllAsync();
        Task UpdateStatusAsync(int id, UpdateValidationStatusDto dto);
        Task<LabTestResultDto> CreateAsync(LabTestResult labTestResult);
        Task DeleteAsync(int id);
        Task<int> BulkImportCsvAsync(IFormFile file);
        Task<LabTestResultDto> GetByIdAsync(int id);
    }
}
