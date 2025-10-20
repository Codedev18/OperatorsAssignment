namespace OperatorsAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create first Employee object and assign values
            Employee emp1 = new Employee()
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe"
            };

            // Create second Employee object and assign values
            Employee emp2 = new Employee()
            {
                Id = 1,
                FirstName = "Jane",
                LastName = "Smith"
            };

            // Compare employees using overloaded == operator and display result
            Console.WriteLine($"Are emp1 and emp2 equal? {emp1 == emp2}");

            // Compare employees using overloaded != operator and display result
            Console.WriteLine($"Are emp1 and emp2 not equal? {emp1 != emp2}");
        }
    }
}