namespace Company
{
    internal class Program
    {
        static void Main(string[] args) 
        {
            List<Employee> employee = new List<Employee>();

            employee.Add(
                new Manager("Oleg", "Kolobko", "m1234561976", 5500.0m, 12)
                );
            employee.Add(
                new Programmer("Pavlo", "Pavlov", "p4395032001", 14.5m)
                );
            employee.Add(
                new Programmer("Igor", "Niconov", "p4352742004", 15.2m)
                );


            for (int i = 0; i < employee.Count; i++)
            {
                decimal salary = employee[i].CalculateMonthlySalary();
                string fullNameEmployee = employee[i].FirstName + " " + employee[i].LastName;

                Console.WriteLine(fullNameEmployee + " " + "total salary : " + salary);
                Console.WriteLine(employee[i].GetInfo());
            }
          
        }


        

   
       
    }
}

