using System;
using System.ComponentModel.Design;
using System.Diagnostics.Metrics;

namespace ConsoleApp69
{
    public struct DeliveryAddress
    {
        public string city;
        public string street;
        public int BulidingNumber;
        public DeliveryAddress(string city, string street, int BulidingNumber)
        {
            this.city = city;
            this.street = street;
            this.BulidingNumber = BulidingNumber;
        }
        public string GetFullAddress()
        {
            string address = $"city= {city}  street= {street}  BulidingNumber= {BulidingNumber}";
            return address;
        }
    }
    public class Shipment
    {
        private string trackcode;
        private string description;
        private double weight;
        private decimal deliveryfee;
        public Shipment(string trackcode)
        {
            description = "Unknown";
            weight = 1;
            deliveryfee = 50;
            this.trackcode = trackcode;
            DeliveryAddress deliveryaddress = new DeliveryAddress("cairo", "salah fadl", 600);

        }
        public Shipment(string trackcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress)
        {
            this.trackcode = trackcode;
            this.description = description;
            this.weight = weight;
            this.deliveryfee = deliveryfee;
            this.Desttination = deliveryaddress;
        }
        public DeliveryAddress Desttination
        {
            get; set;
        }
        public string TrackCode
        {
            get
            {
                if (trackcode != null)
                {
                    return trackcode;
                }

                else
                    Console.WriteLine("invalid value!!");
                return "";
            }
        }
        public string Description
        {
            get
            {
                return description;

            }
            set
            {
                if (!(string.IsNullOrWhiteSpace(description)))
                {
                    description = value;
                }
                else
                    Console.WriteLine("invalid description");
            }
        }
        public double Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                    weight = value;
                else
                    Console.WriteLine("invalid value");
            }
        }
        public decimal Deliveryfee
        {
            get
            {
                return deliveryfee;
            }
            private set
            {
                if (value > 0) deliveryfee = value;
                else
                    Console.WriteLine("invalid value");
            }


        }
        public virtual decimal Estimatedcost
        {
            get
            {
                return Deliveryfee + ((decimal)weight * 5);
            }
        }
        public void updateDeliveryfee(decimal newfee)
        {
            if (newfee > 0)
            {
                deliveryfee = newfee;
            }

        }
        public void PrintShipment()
        {
            Console.WriteLine($"tracking code :{trackcode}");
            Console.WriteLine($"Description   :{description}");
            Console.WriteLine($"weight        :{weight}");
            Console.WriteLine($"deliveryfee   :{deliveryfee}");
            Console.WriteLine($"Estimatedcost :{Estimatedcost}");
            Console.WriteLine($"Desttination  :{Desttination.GetFullAddress()}");
        }

    }
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress) : base(trackcode, description, weight, deliveryfee, deliveryaddress)
        {


        }
    }
    public class ExpressShipment : Shipment
    {
        private decimal Extrafee;
        public decimal extrafee
        {
            get
            {
                return Extrafee;
            }
            set
            {
                if (Extrafee >= 0)
                {
                    Extrafee = value;
                }
            }
        }
        public ExpressShipment(string trackcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress, decimal Extrafee) : base(trackcode, description, weight, deliveryfee, deliveryaddress)
        {

        }
        public override decimal Estimatedcost
        {
            get
            {
                return Deliveryfee + Extrafee + ((decimal)Weight * 5);
            }
        }
    }
    public class InternationalShipments : Shipment
    {
        private string DestinationCountry;
        private decimal Customsfee;
        public string destinationCountry
        {
            get
            {
                return DestinationCountry;
            }
            set
            {
                if (!(string.IsNullOrWhiteSpace(value)))
                {
                    DestinationCountry = value;
                }
                else
                    Console.WriteLine("invalid value !!!!!!!");
            }
        }
        public decimal customfee
        {
            get
            {
                return Customsfee;
            }
            set
            {
                if (value >= 0)
                {
                    Customsfee = value;
                }
                else
                    Console.WriteLine("value must be larger or equal 0");
            }
        }
        public override decimal Estimatedcost
        {
            get
            {
                return (Deliveryfee + (((decimal)Weight * 5)) + customfee);
            }
        }
        public InternationalShipments(string destinationCountry, decimal customsfee, string trackcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress) : base(trackcode, description, weight, deliveryfee, deliveryaddress)
        {

        }

    }

    public class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;
        private string centername;
        public int Count
        {
            get
            {
                return count;
            }
        }

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
            count = 0;
            centername = "Unknown";
        }
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                {
                    return shipments[index];
                }
                else
                    return default;
            }
            set
            {
                if (index >= 0 && index < count)
                {
                    shipments[index] = value;
                }
            }
        }
        public Shipment this[string trackingcode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackCode == trackingcode)
                    {
                        return shipments[i];
                    }
                }
                return default;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            if (count < shipments.Length)
            {
                shipments[count] = shipment;
                count++;
                Console.WriteLine("shipment added successfully for ->" + shipment);
                return true;
            }
            Console.WriteLine("not added shipments successfully");
            return false;
        }
        public bool RemoveShipment(string trackingcode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i] != null && shipments[i].TrackCode == trackingcode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];//right to left 
                    }
                    shipments[count - 1] = null;
                    count--;

                    return true;
                }
            }
            return false;

        }
        public void PrintAllShipments_store()
        {
            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
            }
        }
    }





    internal class Program
    {
        #region 1
        //question1:
        // (a):
        // { class }                                           { struct }
        // is a value datatype                               is a Reference datatype
        // support inheritance                               don,t support inheritance
        // in assignment copy reference                      in assignment copy value

        // (b):
        // because class support inheritance,encapasulation and Polymorphism
        // and can divide app into related calss 

        //question3:
        // (a): parent class is Shipment
        // (b): child class is ExpressShipment
        // (c): Tracking code
        // (d): dubllicating code due to complex program  
        #endregion
        static void Main()
        {

            DeliveryCenter Dc1 = new DeliveryCenter();
            Console.WriteLine("Enter Delivercenter Name:");
            string centerName = Console.ReadLine();
            Console.WriteLine($"Deliver center:{centerName} ");

            StandardShipment SS1 = new StandardShipment("kh09", "eat", 33.5, 22, new DeliveryAddress("cairo", "salah fadl", 8));
            ExpressShipment ES1 = new ExpressShipment("kh08", "eat", 5.4, 2, new DeliveryAddress("nasr", "kk", 90), 6.90m);
            InternationalShipments IS1 = new InternationalShipments("masr", 55.9m, "kh98", "kkk", 77, 6.9m, new DeliveryAddress("dimatte", "salah ", 90));
            // int count = Dc1.Count;
            string typeOfShipments;
            string trackingcode;
            string description;
            double weight;
            double deliveryfee;
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Enter type of Shipment");
                typeOfShipments = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Tracking Code : ");
                trackingcode = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Description : ");
                description = Console.ReadLine();
                Console.WriteLine();
                Console.Write("weight : ");
                weight = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine($"{weight} Kg");
                Console.Write("deliveryfee : ");
                deliveryfee = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine();
                if (typeOfShipments == "standard")
                {
                    Console.Write("estimated cost : " + SS1.Estimatedcost);
                    Console.WriteLine("--------------------------------------------------------------------------------------");
                }
                else if (typeOfShipments == "international")
                {
                    Console.WriteLine("estimated cost : " + IS1.Estimatedcost);
                    Console.WriteLine("----------------------------------------------------------------------------------------");

                }
                else
                {
                    Console.WriteLine("Estimated cost : " + ES1.Estimatedcost);
                    Console.WriteLine("----------------------------------------------------------------------------------------");
                }
                if (typeOfShipments == "standard")
                {

                    Dc1.AddShipment(IS1);
                }
                else if (typeOfShipments == "international")
                {


                    Dc1.AddShipment(IS1);
                }
                else
                {


                    Dc1.AddShipment(ES1);
                }
            }
            // }
            // console.writeline("enter tracking code to remove:");
            //string trackcode = console.readline();
            // if (dc1.removeshipment(trackcode))
            // {
            //     console.writeline("delete success");
            // }
            // else
            // {
            //     console.writeline("delete not successed");
            // }
            Dc1.PrintAllShipments_store();




        }
    }
}
