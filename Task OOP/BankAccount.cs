using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace task1.Task_OOP
{
    internal class BankAccount
    {

        const string BankCode = "BNK001";
        readonly DateTime createdDate;
        private int _accountNumber;
        public BankAccount(DateTime CreatedDate)
        {
            createdDate = CreatedDate;
        }

        public int account_num {
            get;
            set;
        }


        string _fullName;
        string _nationalID;
        string _phoneNumber;
        string _address;
        decimal _balance;

        //properties
        public string full_name
        {
            get
            {
                return _fullName;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("full_name cannot be empty");
                }
                else
                {
                    _fullName = value;
                }
            }
        }

        public string National_id
        {
            get
            {
                return _nationalID;
            }
            set
            {
                if (value.Length != 14)
                {
                    throw new ArgumentException("natinal_id must be 14 digit");

                }
                else
                {
                    _nationalID = value;
                }


            }
        }
        public string phone_num {
            get {
                return _phoneNumber;
            }
            set {
                if (value[0] == '0' && value[1] == '1')
                {
                    if (value.Length == 11)
                    {
                        _phoneNumber = value;
                    }
                }
                else
                {
                    throw new Exception("phone_num must start with 01 and be 11 digits");
                }
            }

        }

        public decimal balance {

            get { return _balance; }

            set {
                if(value < 0)
                {
                    throw new ArgumentException("ERROR");
                }

                else
                {
                    _balance= value;
                }
            }
        }

        public string addresse { get; set; }

        //constructors
        //default
        public BankAccount()
        {
            _fullName = "un known";
            _nationalID = "00000000000000";
            _phoneNumber = "00000000000";
            _address = "not provided";
            balance=0;
        }
        //parametrized
        public BankAccount(string Full_name ,string national_id ,string phone_number ,string address ,decimal balance, int accountt_num)
        {
            _fullName= Full_name;
            _nationalID= national_id;
            _phoneNumber= phone_number;
            _address = address;
            _balance= balance;
            account_num = accountt_num;
        }

        //overloaded
        public BankAccount(string Full_name, string national_id, string phone_number, string address, int accountt_num)
        {
            _fullName = Full_name;
            _nationalID = national_id;
            _phoneNumber = phone_number;
            addresse = address;
            _balance = 0;
            account_num = accountt_num;
        }

        //methods
        public void ShowAccountDetails()
        {
            Console.WriteLine(full_name);
            Console.WriteLine(National_id);
            Console.WriteLine(phone_num);
            Console.WriteLine(addresse);
            Console.WriteLine(balance);
            Console.WriteLine(account_num);
        }
       public bool IsValidNationalID()
        {
            if (_nationalID.Length == 14) return true;
            else return false;

        }

        public bool IsValidPhoneNumber()
        {
            if (_phoneNumber[0] == '0' && _phoneNumber[1] == '1')
            {
                if (_phoneNumber.Length == 11)
                {
                    return true;
                }
                else
                {
                    {
                        return false;
                    }
                }
            }
            else return false;
        }

       







    }
   

    
}
