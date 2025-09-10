using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TV
{
    public interface ITVControl
    {
        void PowerOn();
        void PowerOff();
        void ChangeChannel(int channel);
        void VolumeUp();
        void VolumeDown();
    }
}
