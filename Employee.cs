using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company
{
    /// <summary>
    /// Represents an abstract base class for an employee, providing common properties and functionality  for all
    /// employee types.
    /// </summary>
    /// <remarks>The <see cref="Employee"/> class serves as a foundation for defining employees in a system. 
    /// It includes properties for the employee's first name, last name, unique identifier, and base salary.  Derived
    /// classes can extend this class to include additional functionality or specialized behavior.</remarks>
    public abstract class Employee
    {
        // FirstName, LastName, * Id

        decimal _baseSalary;

        /// <summary>
        /// Initializes a new instance of the <see cref="Employee"/> class with the specified first name, last name, ID,
        /// and base salary.
        /// </summary>
        /// <param name="firstName">The first name of the employee. Cannot be null or empty.</param>
        /// <param name="lastName">The last name of the employee. Cannot be null or empty.</param>
        /// <param name="id">The unique identifier for the employee. Cannot be null or empty.</param>
        /// <param name="baseSalary">The base salary of the employee. Must be a non-negative value.</param>
        public Employee(string firstName, string lastName, string id, decimal baseSalary = 0)
        {
            FirstName = firstName;
            LastName = lastName;
            Id = id;
            BaseSalary = baseSalary;
        }

        /// <summary>
        /// Gets or sets the first name of the individual.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the last name of the individual.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Gets the unique identifier for the entity.
        /// </summary>
        public string Id { get; }

        /// <summary>
        /// Gets or sets the base salary of an employee.
        /// </summary>
        public decimal BaseSalary
        {
            get => _baseSalary;
            set
            {
                if (value >= 0)
                {
                    _baseSalary = value;
                }
            }
        }

        /// <summary>
        /// Calculates the monthly salary for an employee.
        /// </summary>
        /// <returns>The calculated monthly salary as a <see cref="decimal"/> value.</returns>
        public abstract decimal CalculateMonthlySalary();

        /// <summary>
        /// Retrieves a formatted string containing the employee's full name, ID, and base salary.
        /// </summary>
        /// <returns>A string that includes the employee's first name, last name, ID, and base salary.</returns>
        public virtual string GetInfo()
        {
            return $"{FirstName} {LastName} id: {Id} with base selary = {BaseSalary}";
        }
    }
}
