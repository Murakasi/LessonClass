using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company
{
  /// <summary>
  /// Represents a programmer employee with an hourly rate and tracks hours worked for salary calculation.
  /// </summary>
  /// <remarks>This class extends the Employee type to model programmers who are compensated based on hours
  /// worked. Use the HourlyRate property to specify the hourly wage, and provide the number of hours worked to
  /// calculate the monthly salary. The CalculateMonthlySalary method returns the total salary based on the current
  /// hourly rate and hours worked.</remarks>
    internal class Programmer : Employee
    {
        decimal _hoursWorked;
        decimal _hourlyRate;

        
   /// <summary>
   /// Initializes a new instance of the Programmer class with the specified name, identifier, and hourly rate.
   /// </summary>
   /// <param name="firstName">The first name of the programmer. Cannot be null or empty.</param>
   /// <param name="lastName">The last name of the programmer. Cannot be null or empty.</param>
   /// <param name="id">The unique identifier for the programmer. Cannot be null or empty.</param>
   /// <param name="hourlyRate">The hourly compensation rate for the programmer. Must be a non-negative value.</param>
        public Programmer(
            string firstName, string lastName, string id, decimal hourlyRate) :
            base(firstName, lastName, id)
        {
            HourlyRate = hourlyRate;
            _hoursWorked = 50;
        }

        /// <summary>
        /// Gets or sets the total number of hours worked during the pay period.
        /// </summary>
        /// <remarks>The value must be greater than 0 and less than 160. Values outside this range will be
        /// ignored.</remarks>
        public decimal HoursWorked
        {
            get => _hoursWorked;
            set
            {
                if(value > 0 && value < 160)
                {
                    _hoursWorked = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the hourly rate for compensation. The value must be greater than or equal to 12.5.
        /// </summary>
        /// <remarks>If a value less than 12.5 is assigned, the property value will not be
        /// updated.</remarks>
        public decimal HourlyRate
        {
            get => _hourlyRate;
            set
            {
                if(value >= 12.5M)
                {
                    _hourlyRate = value;
                }
            }
        }

        /// <summary>
        /// Calculates the monthly salary based on the hourly rate and total hours worked.
        /// </summary>
        /// <returns>The total monthly salary as a decimal value.</returns>
        public override decimal CalculateMonthlySalary()
        {
            return _hourlyRate * _hoursWorked;
        }
    }
}
