using GNet38_C_oop_session02.struct1;
using System;
using System.Collections.Generic;
using System.Text;

namespace GNet38_C_oop_session02.Inheritance
{
    internal class InternationalShipment: Shipment
    {
        private string destinationCountry;

        public string DestinationCountry
        {
            get { return destinationCountry; }

            set
            {
              if(value ==null || value.Trim() == "")
                {   
                    throw new Exception("Destination country must be Valid.");
                }
                else
                {
                    destinationCountry = value;

                }
            }
        }
        private  decimal customsFee;

        public  decimal CustomsFee 
        {
            get { return customsFee; }

            set {
                if(value < 0)
                {
                    throw new Exception("Customs fee must be Valid.");
                }
                else
                {
                    customsFee = value;
                }
            }
                
                 
        }
        private decimal esaatimatedCost;
        public decimal EsaatimatedCost
        {
            get
            {


                return Deliveryfee + (Weight * 5) + customsFee;

            }

            set { esaatimatedCost = value; }
        }




        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination,string destinationCountry, decimal customsFee, decimal estimatedCost)
            : base(trackingCode, description, weight, deliveryfee, destination)
        {
            this.destinationCountry = destinationCountry;
            this.customsFee = customsFee;
            esaatimatedCost = estimatedCost;
        }

    public override string ToString()
        {
            return $"Tracking Code: {TtrackingCode}\n, Description: {Description}\n, Weight: {Weight} KG\n, Delivery Fee: {Deliveryfee} EGP\n,Destination Country: {DestinationCountry}\n, Customs Fee: {CustomsFee} EGP\n,Estimated Cost: {EsaatimatedCost} EGP\n";
        }

    }
}
