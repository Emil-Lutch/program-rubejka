using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rubejka_proga
{
    internal class Carriage
    {
        public CarriageType Type { get; set; }
        public int SeatCount { get; set; }
        public int CarriageNumber { get; set; }
        public ServiceClass Class { get; set; }

        public Carriage() { }

        public Carriage(CarriageType type, int seatCount, int carriageNumber, ServiceClass serviceClass)
        {
            Type = type;
            SeatCount = seatCount;
            CarriageNumber = carriageNumber;
            Class = serviceClass;
        }
        public void Upgrade()
        {
            CarriageNumber += 1;

            switch (Class)
            {
                case ServiceClass.Platzkarte:
                    Class = ServiceClass.Coupe;
                    break;
                case ServiceClass.Coupe:
                    Class = ServiceClass.SV;
                    break;
                case ServiceClass.SV:
                    Class = ServiceClass.Luxury;
                    break;
            }
        }
        public override string ToString()
        {
            return $"Тип: {Type}, Мест: {SeatCount}, Номер: {CarriageNumber}, Класс: {Class}";
        }
    }
}
