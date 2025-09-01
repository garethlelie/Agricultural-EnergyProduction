using System.ComponentModel.DataAnnotations;

namespace Agri_EnergyAPI.Model
{
    // Represents an employee entity in the Agri-Energy system
    public class Employee
    {
        // Primary key for the employee
        [Key]
        public int EmployeeID { get; set; }

        // Employee's first name (required, max length 50 characters)

        [Required]
        public string EmployeeName { get; set; }

        // Employee's last name (required, max length 50 characters)

        [Required]
        public string EmployeeLastName { get; set; }

        // Employee's age (required, must be between 18 and 100)
        //Protection Feature

        [Required]
        public int EmployeeAge { get; set; }

        // Employee's email (required, must be a valid email format, max length 20)

        [Required]
        public string EmployeeEmail { get; set; }

        // Employee's unique username for login (required, max length 50)

        [Required]
        public string EmployeeUsername { get; set; }

        // Employee's password (required, max length 50) — should be hashed in real applications
        //Fix this Later Gareth

        [Required]
        public string EmployeePassword { get; set; }
    }
}
