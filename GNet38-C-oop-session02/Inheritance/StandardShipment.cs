using GNet38_C_oop_session02.struct1;
using System;
using System.Collections.Generic;
using System.Text;

namespace GNet38_C_oop_session02.Inheritance
{
    internal class StandardShipment: Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryfee, destination)
        {

        }
        public override string ToString()
        {
            return $"Tracking Code: {TtrackingCode}\n, Description: {Description}\n, Weight: {Weight} KG\n, Delivery Fee: {Deliveryfee} EGP\n, Estimated Cost: {EstimatedCost} EGP\n";
        }
    



    }
}
