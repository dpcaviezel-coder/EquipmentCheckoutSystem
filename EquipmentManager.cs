using System.Text.Json;

namespace EquipmentCheckoutSystem
{
    public class EquipmentManager
    {
        private List<Equipment> equipmentList = new();
        private List<CheckoutRecord> checkoutRecords = new();

        public void AddEquipment(Equipment equip)
        {
            equipmentList.Add(equip);
        }

        public void RemoveEquipment(Equipment equip)
        {
            equipmentList.Remove(equip);
        }


        public void EditEquipment(Equipment equip, int newAssetId, string newAssetName, Category newCategory, Condition newCondition)
        {
             Equipment existingEquipment = SearchEquipmentById(equip.AssetId);
                    if (existingEquipment != null)
                    {
                        existingEquipment.AssetId = newAssetId;
                        existingEquipment.AssetName = newAssetName;
                        existingEquipment.Category = newCategory;
                        existingEquipment.Condition = newCondition;

                        Console.WriteLine("Equipment has updated successfully");
                    }
                    else
                    {
                        Console.WriteLine("Equipment not found");
                    }
                }

        public void SaveEquipment()
        {
            try
            {
                string json = JsonSerializer.Serialize(equipmentList,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText("equipment.json", json);

                Console.WriteLine("Equipment saved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving equipment: {ex.Message}");
            }
        }

        public void LoadEquipment()
        {
            if (File.Exists("equipment.json"))
            {
                string json = File.ReadAllText("equipment.json");

                equipmentList = JsonSerializer.Deserialize<List<Equipment>>(json)
                            ?? new List<Equipment>();
            }
        }


        public void ClearAllEquipment()
        {
            equipmentList.Clear();
        }

        public Equipment? SearchEquipmentByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be blank.");
                return null;
            }

            foreach (Equipment equipment in equipmentList)
            {
                if (equipment.AssetName.Equals(
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return equipment;
                }
            }
            return null;
        }

        public Equipment? SearchEquipmentById(int id)
        {
            if (id <= 0)
            {
                Console.WriteLine("The Asset ID must be greater than 0. Please try again");
                return null;
            }
            foreach (var equipment in equipmentList)
            {
                if (equipment.AssetId == id)
                {
                    return equipment;
                }
            }
            return null;
        }


        public void ReturnEquipment(CheckoutRecord checkoutRecord, bool success)
        {
            if (success && checkoutRecord != null)
            {
                checkoutRecord.IsReturned = true;
                checkoutRecord.DateReturned = DateTime.Now;
            }
        }

        public void ViewSingularEquipment(Equipment equipment)
        {
            Console.WriteLine("\n====== Equipment Found ======");
            Console.WriteLine($"Asset ID: {equipment.AssetId}");
            Console.WriteLine($"Asset Name: {equipment.AssetName}");
            Console.WriteLine($"Category: {equipment.Category}");
            Console.WriteLine($"Condition: {equipment.Condition}");
            Console.WriteLine("=============================\n");
        }

        public void ViewEquipment()
        {
            Console.WriteLine("\n==== All Available Equipment ====");
            foreach (Equipment equipment in equipmentList)
            {
                Console.WriteLine($"\nAsset ID: {equipment.AssetId}");
                Console.WriteLine($"Asset Name: {equipment.AssetName}");
                Console.WriteLine($"Category: {equipment.Category}");
                Console.WriteLine($"Condition: {equipment.Condition}\n");
            }
            Console.WriteLine("=================================\n");
        }
    }
}