using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Map
{
    internal class Adress
    {
        public string Country { get; set; } = "Germany";
        public string City { get; set; } = "Berlin";
        public string Street { get; set; }
        public string HouseNumber { get; set; }
        public string PostalCode { get; set; }

        public string GiveFullAdress ()
        {
            return $"{Street} {HouseNumber}, {PostalCode} {City}, {Country}";
        }

        //ChatGPT Prompt: wie lese ich Daten aus einer TextBox in C#
        public string CreateAdressFromTextBoxInput (TextBox street, TextBox houseNumber, TextBox postalCode)
        {
            string streetAsString = street.Text;
            string houseNumberAsString = houseNumber.Text;
            string postalCodeAsString = postalCode.Text;

            return $"{street.Text} {houseNumber.Text}, {postalCode.Text} {City}, {Country}";
        }
    }
}
