using System;

class Program
{
    static void Main()
    {
        double price, discount;
        int quantity;

        Console.Write("Enter Item Price: ");
        while (!double.TryParse(Console.ReadLine(), out price) || price < 0)
        {
            Console.Write("Invalid price! Enter again: ");
        }

        Console.Write("Enter Quantity: ");
        while (!int.TryParse(Console.ReadLine(), out quantity) || quantity < 0)
        {
            Console.Write("Invalid quantity! Enter again: ");
        }

        Console.Write("Enter Discount (%): ");
        while (!double.TryParse(Console.ReadLine(), out discount) || discount < 0 || discount > 100)
        {
            Console.Write("Invalid discount! Enter again: ");
        }

        double subtotal = price * quantity;
        double discountAmount = subtotal * discount / 100;
        double finalAmount = subtotal - discountAmount;

        Console.WriteLine("\n----- BILL -----");
        Console.WriteLine("Subtotal : " + Math.Round(subtotal, 2));
        Console.WriteLine("Discount : " + Math.Round(discountAmount, 2));
        Console.WriteLine("Payable  : " + Math.Round(finalAmount, 2));
    }
}

// BMI Calculator

class Program
{
    static void Main()
    {
        double weight, height;

        Console.Write("Enter Weight (kg): ");
        while (!double.TryParse(Console.ReadLine(), out weight) || weight <= 0)
        {
            Console.Write("Invalid weight! Enter again: ");
        }

        Console.Write("Enter Height (m): ");
        while (!double.TryParse(Console.ReadLine(), out height) || height <= 0)
        {
            Console.Write("Invalid height! Enter again: ");
        }

        double bmi = weight / (height * height);

        Console.WriteLine("\nBMI = " + Math.Round(bmi, 2));

        if (bmi < 18.5)
            Console.WriteLine("Category : Underweight");
        else if (bmi < 25)
            Console.WriteLine("Category : Normal");
        else if (bmi < 30)
            Console.WriteLine("Category : Overweight");
        else
            Console.WriteLine("Category : Obese");
    }
}

// Warehouse Volume Calculator
class Program
{
    static void Main()
    {
        double length, width, height;

        Console.Write("Enter Length: ");
        while (!double.TryParse(Console.ReadLine(), out length) || length <= 0)
        {
            Console.Write("Invalid length! Enter again: ");
        }

        Console.Write("Enter Width: ");
        while (!double.TryParse(Console.ReadLine(), out width) || width <= 0)
        {
            Console.Write("Invalid width! Enter again: ");
        }

        Console.Write("Enter Height: ");
        while (!double.TryParse(Console.ReadLine(), out height) || height <= 0)
        {
            Console.Write("Invalid height! Enter again: ");
        }

        double volume = length * width * height;

        Console.WriteLine("\nVolume = " + Math.Round(volume, 2));
    }
}

//Bank Balance Calculator

class Program
{
    static void Main()
    {
        double openingBalance, deposits, withdrawals;

        Console.Write("Opening Balance: ");
        while (!double.TryParse(Console.ReadLine(), out openingBalance) || openingBalance < 0)
        {
            Console.Write("Invalid balance! Enter again: ");
        }

        Console.Write("Deposits: ");
        while (!double.TryParse(Console.ReadLine(), out deposits) || deposits < 0)
        {
            Console.Write("Invalid deposit! Enter again: ");
        }

        Console.Write("Withdrawals: ");
        while (!double.TryParse(Console.ReadLine(), out withdrawals) || withdrawals < 0)
        {
            Console.Write("Invalid withdrawal! Enter again: ");
        }

        double availableBalance = openingBalance + deposits;

        if (withdrawals > availableBalance)
        {
            Console.WriteLine("Error: Insufficient funds.");
        }
        else
        {
            double finalBalance = availableBalance - withdrawals;
            Console.WriteLine("\nFinal Balance = " + Math.Round(finalBalance, 2));
        }
    }
}

//Student Marks Calculator

class Program
{
    static void Main()
    {
        double m1, m2, m3, m4, m5;

        m1 = ReadMark("Subject 1");
        m2 = ReadMark("Subject 2");
        m3 = ReadMark("Subject 3");
        m4 = ReadMark("Subject 4");
        m5 = ReadMark("Subject 5");

        double total = m1 + m2 + m3 + m4 + m5;
        double average = total / 5;
        double percentage = total / 5;

        Console.WriteLine("\n------ RESULT ------");
        Console.WriteLine("Total      : " + total);
        Console.WriteLine("Average    : " + Math.Round(average, 2));
        Console.WriteLine("Percentage : " + Math.Round(percentage, 2) + "%");
    }

    static double ReadMark(string subject)
    {
        double mark;

        Console.Write(subject + " Marks: ");

        while (!double.TryParse(Console.ReadLine(), out mark) || mark < 0 || mark > 100)
        {
            Console.Write("Invalid mark! Enter again: ");
        }

        return mark;
    }
}

