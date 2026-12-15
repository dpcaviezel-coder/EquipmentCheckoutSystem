using System;
using System.Diagnostics;


namespace EquipmentCheckoutSystem
{
    class Program
    {

        static void Main()
        {

            EmployeeManager employeeManager = new EmployeeManager();
            EquipmentManager equipmentManager = new EquipmentManager();
            CheckoutManager checkoutManager = new CheckoutManager();
            employeeManager.LoadEmployees();
            equipmentManager.LoadEquipment();
            checkoutManager.LoadCheckoutRecords();

            EmployeeFolder employeeFolder = new EmployeeFolder();
            EquipmentFolder equipmentFolder = new EquipmentFolder();

            Employee employee1 = new(
                1010,
                "Reinan Tatsuki",
                Department.Engineering
);

            Employee employee2 = new(
                2020,
                "Haisley Lindon",
                Department.HumanResources
            );

            Employee employee3 = new(
                3030,
                "Eisley Palette",
                Department.Logistics
            );

            Equipment equipment1 = new(
                101,
                "Dell Latitude 5550",
                Category.Laptop,
                Condition.New
            );

            Equipment equipment2 = new(
                102,
                "Logitech MX Master 3",
                Category.Mouse,
                Condition.Good
            );

            Equipment equipment3 = new(
                103,
                "Corsair K70 Pro",
                Category.Keyboard,
                Condition.Fair
            );


            CheckoutRecord record1 = new CheckoutRecord(
                111111,
                "Engineering Laptop Checkout",
                employee1,
                equipment2,
                new DateTime(2026, 12, 5),
                new DateTime(2026, 12, 9),
                true
            );

            CheckoutRecord record2 = new CheckoutRecord(
                222222,
                "Keyboard Assignment",
                employee2,
                equipment3,
                new DateTime(2026, 12, 9),
                default(DateTime),
                false
            );

            CheckoutRecord record3 = new CheckoutRecord(
                333333,
                "Temporary Laptop Loan",
                employee3,
                equipment1,
                new DateTime(2026, 12, 3),
                new DateTime(2026, 12, 4),
                true
            );

            checkoutManager.AddCheckoutRecord(record1);
            checkoutManager.AddCheckoutRecord(record2);
            checkoutManager.AddCheckoutRecord(record3);

            CheckoutRecords recordsMenu = new CheckoutRecords(
            employeeManager,
            equipmentManager,
            checkoutManager);

            bool running = true;

            while (running)
            {
                Console.WriteLine("Welcome to the Equipment Checkout System! Which Folder do you want to access\n");
                Console.WriteLine("====== Main Menu ======");
                Console.WriteLine("Please make a selection");
                Console.WriteLine("1. Employee Folder");
                Console.WriteLine("2. Equipment Folder");
                Console.WriteLine("3. Checkout Records");
                Console.WriteLine("4. Exit");
                Console.WriteLine("=======================\n");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        {
                            employeeFolder.EmployeeMenu(employeeManager);
                            break;
                        }

                    case 2:
                        {
                            equipmentFolder.EquipmentMenu(equipmentManager); 
                            break;
                        }

                    case 3:
                        {
                            recordsMenu.CheckoutRecordsMenu();
                            break;
                        }

                    case 4:
                        {
                            employeeManager.SaveEmployees();
                            equipmentManager.SaveEquipment();
                            checkoutManager.SaveCheckoutRecords();
                            Console.WriteLine("Closing Equipment Checkout System. Goodbye!");
                            running = false;
                            break;
                        }

                    default:
                        Console.WriteLine("Invalid characters your input must be a number. Please enter a valid number.");
                        break;

                }
            }
        }
    }
}