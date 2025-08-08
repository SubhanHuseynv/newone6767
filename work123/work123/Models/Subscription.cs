using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace work123.Models
{
    internal class Subscription
    {
        private string _name;
        private string _description;
        private decimal _price=0;


        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public decimal Price
        {
            get { return _price; }
            set
            {
                _price = value;
            }
        }


        public override string ToString()
        {
            return Name.ToUpper();
        }
    }
}