//Electricity Billing System

using System;

interface IBillCalculator
{
    double CalculateBill(double units, double rate, double fixedCharges);
}

class ResidentialCustomer : IBillCalculator
{
    public double CalculateBill(double units, double rate, double fixedCharges)
    {
        return (units * rate) + fixedCharges;
    }
}

class CommercialCustomer : IBillCalculator
{
    public double CalculateBill(double units, double rate, double fixedCharges)
    {
        return (units * rate * 1.20) + fixedCharges; //20% extra
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Customer Type");
        Console.WriteLine("1. Residential");
        Console.WriteLine("2. Commercial");
        Console.Write("Enter Choice: ");

        int choice;
        while (!int.TryParse(Console.ReadLine(), out choice) || (choice != 1 && choice != 2))
        {
            Console.Write("Invalid Choice. Enter Again: ");
        }

        double units, rate, fixedCharges;

        Console.Write("Units Consumed: ");
        while (!double.TryParse(Console.ReadLine(), out units) || units < 0)
        {
            Console.Write("Invalid Units. Enter Again: ");
        }

        Console.Write("Rate Per Unit: ");
        while (!double.TryParse(Console.ReadLine(), out rate) || rate < 0)
        {
            Console.Write("Invalid Rate. Enter Again: ");
        }

        Console.Write("Fixed Charges: ");
        while (!double.TryParse(Console.ReadLine(), out fixedCharges) || fixedCharges < 0)
        {
            Console.Write("Invalid Fixed Charges. Enter Again: ");
        }

        IBillCalculator calculator;

        if (choice == 1)
            calculator = new ResidentialCustomer();
        else
            calculator = new CommercialCustomer();

        double bill = calculator.CalculateBill(units, rate, fixedCharges);

        Console.WriteLine("\n----- Electricity Bill -----");
        Console.WriteLine("Total Bill = " + Math.Round(bill, 2));
    }
}

// Payroll Calculator

class Employee
{
    public string Name { get; set; }
    public double HoursWorked { get; set; }
    public double HourlyRate { get; set; }

    public Employee(string name, double hoursWorked, double hourlyRate)
    {
        Name = name;
        HoursWorked = hoursWorked;
        HourlyRate = hourlyRate;
    }
}

class PayrollCalculator
{
    public double CalculateRegularPay(Employee emp)
    {
        if (emp.HoursWorked <= 40)
            return emp.HoursWorked * emp.HourlyRate;

        return 40 * emp.HourlyRate;
    }

    public double CalculateOvertimePay(Employee emp)
    {
        if (emp.HoursWorked > 40)
        {
            double overtimeHours = emp.HoursWorked - 40;
            return overtimeHours * emp.HourlyRate * 1.5;
        }

        return 0;
    }

    public double CalculateGrossSalary(Employee emp)
    {
        return CalculateRegularPay(emp) + CalculateOvertimePay(emp);
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Employee Name: ");
        string name = Console.ReadLine();

        double hours, rate;

        Console.Write("Hours Worked: ");
        while (!double.TryParse(Console.ReadLine(), out hours) || hours < 0 || hours > 300)
        {
            Console.Write("Invalid Hours. Enter Again: ");
        }

        Console.Write("Hourly Rate: ");
        while (!double.TryParse(Console.ReadLine(), out rate) || rate < 0)
        {
            Console.Write("Invalid Rate. Enter Again: ");
        }

        Employee emp = new Employee(name, hours, rate);
        PayrollCalculator payroll = new PayrollCalculator();

        double regularPay = payroll.CalculateRegularPay(emp);
        double overtimePay = payroll.CalculateOvertimePay(emp);
        double grossSalary = payroll.CalculateGrossSalary(emp);

        Console.WriteLine("\n----- Payroll Details -----");
        Console.WriteLine("Employee Name : " + emp.Name);
        Console.WriteLine("Regular Pay   : " + Math.Round(regularPay, 2));
        Console.WriteLine("Overtime Pay  : " + Math.Round(overtimePay, 2));
        Console.WriteLine("Gross Salary  : " + Math.Round(grossSalary, 2));
    }
}


// Shipping Cost Calculator


interface IShippingCost
{
    double CalculateCost(double weight, double distance);
}

class StandardPackage : IShippingCost
{
    public double CalculateCost(double weight, double distance)
    {
        return (weight * 5) + (distance * 2);
    }
}

