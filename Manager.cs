using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company
{
    /// <summary>
    /// Represents a manager who is an employee with an additional annual bonus percentage.
    /// </summary>
    /// <remarks>The <see cref="Manager"/> class extends the <see cref="Employee"/> class by adding
    /// functionality      to calculate a monthly salary that includes a prorated annual bonus and to provide additional
    /// information about the manager's bonus percentage.</remarks>
    internal class Manager : Employee
    {
        int _bonusPercentage;

        /// <summary>
        /// Initializes a new instance of the <see cref="Manager"/> class with the specified personal details, base
        /// salary, and bonus percentage.
        /// </summary>
        /// <remarks>The <paramref name="bonus"/> parameter represents the percentage of the base salary
        /// that will be added as a bonus.</remarks>
        /// <param name="firstName">The first name of the manager.</param>
        /// <param name="lastName">The last name of the manager.</param>
        /// <param name="id">The unique identifier for the manager.</param>
        /// <param name="baseSalary">The base salary of the manager.</param>
        /// <param name="bonus">The bonus percentage to be applied to the manager's base salary.</param>
        public Manager(string firstName, string lastName, string id, decimal baseSalary, int bonus) : base(firstName, lastName, id, baseSalary)
        {
            _bonusPercentage = bonus;
        }

        /// <summary>
        /// Calculates the monthly salary based on the base salary and bonus percentage.
        /// </summary>
        /// <remarks>The calculation includes the base salary and a prorated annual bonus percentage
        /// divided by 12.</remarks>
        /// <returns>The calculated monthly salary as a <see cref="decimal"/> value.</returns>
        public override decimal CalculateMonthlySalary()
        {
            return BaseSalary + BaseSalary * _bonusPercentage / 100 / 12;
        }

        /// <summary>
        /// Retrieves information about the current instance, including bonus percentage details.
        /// </summary>
        /// <returns>A string containing the base information along with the bonus percentage for the year.</returns>
        public override string GetInfo()
        {
           return  base.GetInfo() + $" and have bonus {_bonusPercentage}% for the year";
        }
    }
}
