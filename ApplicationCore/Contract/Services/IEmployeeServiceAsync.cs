using ApplicationCore.Model.Request;
using ApplicationCore.Model.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationCore.Contract.Services
{
   
        public interface IEmployeeServiceAsync
        {
            Task<int> CreateAsync(EmployeeRequest request);
            Task<int> UpdateAsync(EmployeeRequest request);
            Task<IEnumerable<EmployeeResponse>> GetAllAsync();
            Task<EmployeeResponse?> GetByIdAsync(int id);
            Task<int> DeleteAsync(int id);
        }
    
}
