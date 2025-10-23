using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaStore
{
    class Customer
    {
        public static int CustomerID { get; private set; }
        public string Name { get; private set; }
        public string Email { get; set; }
        public string Tlf { get; set; }
        public List<Orders> AllCustomerOrders;

        public Customer(string name, string email, string tlf)
        {
            CustomerID++;
            Name = name;
            Email = email;
            Tlf = tlf;
            AllCustomerOrders = new List<Orders>();
        }

        public override string ToString()
        {
            return $"Customer ID: {CustomerID}\nName: {Name}\nEmail: {Email}\nTlf: {Tlf}";
        }

    }
}
