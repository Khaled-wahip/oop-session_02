using GNet38_C_oop_session02.struct1;
using System;
using System.Collections.Generic;
using System.Text;

namespace GNet38_C_oop_session02
{
	internal class Shipment
	{
		private string TrackingCode;

		public string TtrackingCode
		{
			get { return TrackingCode; }

			set {
				if (value.Length == null || value.Length == 0)
				{
					throw new Exception("Tracking code must be Valid.");
				}
				else
				{

					TrackingCode = value;
				}
			}
		}
		private string description;
		public string Description
		{
			get { return description; }

			set
			{
				if (value.Length == null || value.Length == 0)
				{
					throw new Exception("Description must be Valid.");
				}
				else
				{
					description = value;
				}


			}
		}
		private decimal weight;

		public decimal Weight
        {
			get { return weight; }

			set {
				if(value <= 0)
				{
					throw new Exception("Weight must be Valid.");
				}
				else
				{
					weight = value;
				}
				 }
		}
		private decimal deliveryfee;

		public decimal Deliveryfee
        {
			 get { return deliveryfee; }

			private set {
				if(value <= 0)
				{
					throw new Exception("Delivery fee must be Valid.");
				}
				else
				{
					deliveryfee = value;
				}
				 }
		}
		private decimal estimatedCost;

		public decimal EstimatedCost
        {
			get { 
				
			
				return estimatedCost= deliveryfee+(weight*5);
			
			}

			set { estimatedCost = value; }
		}
		public DeliveryAddress Destination { get; set; }

		public Shipment(string trackingCode)
		{
			TrackingCode = trackingCode;
			description = "Unknown";
			weight = 10;
			deliveryfee = 50;
		   Destination = new DeliveryAddress("khaled", "Main Street", 123);
			

		}
		public Shipment(string trackingCode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
		{
			TrackingCode = trackingCode;
			Description = description;
			Weight = weight;
			Deliveryfee = deliveryfee;
			Destination = destination;
		}
	

 


	}
}
