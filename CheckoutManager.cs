using System.Text.Json;

namespace EquipmentCheckoutSystem
{
    public class CheckoutManager
    {
        private List<CheckoutRecord> checkoutRecords = new();

        public void AddCheckoutRecord(CheckoutRecord record)
        {
            checkoutRecords.Add(record);
        }

        public void RemoveCheckoutRecord(CheckoutRecord record)
        {
            checkoutRecords.Remove(record);
        }

        public void EditCheckoutRecord(CheckoutRecord record)
        {
            CheckoutRecord? existingRecord = SearchCheckoutRecordById(record.RecordID);

            if (existingRecord != null)
            {
                existingRecord.RecordID = record.RecordID;
                existingRecord.RecordName = record.RecordName;
                existingRecord.Employee = record.Employee;
                existingRecord.Equipment = record.Equipment;
                existingRecord.DateCheckedOut = record.DateCheckedOut;
                existingRecord.DateReturned = record.DateReturned;
                existingRecord.IsReturned = record.IsReturned;
            }
        }

        public void ClearAllCheckoutRecords()
        {
            checkoutRecords.Clear();
        }

        public void CheckOutEquipment(CheckoutRecord checkoutRecord, bool failed)
        {
            if (failed && checkoutRecord != null)
            {
                checkoutRecord.IsReturned = false;
                checkoutRecord.DateCheckedOut = DateTime.Now;
            }

        }

        public void ViewSingularCheckoutRecord(CheckoutRecord record)
        {
            Console.WriteLine("\n=== Checkout Record Found ===");
            Console.WriteLine($"Record ID: {record.RecordID}");
            Console.WriteLine($"Record Name: {record.RecordName}");
            Console.WriteLine($"Employee: {record.Employee.Name}");
            Console.WriteLine($"Equipment: {record.Equipment.AssetName}");
            Console.WriteLine($"Date Checked Out: {record.DateCheckedOut}");
            Console.WriteLine($"Date Returned: {record.DateReturned}");
            Console.WriteLine($"Returned: {record.IsReturned}");
            Console.WriteLine("=============================\n");
        }

        public void ViewCheckoutRecords()
        {
            Console.WriteLine("\n==== All Checkout Records ====");
            foreach (CheckoutRecord checkout in checkoutRecords)
            {
                Console.WriteLine($"\nEmployee: {checkout.Employee.Name}");
                Console.WriteLine($"Equipment: {checkout.Equipment.AssetName}");
                Console.WriteLine($"Date Checked Out: {checkout.DateCheckedOut}");
                Console.WriteLine($"Date Returned: {checkout.DateReturned}\n");
            }
            Console.WriteLine("==============================");
        }

        public CheckoutRecord? SearchCheckoutRecordById(int id)
        {
            if (id <= 0)
            {
                Console.WriteLine("ID cannot be zero or lower. Please try again.");
                return null;
            }
            foreach (var checkoutRecord in checkoutRecords)
            {
                if (checkoutRecord.RecordID == id)
                {
                    return checkoutRecord;
                }
            }
            return null;
        }

        public CheckoutRecord? SearchCheckoutRecordByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("You cannot leave the Checkout Record Name blank. Please try again");
                return null;
            }
            foreach (var checkoutRecord in checkoutRecords)
            {
                if (checkoutRecord.RecordName.Equals(
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return checkoutRecord;
                }
            }
            return null;
        }

        public void SaveCheckoutRecords()
        {
            try
            {
                string json = JsonSerializer.Serialize(
                    checkoutRecords,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText("checkout_records.json", json);

                Console.WriteLine("Checkout Records saved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving checkout records: {ex.Message}");
            }
        }

        public void LoadCheckoutRecords()
        {
            if (File.Exists("checkout_records.json"))
            {
                string json = File.ReadAllText("checkout_records.json");
                checkoutRecords = JsonSerializer.Deserialize<List<CheckoutRecord>>(json) ?? new List<CheckoutRecord>();
            }
        }
    }
}


    
