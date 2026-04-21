using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationCore.Model.Request
{
    
        public class EmployeeRequest
        {
            // Optional for create (ignored by DB) and populated for update
            public int? EmployeeID { get; set; }

            [Required]
            public string LastName { get; set; } = null!;

            [Required]
            public string FirstName { get; set; } = null!;

            public string? Title { get; set; }
            public string? TitleOfCourtesy { get; set; }
            public DateTime? BirthDate { get; set; }
            public DateTime? HireDate { get; set; }
            public string? Address { get; set; }
            public string? City { get; set; }
            public string? Region { get; set; }
            public string? PostalCode { get; set; }
            public string? Country { get; set; }
            public string? HomePhone { get; set; }
            public string? Extension { get; set; }

            // Keep as byte[] to match entity; change to IFormFile or base64 string if your API accepts file uploads.
            public byte[]? Photo { get; set; }

            public string? Notes { get; set; }
            public int? ReportsTo { get; set; }
            public string? PhotoPath { get; set; }
        
    }
}
