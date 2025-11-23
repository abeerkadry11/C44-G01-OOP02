using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Encapsulation
{
    internal struct Employee
    {
        #region Attrubutes Without Encapsulation
        //public int Id;
        //public string? Name;
        //public decimal Salary;
        #endregion

        // Encapsulation 
        // Separate Data Definition [Attributes] From Its Use [Getter Setter , Properties]
        // 1. Attributes Private
        // 2. Apply Encapsulation [Getter/Setter Approach , Property Approach]


        #region 01 Applying Encapsulation Using Old Approach [Getter / Setter]

        #region Attrubutes With Encapsulation
        //private int Id;
        //private string? Name;
        //public decimal Salary;
        #endregion

        // Getter

        public string? GetName()
        {
            return this.Name;
        }
        // Setter

        public void SetName(string? name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Name cannot be null or empty");
            }
            this.Name = name.Length > 10 ? name.Substring(0, 10) : name;
        }




        #endregion


        // As Long As You In Struct Or Class Use Attributes
        // Use Properties If You Want To Out The Class
        // Or If You Want To Validate The Input 
        #region 02 Applying Encapsulation Using new Approach Property

        // Using Properties Is More Recommended and More Readable and More Maintainable
        // and Common

        #region Attrubutes With Encapsulation
        public int Id;
        private string? Name;
        private decimal empSalary;
        private decimal deduction; // Not used [ Derived Attribute ]
        // We Could Get It By Using Another Attrubute  [ Salary * 0.1m ]
        #endregion

        // Property Takes No Parameters
        // Property for Salary

        // 1.1 Full Property
        public decimal Salary
        {
            get { return empSalary; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Salary cannot be negative");
                }
                empSalary = empSalary < 1000 ? 1000 : value; // Set Minimum Salary to 1000
            }
        }

        // 1.2 Automatic Property
        public int Age { get; set; } // Auto-implemented property for Age

        // Compiler Generate Backing Field For You "Private Hiidden Attribute"
        // In Compilation Time 

        // Read Only Property
        public decimal Deduction
        {
            get { return Salary * 0.1m; } // 10% Deduction from Salary
        }

        //// Code Snipped Property

        //// Prop => Auto
        //public int MyProperty { get; set; }

        //// PropFull
        //private int myVar;

        //public int Hambozo
        //{
        //    get { return myVar; }
        //    set { myVar = value; }
        //}

        //ctor => Constructor
        // alt + shift + Up\down arrow => Edit In Multiple Rows
        // alt + Up\down arrow => Move The Row Up Or Down




        #endregion


        #region Construcotrs
        public Employee(int id , string? name , decimal salary, int age )
        {
            Id = id;
            Name = name;
            Salary = salary;
            Age = age;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"Id = {Id}\nName = {Name}\nSalary = {Salary:c}\nAge = {Age}";
        } 
        #endregion

    }
}
