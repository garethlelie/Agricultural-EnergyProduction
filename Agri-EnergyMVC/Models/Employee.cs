using System.ComponentModel.DataAnnotations;

namespace Agri_EnergyMVC.Models
{
    // Represents an Employee in the Agri-Energy system
    public class Employee
    {
        // Primary key for the Employee table
        [Key]
        public int EmployeeID { get; set; }

        // Employee's first name (required)
        [Required]
        public string EmployeeName { get; set; }

        // Employee's last name (required)
        [Required]
        public string EmployeeLastName { get; set; }

        // Employee's age (required)
        [Required]
        public int EmployeeAge { get; set; }

        // Employee's email address (optional, must be a valid email format if provided)
        [EmailAddress]
        public string EmployeeEmail { get; set; }

        // Employee's unique username used for login (required)
        [Required]
        public string EmployeeUsername { get; set; }

        // Employee's password (required)
        // In a real-world application, this should be hashed and not stored as plain text
        [Required]
        public string EmployeePassword { get; set; }
    }
}
