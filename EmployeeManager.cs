using System.ComponentModel.Design;
using System.Text.Json;

namespace EquipmentCheckoutSystem
{
    public class EmployeeManager
    {
        private List<Employee> employees = new();


        public void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }

        public void RemoveEmployee(Employee employee)
        {
            employees.Remove(employee);
        }

        public void EditEmployee(Employee employee, int newId, string newName, Department newDepartment)
        {
            Employee existingEmployee = SearchEmployeeById(employee.Id);

            if (existingEmployee != null)
            {
                existingEmployee.Id = newId;
                existingEmployee.Name = newName;
                existingEmployee.Department = newDepartment;

                Console.WriteLine("Employee updated successfully.");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
        }

        public void SaveEmployees()
        {
            try
            {
                string json = JsonSerializer.Serialize(employees,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText("employees.json", json);

                Console.WriteLine("Employees saved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving employees: {ex.Message}");
            }
        }

        public void LoadEmployees()
        {
            if (File.Exists("employees.json"))
            {
                string json = File.ReadAllText("employees.json");
                employees = JsonSerializer.Deserialize<List<Employee>>(json) ?? new List<Employee>();
            }
        }

        public void ClearAllEmployees()
        {
            employees.Clear();
        }

        public void ViewSingularEmployee(Employee employee)
        {
            Console.WriteLine("\n====== Employee Found ======");
            Console.WriteLine($"Employee ID: {employee.Id}");
            Console.WriteLine($"Employee's Name: {employee.Name}");
            Console.WriteLine($"Employee's Department: {employee.Department}");
            Console.WriteLine($"============================\n");
        }
        public void ViewEmployees()
        {
            Console.WriteLine("\n==== Employees ====");
            foreach (Employee employee in employees)
            {
                Console.WriteLine($"\n ID: {employee.Id}");
                Console.WriteLine($"Name: {employee.Name}");
                Console.WriteLine($"Department: {employee.Department}\n");
            }
            Console.WriteLine("===================\n");
        }

        public Employee? SearchEmployeeById(int id)
        {
            if (id <= 0)
            {
                Console.WriteLine("Number must be greater than 0. Please try again");
                return null;
            }

            foreach (var employee in employees)
            {
                if (employee.Id == id)
                {
                    return employee;
                }
            }

            return null;
        }

        public Employee? SearchEmployeeByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Error. You cannot leave the Name blank");
                return null;
            }

            foreach (var employee in employees)
            {
                if (employee.Name.Equals(
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return employee;
                }
            }

            return null;
        }
    }
}