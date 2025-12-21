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
        public string Street { get; set; } = "";
        public string HouseNumber { get; set; } = "";
        public string PostalCode { get; set; } = "";

        public string GiveFullAdress ()
        {
            return $"{Street} {HouseNumber}, {PostalCode} {City}, {Country}";
        }

        //ChatGPT Prompt: wie lese ich Daten aus einer TextBox in C# , string als angabe
        public string CreateAdressFromTextBoxInput (string street, string houseNumber, string postalCode)
        {
            string streetAsString = street;
            string houseNumberAsString = houseNumber;
            string postalCodeAsString = postalCode;

            return $"{street} {houseNumber}, {postalCode} {City}, {Country}";
        }

        public string CreateAdressFromTextBoxInputTest(string streetAndHouseNumber, string postalCode)
        {
            string streetAsString = streetAndHouseNumber;
            string postalCodeAsString = postalCode;

            return $"{streetAndHouseNumber}, {postalCode} {City}, {Country}";
        }
    }
}
