using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TV
{
    public class User
    {
        public readonly ITVControl _tVControl;
        public User(ITVControl tVControl)
        {
            _tVControl = tVControl;
        }
        public void WatchTV()
        {
            _tVControl.PowerOn();
            _tVControl.ChangeChannel(5);
            _tVControl.VolumeUp();
        }
        public void StopWatching()
        {
            _tVControl.PowerOff();
        }

    }
}
