using Application.Abstractions;
using Application.Common;
using Application.DTOs;
using Application.Exceptions;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Infrastructure.Services
{
    public class LabTestResultService : ILabTestResultService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LabTestResultService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<LabTestResultDto>> GetAllAsync()
        {
            var repository = _unitOfWork.Repository<LabTestResult>();
            var results = await repository.GetAllAsync();

            return results.Select(entity => new LabTestResultDto
            {
                Id = entity.Id,
                SampleName = entity.SampleName,
                PhLevel = entity.PhLevel,
                LabLocation = entity.LabLocation,
                ValidationStatus = entity.ValidationStatus
            });
        }

        public async Task<LabTestResultDto> GetByIdAsync(int id)
        {
            var repository = _unitOfWork.Repository<LabTestResult>();
            var entity = await repository.GetByIdAsync(id);

            if (entity == null)
            {
                throw new BaseServiceException(
                    $"Lab test result with ID {id} was not found.",
                    ExceptionCodes.ItemNotFound);
            }

            return new LabTestResultDto
            {
                Id = entity.Id,
                SampleName = entity.SampleName,
                PhLevel = entity.PhLevel,
                LabLocation = entity.LabLocation,
                ValidationStatus = entity.ValidationStatus
            };
        }
        public async Task<LabTestResultDto> CreateAsync(LabTestResult entity)
        {
            var repository = _unitOfWork.Repository<LabTestResult>();

            await repository.AddAsync(entity);
            await _unitOfWork.Commit();

            return new LabTestResultDto
            {
                Id = entity.Id,
                SampleName = entity.SampleName,
                PhLevel = entity.PhLevel,
                LabLocation = entity.LabLocation,
                ValidationStatus = entity.ValidationStatus
            };
        }

        public async Task UpdateStatusAsync(int id, UpdateValidationStatusDto dto)
        {
            var repository = _unitOfWork.Repository<LabTestResult>();
            var entity = await repository.GetByIdAsync(id);

            if (entity == null)
            {
                throw new BaseServiceException(
                    $"Lab test result with ID {id} was not found.",
                    ExceptionCodes.ItemNotFound);
            }

            await _unitOfWork.ExecuteSqlInterpolatedAsync(
                $"EXEC sp_UpdateLabResultStatus @Id={id}, @ValidationStatus={dto.ValidationStatus}");
        }

        public async Task<int> BulkImportCsvAsync(IFormFile file)
        {
            var labTestResultsList = new List<LabTestResult>();

            using (var stream = file.OpenReadStream())
            using (var reader = new StreamReader(stream))
            {
                // Read and skip the header line
                string? headerLine = await reader.ReadLineAsync();
                if (headerLine == null) return 0;

                while (!reader.EndOfStream)
                {
                    string? line = await reader.ReadLineAsync();
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // Regex parser to correctly handle commas inside quoted CSV fields
                    string[] columns = Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)");

                    if (columns.Length >= 3)
                    {
                        // Extract and sanitize fields
                        string sampleName = columns[1].Trim('\"', ' ');

                        decimal phLevel = 7.0m;
                        if (decimal.TryParse(columns[2].Trim('\"', ' '), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsedPh))
                        {
                            phLevel = parsedPh;
                        }

                        string labLocation = columns.Length > 3 && !string.IsNullOrWhiteSpace(columns[3])
                            ? columns[3].Trim('\"', ' ')
                            : "Central Hub";

                        string validationStatus = columns.Length > 5 && !string.IsNullOrWhiteSpace(columns[5])
                            ? columns[5].Trim('\"', ' ')
                            : "Pending";

                        var labTestResult = new LabTestResult
                        {
                            SampleName = string.IsNullOrEmpty(sampleName) ? "Unnamed Sample" : sampleName,
                            PhLevel = phLevel,
                            LabLocation = labLocation,
                            ValidationStatus = new[] { "Pending", "Validated", "Failed" }.Contains(validationStatus) ? validationStatus : "Pending"
                        };

                        labTestResultsList.Add(labTestResult);
                    }
                }
            }

            if (labTestResultsList.Any())
            {
                var repository = _unitOfWork.Repository<LabTestResult>();

                foreach (var item in labTestResultsList)
                {
                    await repository.AddAsync(item);
                }

                await _unitOfWork.Commit();
            }

            return labTestResultsList.Count;
        }

        public async Task DeleteAsync(int id)
        {
            var repository = _unitOfWork.Repository<LabTestResult>();
            var entity = await repository.GetByIdAsync(id);

            if (entity == null)
            {
                throw new BaseServiceException(
                    $"Lab test result with ID {id} was not found.",
                    ExceptionCodes.ItemNotFound);
            }

            repository.Remove(entity);
            await _unitOfWork.Commit();
        }
    }
}