using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TV
{
    public class DigitalTV:TV
    {
        public DigitalTV(string brand)
        { 
        Brand = brand;
        }
        public void DigitalChangeChannel(int channel)
        {
            TVChannel=channel;
            Console.WriteLine("Digital TV Supports");
        }




    }
}
