namespace Protocole
{
    public class ProtocoleX
    {
       
        byte value = 0xFF;

        public byte CalculXor(byte Command, byte Destination)
        {
            byte Xor = (byte)(value ^ Destination ^ Command);
            return Xor;

        }


        public byte  CalculerSum(byte Command, byte Destination,byte Xor)
        {
            byte sum=(byte)(Command+Destination+ Xor);
            
        return sum;
        }

        public byte CalculLenght( byte []data)
        {
            int length=data.Length+4;
            return (byte)length;
        }

       
        public byte[] ConstruireTrame(byte Head,byte Command, byte Destination,byte [] data)
        {
            if (data==null || data.Length==0 )
            {
                data = new byte[] { 0x00 };

            }

            byte Xor = CalculXor(Command, Destination); 
            byte sum = CalculerSum(Command, Destination, Xor);
            byte lenght = CalculLenght(data);

            
           


            byte[] trame = new byte[4+ data.Length + 2];
            
            trame[0] = Head;
            trame[1] = lenght;
            trame[2] = Destination;
            trame[3] = Command;

            Array.Copy(data, 0, trame, 4, data.Length);


            trame[4+data.Length] = Xor;
            trame[5+data.Length] = sum;

            foreach (byte item in trame)
            {
                Console.Write("0x{0:X2}", item);
            }
            Console.WriteLine();

            return trame;


        }

    }
}