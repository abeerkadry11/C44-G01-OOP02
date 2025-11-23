using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Encapsulation
{
    internal struct PhoneNoteBook
    {
        #region Attributes

        private string[]? names;
        private int[]? numbers;
        private int size;

        #endregion

        #region Constructors
        public PhoneNoteBook(int noteSize )
        {
            size = noteSize;
            names = new string[size];
            numbers = new int[size];

        }
        #endregion

        #region Getter Setter

        // To get The number
        // You Need To Get The Index Of The Name 
        // After That You Can Get The Number By The Index
        public int GetNumber(string name)
        {
            if (names is not null && numbers is not null) // IF parameterless Ctor Used
            {
                for (int i = 0; i < names.Length; i++)
                {
                    if (names[i] == name)
                    {
                        return numbers[i];
                    }
                }
            }
            return -1; // Not Found
        }


        public void SetNumber(string name , int number)
        {
            if(names is not null && numbers is not null)
            {
                for(int i = 0; i < names.Length;i++)
                {
                    if (names[i] == name)
                    {
                        numbers[i] = number;
                        //break; // Exit Loop After Found
                        return;
                    }
                    
                }
            }
        }
        #endregion

        #region Indexer
        // IS A Special Property [named With this Keyword]
        // Can Take Parameters

        // notebook["Ali"] = 123456789; // Set

        public int this[string name]
        {
            get
            {
                if (names is not null && numbers is not null) // IF parameterless Ctor Used
                {
                    for (int i = 0; i < names.Length; i++)
                    {
                        if (names[i] == name)
                        {
                            return numbers[i];
                        }
                    }
                }
                return -1; // Not Found
            }
            set
            {
                if (names is not null && numbers is not null) // IF parameterless Ctor Used
                {
                    for (int i = 0; i < names.Length; i++)
                    {
                        if (names[i] == name)
                        {
                            numbers[i] = value; // value is the new number
                            return;
                        }
                    }
                }
            }
        }


        public string this[int index ]
        {
            get
            {
                if(names is not null && numbers is not null && index >= 0 && index < names.Length)
                {
                    return $" Page {index + 1} :: Name = {names[index]}:: Number = {numbers[index]}";
                }
                return "Invalid Index";
            }
        }

        #endregion

        #region Properties
        public int Size // Read Only Property
        {
            get { return size; }
        }

        #endregion

        #region Methods

        public void AddNewPerson(int position , string name, int number)
        {
            //// Not Protected
            //names[position] = name;
            //numbers[position] = number;

            if(names is not null && numbers is not null ) // IF parameterless Ctor Used
            {
                if(position < size && position >= 0)
                {
                    names[position] = name;
                    numbers[position] = number;
                }
                else
                {
                    throw new IndexOutOfRangeException("Position is out of range.");
                }
            }

        }

        #endregion
    }
}
