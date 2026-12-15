namespace EquipmentCheckoutSystem
{

    public class EmployeeFolder
    {
        public void EmployeeMenu(EmployeeManager employeeManager)
        {
            employeeManager.LoadEmployees();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==== Employee Folder ====");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Remove Employee");
                Console.WriteLine("3. Edit Employee");
                Console.WriteLine("4. Delete All Employees");
                Console.WriteLine("5. Search Employee by ID");
                Console.WriteLine("6. Search Employee by Name");
                Console.WriteLine("7. View Employees");
                Console.WriteLine("8. Return to Main Menu");
                Console.WriteLine("=========================\n");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Add Employee");
                        Console.Write("Enter new Employee's ID Number:");
                        if (!int.TryParse(Console.ReadLine(), out int newEmployeeId))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid Employee ID Number");
                            continue;
                        }

                        Console.Write("Enter Employee's First and Last Name:");
                        string newEmployeeName = Console.ReadLine() ?? string.Empty;
                        {
                            Console.WriteLine("Cannot leave the Employee's Name blank");
                        }

                        Console.Write("Enter the Department Number they work in: (0 - 15)");
                        foreach (Department dept in Enum.GetValues<Department>())
                        {
                            Console.WriteLine($"{(int)dept} - {dept}");
                        }

                        Console.Write("Enter the Department Number they work in (0-15): ");

                        if (!int.TryParse(Console.ReadLine(), out int departmentChoice))
                        {
                            Console.WriteLine("Invalid input.");
                            return;
                        }

                        if (!Enum.IsDefined(typeof(Department), departmentChoice))
                        {
                            Console.WriteLine("Invalid department number.");
                            return;
                        }

                        Department department = (Department)departmentChoice;

                        Console.WriteLine($"Selected Department: {department}");

                        Employee newEmployee =
                            new Employee(
                            newEmployeeId,
                            newEmployeeName,
                            department);

                        employeeManager.AddEmployee(
                                newEmployee);

                        Console.WriteLine(
                                "Employee added successfully.");

                        break;

                    case 2:
                        Console.WriteLine("Remove Employee");
                        Console.Write("Enter the ID Number of the Employee you want to Remove:");
                        if (!int.TryParse(Console.ReadLine(), out int removeEmployee))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid Employee ID Number.");
                            continue;
                        }

                        Employee? employeeToRemove =
                            employeeManager.SearchEmployeeById(removeEmployee);

                        if (employeeToRemove == null)
                        {
                            Console.WriteLine("Employee not found.");
                            continue;
                        }

                        employeeManager.RemoveEmployee(employeeToRemove);

                        break;

                    case 3:
                        Console.WriteLine("Edit Employee");
                        Console.Write("Enter the ID Number of the employee you want to Edit:");
                        if (!int.TryParse(Console.ReadLine(), out int editEmployee))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid Employee ID Number.");
                            continue;
                        }

                        Employee? employeeToEdit =
                            employeeManager.SearchEmployeeById(editEmployee);

                        if (employeeToEdit == null)
                        {
                            Console.WriteLine("Employee not found.");
                            continue;
                        }

                        Console.Write("Enter new Employee ID (leave blank to keep current): ");
                        string newIdInput = Console.ReadLine();
                        int newId = employeeToEdit.Id;
                        if (!string.IsNullOrWhiteSpace(newIdInput))
                        {
                            if (!int.TryParse(newIdInput, out newId))
                            {
                                Console.WriteLine("Invalid input. Keeping current ID.");
                                newId = employeeToEdit.Id;
                            }
                        }

                        Console.Write("Enter new Employee Name (leave blank to keep current): ");
                        string newName = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(newName))
                        {
                            newName = employeeToEdit.Name;
                        }

                        Console.WriteLine("Departments:");
                        foreach (Department dept in Enum.GetValues<Department>())
                        {
                            Console.WriteLine($"{(int)dept} - {dept}");
                        }
                        Console.Write("Enter new Department Number (leave blank to keep current): ");
                        string newDeptInput = Console.ReadLine();
                        Department newDepartment = employeeToEdit.Department;
                        if (!string.IsNullOrWhiteSpace(newDeptInput))
                        {
                            if (int.TryParse(newDeptInput, out int deptChoice) && Enum.IsDefined(typeof(Department), deptChoice))
                            {
                                newDepartment = (Department)deptChoice;
                            }
                            else
                            {
                                Console.WriteLine("Invalid input. Keeping current department.");
                            }
                        }

                        employeeManager.EditEmployee(employeeToEdit, newId, newName, newDepartment);

                        break;

                    case 4:
                        employeeManager.ClearAllEmployees();
                        Console.WriteLine("All Employees successfully deleted.");
                        break;

                    case 5:
                        Console.WriteLine("Search Employee by ID");
                        Console.WriteLine("Enter the ID Number of the Employee you want to find:");
                        if (!int.TryParse(Console.ReadLine(), out int searchEmployeeID))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid Employee ID Number");
                            continue;
                        }

                        Employee? employeeToSearch =
                            employeeManager.SearchEmployeeById(searchEmployeeID);

                        if (employeeToSearch == null)
                        {
                            Console.WriteLine("Employee not found.");
                            continue;
                        }

                        employeeManager.ViewSingularEmployee(employeeToSearch);
                        
                        break;

                    case 6:
                        Console.WriteLine("Search Employee by Name");
                        Console.WriteLine("Enter the name of the Employee you are searching for:");
                        string employeeName = Console.ReadLine() ?? string.Empty;

                        if (string.IsNullOrWhiteSpace(employeeName))
                        {
                            Console.WriteLine("Cannot leave the Employee's Name blank.");
                            continue;
                        }

                        Employee? employeeNameToSearch =
                            employeeManager.SearchEmployeeByName(employeeName);

                        if (employeeNameToSearch == null)
                        {
                            Console.WriteLine("Employee not found");
                            continue;
                        }

                        employeeManager.ViewSingularEmployee(employeeNameToSearch);

                        
                        break;

                    case 7:
                        employeeManager.ViewEmployees();
                        break;

                    case 8:
                        employeeManager.SaveEmployees();
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid characters your input must be a number. Please enter a valid number.");
                        break;
                }
            }

        }
    }
    }
    
