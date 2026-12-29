using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rubejka_proga
{
    internal class Train
    {
        public int TrainNumber { get; set; }
        public string Name { get; set; }
        public List<Carriage> Carriages { get; set; } = new List<Carriage>();
        public Train() { }

        public Train(int trainNumber, string name = "")
        {
            TrainNumber = trainNumber;
            Name = name;
        }
        public void AddCarriage(Carriage carriage)
        {
            if (carriage != null)
                Carriages.Add(carriage);
        }
        public int TotalSeats => Carriages.Sum(c => c.SeatCount);
        public override string ToString()
        {
            return $"Поезд №{TrainNumber} \"{Name}\" (вагонов: {Carriages.Count}, мест: {TotalSeats})";
        }
    }
}
