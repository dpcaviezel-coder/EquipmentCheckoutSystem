namespace EquipmentCheckoutSystem
{
    public class EquipmentFolder
    {
        public void EquipmentMenu(EquipmentManager equipmentManager)
        {
            equipmentManager.LoadEquipment();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==== Equipment Folder ====");
                Console.WriteLine("1. Add Equipment");
                Console.WriteLine("2. Remove Equipment");
                Console.WriteLine("3. Edit Equipment");
                Console.WriteLine("4. Delete All Equipment");
                Console.WriteLine("5. Search Equipment by ID");
                Console.WriteLine("6. Search Equipment by Name");
                Console.WriteLine("7. View Equipment");
                Console.WriteLine("8. Return to Main Menu");
                Console.WriteLine("==========================\n");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a valid number");
                    continue;
                }
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Add Equipment");
                        Console.Write("Enter Asset ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int equipmentID))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid Asset ID.");
                            continue;
                        }
                        Console.Write("Enter Name of the Asset: ");
                        string assetName = Console.ReadLine() ?? string.Empty;

                        if (string.IsNullOrWhiteSpace(assetName))
                        {
                            Console.WriteLine("Cannot leave the name of the asset blank. Please try again.");
                            continue;
                        }

                        Console.Write("Please select a Category that this Asset falls under: ");

                        foreach (Category selectedCategory in Enum.GetValues<Category>())
                        {
                            Console.WriteLine($"{(int)selectedCategory} - {selectedCategory}");
                        }

                        if (!int.TryParse(Console.ReadLine(), out int categoryChoice) ||
                            !Enum.IsDefined(typeof(Category), categoryChoice))
                        {
                            Console.WriteLine("Invalid category number.");
                            continue;
                        }

                        Category category = (Category)categoryChoice;
                        Console.WriteLine($"Selected Category: {category}");

                        Console.Write("Please select what condition this Asset is in: ");

                        foreach (Condition conditionValue in Enum.GetValues<Condition>())
                        {
                            Console.WriteLine($"{(int)conditionValue} - {conditionValue}");
                        }

                        if (!int.TryParse(Console.ReadLine(), out int conditionChoice) ||
                            !Enum.IsDefined(typeof(Condition), conditionChoice))
                        {
                            Console.WriteLine("Invalid condition number.");
                            continue;
                        }

                        Condition condition = (Condition)conditionChoice;
                        Console.WriteLine($"Selected Condition: {condition}");

                        Equipment newEquipment =
                            new Equipment(
                            equipmentID,
                            assetName,
                            category,
                            condition);

                        equipmentManager.AddEquipment(
                                newEquipment);

                        Console.WriteLine(
                                "Equipment added successfully.");


                        break;

                    case 2:
                        Console.Write("Enter Asset ID of the Equipment you'd like to remove: ");

                        if (!int.TryParse(Console.ReadLine(), out int removeAsset))
                        {
                            Console.WriteLine("Invalid input");
                            return;
                        }

                        Equipment? assetToRemove = equipmentManager.SearchEquipmentById(removeAsset);

                        if (assetToRemove == null)
                        {
                            Console.WriteLine("Asset not found");
                            return;
                        }

                        equipmentManager.RemoveEquipment(assetToRemove);

                        break;

                    case 3:
                        Console.WriteLine("Enter Asset ID of the Equipment you want to edit: ");

                        if (!int.TryParse(Console.ReadLine(), out int editAssetID))
                        {
                            Console.WriteLine("Invalid input");
                            continue;
                        }

                        Equipment? equipmentToEdit = equipmentManager.SearchEquipmentById(editAssetID);

                        if (equipmentToEdit == null)
                        {
                            Console.WriteLine("Equipment not found");
                            continue;
                        }

                        Console.Write("Enter new Asset ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int newAssetId))
                        {
                            Console.WriteLine("Invalid input for Asset ID.");
                            continue;
                        }
                        Console.Write("Enter new Asset Name: ");
                        string newAssetName = Console.ReadLine() ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(newAssetName))
                        {
                            Console.WriteLine("Asset name cannot be blank.");
                            continue;
                        }
                        Console.Write("Select new Category: ");
                        foreach (Category cat in Enum.GetValues<Category>())
                        {
                            Console.WriteLine($"{(int)cat} - {cat}");
                        }
                        if (!int.TryParse(Console.ReadLine(), out int newCategoryChoice) ||
                            !Enum.IsDefined(typeof(Category), newCategoryChoice))
                        {
                            Console.WriteLine("Invalid category number.");
                            continue;
                        }
                        Category newCategory = (Category)newCategoryChoice;

                        Console.Write("Select new Condition: ");
                        foreach (Condition cond in Enum.GetValues<Condition>())
                        {
                            Console.WriteLine($"{(int)cond} - {cond}");
                        }
                        if (!int.TryParse(Console.ReadLine(), out int newConditionChoice) ||
                            !Enum.IsDefined(typeof(Condition), newConditionChoice))
                        {
                            Console.WriteLine("Invalid condition number.");
                            continue;
                        }
                        Condition newCondition = (Condition)newConditionChoice;

                        equipmentManager.EditEquipment(equipmentToEdit, newAssetId, newAssetName, newCategory, newCondition);
                        Console.WriteLine("Equipment updated successfully.");
                        break;

                    case 4:
                        equipmentManager.ClearAllEquipment();
                        Console.WriteLine("All equipment has been cleared.");
                        break;

                    case 5:
                        Console.Write("Enter Asset ID to search: ");
                        if (!int.TryParse(Console.ReadLine(), out int searchId))
                        {
                            Console.WriteLine("Invalid input.");
                            break;
                        }
                        Equipment? foundById = equipmentManager.SearchEquipmentById(searchId);
                        if (foundById == null)
                        {
                            Console.WriteLine("Equipment not found.");
                        }
                        else
                        {
                            equipmentManager.ViewSingularEquipment(foundById);
                        }
                        break;

                    case 6:
                        Console.Write("Enter Asset Name to search: ");
                        string searchName = Console.ReadLine() ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(searchName))
                        {
                            Console.WriteLine("Asset name cannot be blank.");
                            break;
                        }
                        Equipment? foundByName = equipmentManager.SearchEquipmentByName(searchName);
                        if (foundByName == null)
                        {
                            Console.WriteLine("Equipment not found.");
                        }
                        else
                        {
                            equipmentManager.ViewSingularEquipment(foundByName);
                        }
                        break;

                    case 7:
                        equipmentManager.ViewEquipment();
                        break;

                    case 8:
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