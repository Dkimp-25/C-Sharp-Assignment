namespace Day_12;

class Patient
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }

    public Patient(string name, int age)
    {
        Name = name;
        Age = age;
        Gender = "Not Specified";
    }
    public Patient(string name, int age, string gender)
    {
        Name = name;
        Age = age;
        Gender = gender;
    }
}

class Doctor
{
    public string Name { get; set; }
    public string Specialty { get; set; }
    public Doctor(string name)
    {
        Name = name;
        Specialty = "Not Specified";
    }
    public Doctor(string name, string specialty)
    {
        Name = name;
        Specialty = specialty;
    }
}

abstract class Visit
{
    public Patient Patient { get; }
    public Doctor Doctor { get; }
    protected double Amount { get; }

    protected Visit(Patient patient, Doctor doctor, double amount)
    {
        Patient = patient;
        Doctor = doctor;
        Amount = amount;
    }

    public abstract double CalculateBill();


    public double CalculateBill(double discountPercent)
    {
        double baseBill = CalculateBill();
        return baseBill - (baseBill * (discountPercent / 100.0));
    }

    public static Visit CreateVisit(string type, Patient patient, Doctor doctor, double amount)
    {
        string normalizedType = type.ToLower();

        if (normalizedType == "general")
        {
            return GeneralVisit.Create(patient, doctor, amount);
        }
        else if (normalizedType == "emergency")
        {
            return EmergencyVisit.Create(patient, doctor, amount);
        }
        else if (normalizedType == "premium")
        {
            return PremiumVisit.Create(patient, doctor, amount);
        }
        else
        {
            throw new ArgumentException("Invalid visit type");
        }
    }
    public static void billSummary(Visit visit)
    {
        Console.WriteLine($"Patient: {visit.Patient.Name}, Doctor: {visit.Doctor.Name}, Bill: {visit.CalculateBill()}");
    }
}

class GeneralVisit : Visit
{
    private GeneralVisit(Patient patient, Doctor doctor, double amount)
        : base(patient, doctor, amount) { }

    public static GeneralVisit Create(Patient patient, Doctor doctor, double amount)
        => new GeneralVisit(patient, doctor, amount);

    public override double CalculateBill() => Amount * 1.1; // 10% tax
}

class EmergencyVisit : Visit
{
    private EmergencyVisit(Patient patient, Doctor doctor, double amount)
        : base(patient, doctor, amount) { }

    public static EmergencyVisit Create(Patient patient, Doctor doctor, double amount)
        => new EmergencyVisit(patient, doctor, amount);

    public override double CalculateBill() => Amount * 1.2; // 20% tax
}

class PremiumVisit : Visit
{
    private PremiumVisit(Patient patient, Doctor doctor, double amount)
        : base(patient, doctor, amount) { }

    public static PremiumVisit Create(Patient patient, Doctor doctor, double amount)
        => new PremiumVisit(patient, doctor, amount);

    public override double CalculateBill() => Amount * 1.3; // 30% tax
}

interface IPayment
{
    double pay(Visit visit);
    void processPayment(Visit visit)
    {
        double amount = pay(visit);
        Console.WriteLine($"Payment of {amount} processed successfully.");
    }
}

class CashPayment : IPayment
{
    public double pay(Visit visit)
    {
        return visit.CalculateBill();
    }
}
class CardPayment : IPayment
{
    public double pay(Visit visit)
    {
        return visit.CalculateBill();
    }
}

class UPIpayment : IPayment
{
    public double pay(Visit visit)
    {
        return visit.CalculateBill();
    }
}

class Program
{
    static Patient patient = new Patient("Aarav", 32, "Male");
    static Doctor doctor = new Doctor("Dr. Meera", "General Medicine");

    static Visit generalVisit = Visit.CreateVisit("general", patient, doctor, 100);
    static Visit emergencyVisit = Visit.CreateVisit("emergency", patient, doctor, 200);
    static Visit premiumVisit = Visit.CreateVisit("premium", patient, doctor, 300);
    static void task2()
    {
        Console.WriteLine($"General Bill (10% discount): {generalVisit.CalculateBill(10)}");
        Console.WriteLine($"Emergency Bill (15% discount): {emergencyVisit.CalculateBill(15)}");
        Console.WriteLine($"Premium Bill (20% discount): {premiumVisit.CalculateBill(20)}");
    }
    static void task1()
    {
        Console.WriteLine($"{generalVisit.Patient.Name} with {generalVisit.Doctor.Name} -> General Bill: {generalVisit.CalculateBill()}");
        Console.WriteLine($"Emergency Bill: {emergencyVisit.CalculateBill()}");
        Console.WriteLine($"Premium Bill: {premiumVisit.CalculateBill()}");
    }

    // task-3
    // this keyword is used to refer to the current instance of a class. 
    // It is commonly used in constructors, methods, and property setters to distinguish between class fields and parameters with the same name. 
    // For example, in a constructor, you might use this.fieldName = fieldName; to assign a parameter value to a class field.
    //base keyword is used to refer to the base class of the current instance.
    // It is often used to call base class constructors, methods, or access base class members
    //For example, in a derived class constructor, you might use base(parameter) to call the base class constructor with specific parameters.

    //Instance constructors are used to initialize instance members of a class when an object is created.
    //Each object gets its own instance constructor execution,called for every instance of the class.
    //Object-level scope, called explicitly when creating an object.
    //A static constructor executes automatically only once per type, before the type is first used in a way that requires static initialization.
    //Called Automatically, have class-level scope.
    static void task4()
    {
        IPayment cashPayment = new CashPayment();
        cashPayment.processPayment(generalVisit);

        IPayment cardPayment = new CardPayment();
        cardPayment.processPayment(emergencyVisit);

        IPayment upiPayment = new UPIpayment();
        upiPayment.processPayment(premiumVisit);
    }
    static void task5()
    {
        Visit[] visits =
        {
            generalVisit,
            emergencyVisit,
            premiumVisit
        };

        foreach (Visit visit in visits)
        {
            Visit.billSummary(visit);
        }
        // Inheritance is wrongly used when there is no genuine IS-A relationship between two classes. 
        // For example, making Doctor inherit from Patient is incorrect because a doctor is not a patient. 
        // Instead, separate classes and composition should be used to represent their relationship. 
        // This avoids unnecessary coupling and improves maintainability.
    }

    static void Main(string[] args)
    {
        task1();
        task2();
        task4();
        task5();
    }
}