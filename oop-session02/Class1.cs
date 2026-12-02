using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{
        // ---------- Struct ----------
        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return $"{BuildingNumber} {Street}, {City}";
            }
        }

        // ---------- Base Shipment ----------
        public class Shipment
        {
            private string _trackingCode;
            private string _description = "Unknown";
            private decimal _weight = 1;
            private decimal _deliveryFee = 50;

            public Shipment(string trackingCode)
                : this(trackingCode, "Unknown", 1, 50,
                       new DeliveryAddress("Unknown", "Unknown", 0))
            {
            }

            public Shipment(string trackingCode, string description, decimal weight,
                            decimal deliveryFee, DeliveryAddress destination)
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    throw new ArgumentException("Tracking code cannot be empty.");

                _trackingCode = trackingCode;
                Destination = destination;

                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
            }

            public string TrackingCode => _trackingCode;

            public string Description
            {
                get => _description;
                set { if (!string.IsNullOrWhiteSpace(value)) _description = value; }
            }

            public decimal Weight
            {
                get => _weight;
                set { if (value > 0) _weight = value; }
            }

            public decimal DeliveryFee
            {
                get => _deliveryFee;
                private set { if (value > 0) _deliveryFee = value; }
            }

            public DeliveryAddress Destination { get; set; }

            public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0) DeliveryFee = newFee;
            }

            public void PrintShipment()
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight} KG");
                Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
                Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }
        }

        // ---------- Derived Shipments ----------
        public class StandardShipment : Shipment
        {
            public StandardShipment(string trackingCode, string description, decimal weight,
                                    decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }
        }

        public class ExpressShipment : Shipment
        {
            private decimal _extraFee;

            public ExpressShipment(string trackingCode, string description, decimal weight,
                                   decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            public decimal ExtraFee
            {
                get => _extraFee;
                set { if (value >= 0) _extraFee = value; }
            }

            public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;
        }

        public class InternationalShipment : Shipment
        {
            private string _destinationCountry = "Unknown";
            private decimal _customsFee;

            public InternationalShipment(string trackingCode, string description, decimal weight,
                                         decimal deliveryFee, DeliveryAddress destination,
                                         string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

            public string DestinationCountry
            {
                get => _destinationCountry;
                set { if (!string.IsNullOrWhiteSpace(value)) _destinationCountry = value; }
            }

            public decimal CustomsFee
            {
                get => _customsFee;
                set { if (value >= 0) _customsFee = value; }
            }

            public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;
        }

        // ---------- DeliveryCenter ----------
        public class DeliveryCenter
        {
            private const int Capacity = 20;
            private readonly Shipment[] _shipments = new Shipment[Capacity];

            public string CenterName { get; set; }

            public Shipment this[int index]
            {
                get
                {
                    if (index < 0 || index >= Capacity) return null;
                    return _shipments[index];
                }
                set
                {
                    if (index < 0 || index >= Capacity) return;
                    _shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    if (string.IsNullOrWhiteSpace(trackingCode)) return null;

                    for (int i = 0; i < Capacity; i++)
                    {
                        if (_shipments[i] != null &&
                            _shipments[i].TrackingCode == trackingCode)
                            return _shipments[i];
                    }
                    return null;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (shipment == null) return false;

                for (int i = 0; i < Capacity; i++)
                {
                    if (_shipments[i] == null)
                    {
                        _shipments[i] = shipment;
                        return true;
                    }
                }
                return false;
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < Capacity; i++)
                {
                    if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                    {
                        _shipments[i] = null;
                        return true;
                    }
                }
                return false;
            }

            public void PrintAllShipments()
            {
                for (int i = 0; i < Capacity; i++)
                {
                    if (_shipments[i] != null)
                    {
                        _shipments[i].PrintShipment();
                        Console.WriteLine();
                    }
                }
            }
        }
    }
