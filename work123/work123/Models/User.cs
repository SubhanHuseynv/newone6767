using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace work123.Models
{
    internal class User:Human
    {
      
        private string _username;
        private string _password;
        private decimal _balance=0;
        Subscription[] _subscriptions=new Subscription[0];




        public string UserName
        {
            get
            {
                return _username;
            }
            set
            {
                _username = value;
            }
        }

        public string Password
        {
            get
            {
            
                
                
                StringBuilder sb=new StringBuilder();
                for (int i = 0; i < _password.Length; i++)
                {
                    sb.Append("*");
                }
                return sb.ToString();
            }
            set
            {
                if (value.Length > 6)
                {
                    _password = value;
                }

            }
        }
        public string FullName
        {
            get
            {
                return $"{Name}  {Surname}";
            }
        }
        public decimal Balance
        {
            get
            {
                return _balance;
            }
            set
            {
                _balance = value;
            }
        }

        public Subscription[] Subscriptions
        {
            get
            {
                return _subscriptions;
            }
            set
            {
                _subscriptions = value;
            }
        }


        public User(string username,string password= "1234567")
        {
            UserName=username;
            Password=password;
        }

        public void ResetPassword(string oldPassword,string newPassword)
        {
            if (oldPassword == _password)
            {
                

                if (newPassword.Length > 6)
                {
                    Password = newPassword;
                }
                else
                {
                    Console.WriteLine("sifre 6 reqemden cox olmalidi");
                }
            }
        }

        public bool Login(string username,string password)
        {
            if(username == UserName && password == _password)
            {
                return true;
            }
            return false;
        }


        public override string ToString()
        {
            return Name+UserName;
          
        }


        public override void PrintInfo()
        {
            Console.WriteLine($"{Name}  {Surname} {Age} {UserName}");
        }

        public void BuySubscription(Subscription subscription)
        {
            if (Balance >= subscription.Price)
            {
                Array.Resize(ref _subscriptions, Subscriptions.Length + 1);
                Subscriptions[Subscriptions.Length - 1] = subscription;
            }
            else
            {
                Console.WriteLine("balans kifayet qeder deyil");
            }
        }

        public void CancelSubscription(Subscription subscription)
        {
            int j=0;
            for(int i = 0; i < Subscriptions.Length; i++)
            {
                if (Subscriptions[i] == subscription)
                {
                    Subscriptions[j] = Subscriptions[i];
                    j++;
                }
            }
            Array.Resize(ref _subscriptions,Subscriptions.Length+1);

            Balance += subscription.Price/2;

           

        }
        public void PrintSubInfo()
        {
            
            for(int i = 0; i < Subscriptions.Length; i++)
            {
                Console.WriteLine(Subscriptions[i]);
            }
        }



        public decimal IncreaseBalance(decimal balance)
        {
            return Balance;
        }
        public decimal DecreaseBalance(decimal balance)
        { 
            return Balance;
        }





    }
}
