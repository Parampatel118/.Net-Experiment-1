# 🎓 Student Admission Management System

[![.NET Version](https://img.shields.io/badge/.NET-Framework%20%2F%20Core-blue.svg?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![Language](https://img.shields.io/badge/Language-C%23-green.svg?style=for-the-badge&logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Platform](https://img.shields.io/badge/Platform-Cross--Platform-lightgrey.svg?style=for-the-badge)](https://dotnet.microsoft.com/)

An interactive, console-based application designed to manage student admission registration details and calculate fee structure adjustments including scholarship discounts. Built using **C#** and **.NET**, this project serves as a practical demonstration of fundamental Object-Oriented Programming (OOP) concepts such as encapsulation, constructors, and business logic methods.

---

## ✨ Features

*   **📝 Student Registration Form**: Prompts for essential student details:
    *   GR Number
    *   Full Name
    *   Academic Department
    *   Current Semester
    *   Total Fees (Rs.)
*   **💸 Dynamic Scholarship Calculator**: Automatically applies a **10% scholarship discount** if the total fee exceeds **Rs. 50,000**.
*   **📊 Structured Output Display**: Outputs a clean, tabular console dashboard detailing:
    *   Student registration credentials
    *   Scholarship status (Approved/Not Applicable)
    *   Applied discount amount
    *   Final payable fees
*   **🛠️ Robust OOP Architecture**: Leverages class encapsulation with private backing fields, public constructors, and self-contained methods.

---

## 🛠️ Technology Stack & Requirements

*   **Language**: C# (.NET Framework / .NET Core / .NET 6+)
*   **IDE/Editor**: Visual Studio Code, Visual Studio 2022, or Rider
*   **Command Line Tool**: `.NET CLI`

---

## 📁 Directory Structure

```
Experiment1/
│
├── Program.cs             # Core application entry point and Student class definition
├── Experiment-1.csproj    # MSBuild project configuration file
├── Experiment-1.sln       # Visual Studio Solution wrapper
├── App.config             # Application configuration file
└── README.md              # Project documentation
```

---

## 🚀 How to Run Locally

### 1. Clone the Repository
```bash
git clone https://github.com/mitulaghara/Experiment1.git
cd Experiment1
```

### 2. Build the Application
Ensure you have the .NET SDK installed, then run:
```bash
dotnet build
```

### 3. Run the Program
Execute the console app using:
```bash
dotnet run
```

---

## 💻 Sample Console Output

```text
=============================================
      STUDENT ADMISSION REGISTRATION         
=============================================
Enter Student GR No    : 10105
Enter Student Name     : Mitul Aghara
Enter Department       : Computer Engineering
Enter Semester         : 5
Enter Total Fees (Rs.) : 65000

=============================================
        STUDENT ADMISSION DETAILS            
=============================================
GR No              : 10105
Name               : Mitul Aghara
Department         : Computer Engineering
Semester           : 5
Original Fees      : Rs. 65000.00
---------------------------------------------
Scholarship Status : APPROVED (10% Discount applied)
Discount Amount    : Rs. 6500.00
Final Payable Fees : Rs. 58500.00
=============================================
```

---

## 🧩 Core Code Concepts

The application encapsulates student state and exposes behaviour through public methods:

### Encapsulation & Construction
```csharp
public class Student
{
    private int grNo;
    private string name;
    private string department;
    private int semester;
    private double fees;

    // Parameterized Constructor
    public Student(int grNo, string name, string department, int semester, double fees)
    {
        this.grNo = grNo;
        this.name = name;
        this.department = department;
        this.semester = semester;
        this.fees = fees;
    }

    // Default Constructor
    public Student()
    {
        grNo = 0;
        name = string.Empty;
        department = string.Empty;
        semester = 0;
        fees = 0.0;
    }
}
```

### Business Logic (Scholarship & Fee Calculations)
```csharp
// 10% discount if fees > Rs. 50,000
public double CalculateScholarship()
{
    if (fees > 50000)
    {
        return fees * 0.10;
    }
    return 0.0;
}

// Calculate final payable fees
public double CalculateFinalFees()
{
    double discount = CalculateScholarship();
    return fees - discount;
}
```

---

## 👤 Author
*   **Mitul Aghara** - [GitHub Profile](https://github.com/mitulaghara)
