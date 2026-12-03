using System;
using System.Collections.Generic;
using System.Text;

namespace GNet38_C_oop_session02.struct1
{
    internal struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;
     public   DeliveryAddress(string City, string Street, int BuildingNumber)
        {
           this.City = City;
              this.Street = Street;
        this.BuildingNumber = BuildingNumber;
      }
        //void GetFullAddress()
        //{
        //    Console.WriteLine($"City: {City}, Street: {Street}, Building Number: {BuildingNumber}");
        //}
     override   public string ToString()
        {
            return $"City: {City}, Street: {Street}, Building Number: {BuildingNumber}";
        }

    }
}
