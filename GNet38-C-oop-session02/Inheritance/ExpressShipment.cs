using GNet38_C_oop_session02.struct1;
using System;
using System.Collections.Generic;
using System.Text;

namespace GNet38_C_oop_session02.Inheritance
{
    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }

            set {
                if(value <= 0)
                {
                    throw new Exception("Extra fee must be Valid.");
                }
                else
                {
                    extraFee = value;
                }
                 }
        }
        private decimal esattimatedCost;
        public decimal EsattimatedCost
        {
            get
            {


                return  Deliveryfee + (Weight * 5) + extraFee;

            }

            set { esattimatedCost = value; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination,decimal extraFee ,decimal estimatedCost )
            : base(trackingCode, description, weight, deliveryfee, destination)
        {
            this.extraFee = extraFee;
            this.esattimatedCost = estimatedCost;
        }
        public override string ToString()
        {
            return $"Tracking Code: {TtrackingCode}\n, Description: {Description}\n, Weight: {Weight} KG\n, Delivery Fee: {Deliveryfee} EGP\n,extra Fee :{ExtraFee} EGP\n,Estimated Cost: {EsattimatedCost}\n";
        }
    }
}
