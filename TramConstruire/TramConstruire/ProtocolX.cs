using System.Data;

namespace TramConstruire
{
    public class ProtocolX
    {
        byte Command = 0x18;
        public byte[] ConstruireTrame(byte head ,byte Destination)
        {
            byte XOR = (byte) (0xFF ^ Destination ^ Command) ;
            byte SUM = (byte)(Destination + Command + XOR);
            byte[] trame = new byte[5];
            trame[0] = head;
            trame[1] = Destination;
            trame[2] = Command;
            trame[3] = XOR;
            trame[4] = SUM;
            return trame;   
        }

    }
}
