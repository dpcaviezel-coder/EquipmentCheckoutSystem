namespace EquipmentCheckoutSystem
{
    public class CheckoutRecord
    {
        public int RecordID { get; set; }
        public string RecordName { get; set; }
        public Employee Employee { get; set; }

        public Equipment Equipment { get; set; }

        public DateTime DateCheckedOut { get; set; }
        public DateTime DateReturned {  get; set; }
        public bool IsReturned { get; set; }


        public CheckoutRecord(int recordId, string recordName, Employee employee, Equipment equipment, DateTime dateCheckedOut, DateTime dateReturned, bool isReturned)
        {
            RecordID = recordId;
            RecordName = recordName;
            Employee = employee;
            Equipment = equipment;
            DateCheckedOut = dateCheckedOut;
            DateReturned = dateReturned;
            IsReturned = isReturned;
        }
    }
}