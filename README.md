Equipment Checkout System
A C# console application designed to manage employees, company equipment, and checkout records. 
The application allows users to assign equipment to employees, track returned items, search records, and persist data using JSON files.

Features:

Employee Management:
- Add Employees
- Remove Employees
- Edit Employees
- Search Employees by ID
- Search Employees by Name
- View All Employees
- Delete All Employees
- Save Employees to JSON
- Load Employees from JSON
  
Equipment Management:

- Add Equipment
- Remove Equipment
- Edit Equipment
- Search Equipment by ID
- Search Equipment by Name
- View All Equipment
- Delete All Equipment
- Save Equipment to JSON
- Load Equipment from JSON
  
Checkout Records:

- Create Checkout Records
- Remove Checkout Records
- Edit Checkout Records
- Search Records by ID
- Search Records by Name
- Track Checkout Dates
- Track Return Dates
- Check Out Equipment
- Return Equipment
- View All Checkout Records
- Save Records to JSON
- Load Records from JSON
  
Technologies Used:

1. C#
2. .NET
3. JSON Serialization
4. JSON Deserialization
5. LINQ
6. Object-Oriented Programming
   
Concepts Practiced:

1. OOP
2. Classes
3. Constructors
4. Properties
5. Enums
6. Encapsulation
7. Composition
   
Application Design:

1. Menu-Driven Navigation
2. Multiple Manager Classes
3. Separation of Responsibilities
4. Data Validation
5. Application Flow

Data Management:

1. CRUD Operations
2. Searching
3. Editing
4. File Persistence
5. Collection Management
   
Class Structure:

1. Employee:

- Id
- Name
- Department
  
2. Equipment:
   
- AssetId
- AssetName
- Category
- Condition
  
3. CheckoutRecord:
   
- RecordId
- RecordName
- Employee
- Equipment
- DateCheckedOut
- DateReturned
- IsReturned
  
4. Managers:
   
- EmployeeManager
- EquipmentManager
- CheckoutManager

Enums:
   
1. Department:
   
- HumanResources
- InformationTechnology
- Finance
- Accounting
- Marketing
- Sales
- CustomerService
- Operations
- Administration
- Engineering
- ResearchDevelopment
- Production
- Logistics
- Security
- Legal
- Executive
  
2. Equipment Categories:

- Laptop
- Desktop
- Monitor
- Tablet
- Smartphone
- Printer
- Scanner
- Projector
- Webcam
- Headset
- Keyboard
- Mouse
- DockingStation
- NetworkEquipment
- StorageDevice
- Other
  
3. Equipment Condition:
   
- New
- Excellent
- Good
- Fair
- Poor
- Damaged
- NeedsRepair
- Broken
  
Skills Developed:

This project focuses on:

- Managing multiple data collections
- Designing larger menu-driven applications
- Building relationships between objects
- Implementing CRUD functionality
- Working with JSON persistence
- Validating user input
- Tracking business processes through application logic

Purpose:

This project was created as part of my C# learning journey to practice object-oriented programming, 
application design, business logic, data persistence, and managing relationships between multiple entities in a larger console application.
