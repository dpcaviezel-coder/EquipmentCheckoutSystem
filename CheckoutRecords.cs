namespace EquipmentCheckoutSystem
{
    public class CheckoutRecords
    {
        private readonly EmployeeManager employeeManager;
        private readonly EquipmentManager equipmentManager;
        private readonly CheckoutManager checkoutManager;

        public CheckoutRecords(
           EmployeeManager employeeManager,
           EquipmentManager equipmentManager,
           CheckoutManager checkoutManager)
        {
            this.employeeManager = employeeManager;
            this.equipmentManager = equipmentManager;
            this.checkoutManager = checkoutManager;
        }

        public void CheckoutRecordsMenu()
        {

            checkoutManager.LoadCheckoutRecords();


            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== Checkout Records Menu ===");
                Console.WriteLine("1. Checkout Equipment");
                Console.WriteLine("2. Return Equipment");
                Console.WriteLine("3. Add Checkout Record");
                Console.WriteLine("4. Remove Checkout Record");
                Console.WriteLine("5. Edit Checkout Record");
                Console.WriteLine("6. View Checkout Records");
                Console.WriteLine("7. Clear All Checkout Records");
                Console.WriteLine("8. Search Checkout Records by ID");
                Console.WriteLine("9. Search Checkout Records by Name");
                Console.WriteLine("10. Return to Main Menu");
                Console.WriteLine("=============================\n");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Checkout Equipment");
                        Console.Write("Enter Checkout Record ID: ");

                        if (!int.TryParse(Console.ReadLine(), out int checkoutRecordId))
                        {
                            Console.WriteLine("Invalid input.");
                            continue;
                        }

                        CheckoutRecord? checkoutRecord =
                            checkoutManager.SearchCheckoutRecordById(checkoutRecordId);

                        if (checkoutRecord == null)
                        {
                            Console.WriteLine("Record not found.");
                            continue;
                        }

                        checkoutManager.CheckOutEquipment(checkoutRecord, true);

                        Console.WriteLine("Equipment checked out successfully.");
                        break;

                    case 2:
                        Console.WriteLine("Return Equipment");

                        Console.Write("Enter Checkout Record ID: ");

                        if (!int.TryParse(Console.ReadLine(), out int returnRecordId))
                        {
                            Console.WriteLine("Invalid input.");
                            continue;
                        }

                        CheckoutRecord? returnRecord =
                            checkoutManager.SearchCheckoutRecordById(returnRecordId);

                        if (returnRecord == null)
                        {
                            Console.WriteLine("Record not found.");
                            continue;
                        }

                        returnRecord.IsReturned = true;
                        returnRecord.DateReturned = DateTime.Now;

                        Console.WriteLine("Equipment returned successfully.");
                        break;

                    case 3:
                        Console.WriteLine("Add Checkout Record");

                        Console.Write("Enter Checkout Record ID: ");

                        if (!int.TryParse(Console.ReadLine(), out int recordId))
                        {
                            Console.WriteLine("Invalid input.");
                            continue;
                        }

                        Console.Write("Enter Checkout Record Name: ");
                        string recordName = Console.ReadLine() ?? string.Empty;

                        if (string.IsNullOrWhiteSpace(recordName))
                        {
                            Console.WriteLine("Record name cannot be blank.");
                            continue;
                        }

                        Console.Write("Employee ID: ");

                        if (!int.TryParse(Console.ReadLine(), out int employeeId))
                        {
                            Console.WriteLine("Invalid Employee ID.");
                            continue;
                        }

                        Employee? employee =
                            employeeManager.SearchEmployeeById(employeeId);

                        if (employee == null)
                        {
                            Console.WriteLine("Employee not found.");
                            continue;
                        }

                        Console.Write("Equipment ID: ");

                        if (!int.TryParse(Console.ReadLine(), out int equipmentId))
                        {
                            Console.WriteLine("Invalid Equipment ID.");
                            continue;
                        }

                        Equipment? equipment =
                            equipmentManager.SearchEquipmentById(equipmentId);

                        if (equipment == null)
                        {
                            Console.WriteLine("Equipment not found.");
                            continue;
                        }

                        Console.Write("Checkout Date (yyyy-MM-dd): ");

                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime checkoutDate))
                        {
                            Console.WriteLine("Invalid date.");
                            continue;
                        }

                        Console.Write("Return Date (yyyy-MM-dd): ");

                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime returnDate))
                        {
                            Console.WriteLine("Invalid date.");
                            continue;
                        }

                        if (returnDate < checkoutDate)
                        {
                            Console.WriteLine("Return date cannot be before checkout date.");
                            continue;
                        }

                        CheckoutRecord newRecord = new CheckoutRecord(
                            recordId,
                            recordName,
                            employee,
                            equipment,
                            checkoutDate,
                            returnDate,
                            true
                        );

                        checkoutManager.AddCheckoutRecord(newRecord);

                        Console.WriteLine("Checkout record added successfully.");
                        break;

                    case 4:
                        Console.Write("Enter record ID to remove: ");

                        if (!int.TryParse(Console.ReadLine(), out int removeId))
                        {
                            Console.WriteLine("Invalid input.");
                            continue;
                        }

                        CheckoutRecord? recordToRemove =
                            checkoutManager.SearchCheckoutRecordById(removeId);

                        if (recordToRemove == null)
                        {
                            Console.WriteLine("Record not found.");
                            continue;
                        }

                        checkoutManager.RemoveCheckoutRecord(recordToRemove);

                        Console.WriteLine("Checkout record removed successfully.");
                        break;

                    case 5:
                        Console.Write("Enter record ID to edit: ");

                        if (!int.TryParse(Console.ReadLine(), out int editId))
                        {
                            Console.WriteLine("Invalid input.");
                            continue;
                        }

                        CheckoutRecord? recordToEdit =
                            checkoutManager.SearchCheckoutRecordById(editId);

                        if (recordToEdit == null)
                        {
                            Console.WriteLine("Record not found.");
                            continue;
                        }

                        checkoutManager.EditCheckoutRecord(recordToEdit);

                        Console.WriteLine("Checkout record edited successfully.");
                        break;

                    case 6:
                        checkoutManager.ViewCheckoutRecords();
                        break;

                    case 7:
                        checkoutManager.ClearAllCheckoutRecords();
                        Console.WriteLine("All checkout records cleared.");
                        break;

                    case 8:
                        Console.WriteLine("Search Checkout Records by ID");
                        Console.Write("Enter Checkout Record ID: ");

                        if (!int.TryParse(Console.ReadLine(), out int searchId))
                        {
                            Console.WriteLine("Invalid input.");
                            continue;
                        }

                        CheckoutRecord? idToSearch = checkoutManager.SearchCheckoutRecordById(searchId);

                        if (idToSearch == null)
                        {
                            Console.WriteLine("Record not found.");
                            continue;
                        }

                        checkoutManager.ViewSingularCheckoutRecord(idToSearch);
                        break;

                    case 9:
                        Console.WriteLine("Search Checkout Records by Name");
                        Console.Write("Enter Checkout Record Name: ");
                        string name = Console.ReadLine() ?? string.Empty;

                        if (string.IsNullOrWhiteSpace(name))
                        {
                            Console.WriteLine("Record name cannot be blank.");
                            continue;
                        }

                        CheckoutRecord? nameToSearch = checkoutManager.SearchCheckoutRecordByName(name);

                        if (nameToSearch == null)
                        {
                            Console.WriteLine("Record not found.");
                            continue;
                        }

                        checkoutManager.ViewSingularCheckoutRecord(nameToSearch);
                        break;

                        case 10:
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please select a valid option.");
                        break;
                }
            }
        }
    }
}
