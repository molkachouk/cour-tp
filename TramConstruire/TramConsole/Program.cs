
using TramConstruire;
ProtocolX protocol = new ProtocolX();
byte[] trame = protocol.ConstruireTrame(0x7E, 0x01);  

Console.WriteLine("Trame générée : " + BitConverter.ToString(trame)); 