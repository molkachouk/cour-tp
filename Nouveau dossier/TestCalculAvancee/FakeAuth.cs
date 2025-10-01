using CalculatriceAvance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestCalculAvancee
{
    public class FakeAuth : IAuthentification
    {
        public User user => throw new NotImplementedException();
        public bool IsAuthentified()
        {
            return true;
        }
        public bool Login() {  return true; }
    }
}
