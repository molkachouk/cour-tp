using Protocole;

namespace TestProtocole
{
    public class ProtocolTest
    {
        public ProtocoleX protocole = new ProtocoleX();

        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void CalculXor_ShouldReturnCorrectValue()
        {
            byte result = protocole.CalculXor(0x04, 0x01);
            Assert.AreEqual(0xDB, result); 
        }

        [Test]
        public void CalculerSum_ShouldReturnCorrectValue()
        {
            byte xor = protocole.CalculXor(0x12, 0x34);
            byte result = protocole.CalculerSum(0x12, 0x34, xor);
            Assert.Equals(0x0F, result);
        }

        [Test]

        public void ConstruireTrame_WithNoData_ShouldUseDefault()
        {
            byte[] expected = { 0xFF, 0x07, 0x34, 0x12, 0x00, 0xC9, 0x0F };
            byte[] result = protocole.ConstruireTrame(0x7E,0x12, 0x34, new byte[] { });

            Assert.Equals(expected, result);
        }

        [Test]

        public void ConstruireTrame_WithData_ShouldReturnCorrectFrame()
        {
            byte[] data = { 0x05, 0x06, 0x07 };
            byte[] expected = { 0xFF, 0x09, 0xB2, 0xFA, 0x05, 0x06, 0x07, 0x09, 0xB5 };
            byte[] result = protocole.ConstruireTrame(0x7E,0xFA, 0xB2, data);

            Assert.Equals(expected, result);
        }

    }
}