using ApplicationCore.Contract.Repository;
using ApplicationCore.Contract.Services;
using ApplicationCore.Entities;
using ApplicationCore.Model.Request;
using ApplicationCore.Model.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class EmployeeServiceAsync : IEmployeeServiceAsync
    {
        private readonly IEmployeeRepositoryAsync _employeeRepository;

        public EmployeeServiceAsync(IEmployeeRepositoryAsync employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<int> CreateAsync(EmployeeRequest request)
        {
            var entity = MapToEntity(request);
            return await _employeeRepository.InsertAsync(entity);
        }

        public async Task<int> UpdateAsync(EmployeeRequest request)
        {
            if (request.EmployeeID == null) return 0;

            var existing = await _employeeRepository.GetByIdAsync(request.EmployeeID.Value);
            if (existing == null) return 0;

            // Update fields
            existing.LastName = request.LastName;
            existing.FirstName = request.FirstName;
            existing.Title = request.Title;
            existing.TitleOfCourtesy = request.TitleOfCourtesy;
            existing.BirthDate = request.BirthDate;
            existing.HireDate = request.HireDate;
            existing.Address = request.Address;
            existing.City = request.City;
            existing.Region = request.Region;
            existing.PostalCode = request.PostalCode;
            existing.Country = request.Country;
            existing.HomePhone = request.HomePhone;
            existing.Extension = request.Extension;
            existing.Photo = request.Photo;
            existing.Notes = request.Notes;
            existing.ReportsTo = request.ReportsTo;
            existing.PhotoPath = request.PhotoPath;

            return await _employeeRepository.UpdateAsync(existing);
        }

        public async Task<IEnumerable<EmployeeResponse>> GetAllAsync()
        {
            var entities = await _employeeRepository.GetAllAsync();
            return entities.Select(MapToResponse).ToList();
        }

        public async Task<EmployeeResponse?> GetByIdAsync(int id)
        {
            var entity = await _employeeRepository.GetByIdAsync(id);
            if (entity == null) return null;
            return MapToResponse(entity);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _employeeRepository.DeleteAsync(id);
        }

        private static Employee MapToEntity(EmployeeRequest request)
        {
            return new Employee
            {
                EmployeeID = request.EmployeeID ?? 0,
                LastName = request.LastName,
                FirstName = request.FirstName,
                Title = request.Title,
                TitleOfCourtesy = request.TitleOfCourtesy,
                BirthDate = request.BirthDate,
                HireDate = request.HireDate,
                Address = request.Address,
                City = request.City,
                Region = request.Region,
                PostalCode = request.PostalCode,
                Country = request.Country,
                HomePhone = request.HomePhone,
                Extension = request.Extension,
                Photo = request.Photo,
                Notes = request.Notes,
                ReportsTo = request.ReportsTo,
                PhotoPath = request.PhotoPath
            };
        }

        private static EmployeeResponse MapToResponse(Employee entity)
        {
            return new EmployeeResponse
            {
                EmployeeID = entity.EmployeeID,
                LastName = entity.LastName,
                FirstName = entity.FirstName,
                Title = entity.Title,
                TitleOfCourtesy = entity.TitleOfCourtesy,
                BirthDate = entity.BirthDate,
                HireDate = entity.HireDate,
                Address = entity.Address,
                City = entity.City,
                Region = entity.Region,
                PostalCode = entity.PostalCode,
                Country = entity.Country,
                HomePhone = entity.HomePhone,
                Extension = entity.Extension,
                Photo = entity.Photo,
                Notes = entity.Notes,
                ReportsTo = entity.ReportsTo,
                PhotoPath = entity.PhotoPath
            };
        }
    }
}