class ExpressPackage : IShippingCost
{
    public double CalculateCost(double weight, double distance)
    {
        return (weight * 8) + (distance * 3);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Package Type");
        Console.WriteLine("1. Standard");
        Console.WriteLine("2. Express");

        int choice;
        Console.Write("Enter Choice: ");
        while (!int.TryParse(Console.ReadLine(), out choice) || (choice != 1 && choice != 2))
        {
            Console.Write("Invalid Choice. Enter Again: ");
        }

        double weight, distance;

        Console.Write("Enter Weight (kg): ");
        while (!double.TryParse(Console.ReadLine(), out weight) || weight <= 0)
        {
            Console.Write("Invalid Weight. Enter Again: ");
        }

        Console.Write("Enter Distance (km): ");
        while (!double.TryParse(Console.ReadLine(), out distance) || distance <= 0)
        {
            Console.Write("Invalid Distance. Enter Again: ");
        }

        IShippingCost shipping;

        if (choice == 1)
            shipping = new StandardPackage();
        else
            shipping = new ExpressPackage();

        double cost = shipping.CalculateCost(weight, distance);

        Console.WriteLine("\n------ Shipping Details ------");
        Console.WriteLine("Shipping Cost = " + Math.Round(cost, 2));
    }
}

// Hospital Registration System
using System;

class Patient
{
    public int Age { get; set; }
    public double Weight { get; set; }
    public double Height { get; set; }
    public double Temperature { get; set; }

    public double CalculateBMI()
    {
        return Weight / (Height * Height);
    }
}

class Validator
{
    public static int ReadAge()
    {
        int age;

        Console.Write("Enter Age: ");
        while (!int.TryParse(Console.ReadLine(), out age) || age <= 0)
        {
            Console.Write("Invalid Age. Enter Again: ");
        }

        return age;
    }

    public static double ReadWeight()
    {
        double weight;

        Console.Write("Enter Weight (kg): ");
        while (!double.TryParse(Console.ReadLine(), out weight) || weight <= 0)
        {
            Console.Write("Invalid Weight. Enter Again: ");
        }

        return weight;
    }

    public static double ReadHeight()
    {
        double height;

        Console.Write("Enter Height (m): ");
        while (!double.TryParse(Console.ReadLine(), out height) || height <= 0)
        {
            Console.Write("Invalid Height. Enter Again: ");
        }

        return height;
    }

    public static double ReadTemperature()
    {
        double temp;

        Console.Write("Enter Temperature (°C): ");
        while (!double.TryParse(Console.ReadLine(), out temp) || temp < 30 || temp > 45)
        {
            Console.Write("Invalid Temperature. Enter Again: ");
        }

        return temp;
    }
}

class Program
{
    static void Main()
    {
        Patient patient = new Patient();

        patient.Age = Validator.ReadAge();
        patient.Weight = Validator.ReadWeight();
        patient.Height = Validator.ReadHeight();
        patient.Temperature = Validator.ReadTemperature();

        Console.WriteLine("\n------ Patient Summary ------");
        Console.WriteLine("Age         : " + patient.Age);
        Console.WriteLine("Weight      : " + patient.Weight + " kg");
        Console.WriteLine("Height      : " + patient.Height + " m");
        Console.WriteLine("Temperature : " + patient.Temperature + " °C");
        Console.WriteLine("BMI         : " + Math.Round(patient.CalculateBMI(), 2));
    }
}


// Investment Calculator

using System;

interface IInvestmentCalculator
{
    double CalculateReturn(double principal, double rate, int years);
}

class SimpleInterest : IInvestmentCalculator
{
    public double CalculateReturn(double principal, double rate, int years)
    {
        return principal + (principal * rate * years) / 100;
    }
}

class CompoundInterest : IInvestmentCalculator
{
    public double CalculateReturn(double principal, double rate, int years)
    {
        return principal * Math.Pow((1 + rate / 100), years);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Investment Type");
        Console.WriteLine("1. Simple Interest");
        Console.WriteLine("2. Compound Interest");

        int choice;
        Console.Write("Enter Choice: ");
        while (!int.TryParse(Console.ReadLine(), out choice) || (choice != 1 && choice != 2))
        {
            Console.Write("Invalid Choice. Enter Again: ");
        }

        double principal, rate;
        int years;

        Console.Write("Enter Principal Amount: ");
        while (!double.TryParse(Console.ReadLine(), out principal) || principal <= 0)
        {
            Console.Write("Invalid Amount. Enter Again: ");
        }

        Console.Write("Enter Annual Interest Rate (%): ");
        while (!double.TryParse(Console.ReadLine(), out rate) || rate < 0 || rate > 100)
        {
            Console.Write("Invalid Rate. Enter Again: ");
        }

        Console.Write("Enter Duration (Years): ");
        while (!int.TryParse(Console.ReadLine(), out years) || years <= 0)
        {
            Console.Write("Invalid Duration. Enter Again: ");
        }

        IInvestmentCalculator calculator;

        if (choice == 1)
            calculator = new SimpleInterest();
        else
            calculator = new CompoundInterest();

        double maturityAmount = calculator.CalculateReturn(principal, rate, years);

        Console.WriteLine("\n------ Investment Summary ------");
        Console.WriteLine("Principal Amount : " + principal);
        Console.WriteLine("Interest Rate    : " + rate + "%");
        Console.WriteLine("Duration         : " + years + " Years");
        Console.WriteLine("Maturity Amount  : " + Math.Round(maturityAmount, 2));
    }
}