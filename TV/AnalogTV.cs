using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TV
{
    public class AnalogTV:TV
    {
        public AnalogTV(string brand) 
        {
            Brand = brand;
        }
        public  void AnalogChangeChannel(int channel)
        {
            TVChannel = channel;
            Console.WriteLine("Analog TV Supports");
        }
    }
}
