using System.Threading.Channels;

namespace TV
{
    public class TV
    {
        public string Brand { get; set; }
        public bool IsOn {  get; set; }
        public int TVChannel {  get;  set; }
        public int TVVolume {  get;  set; }

        public string PowerOn()
        {
            IsOn = true;
            Console.WriteLine(Brand + "TV is ON");
            return Brand;
        }
        public string PowerOff()
        { 
            IsOn = false;
            Console.WriteLine(Brand + "TV is OFF");
            return Brand;
        }

        public void ChangeChannel(int channel)
        {
            TVChannel = channel;
            Console.WriteLine(Brand + "TV Channel Change to" + channel);
        }

        public int VolumeUp()
        {
            TVVolume++;
            Console.WriteLine("TV Volume:" + TVVolume);
            return TVVolume;
        }
        public int VolumeDown()
        {
            TVVolume--;
            Console.WriteLine("TV Volume:" + TVVolume);
            return TVVolume;
        }








    }
}
