using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatriceAvance
{
    public class Email : IEmailManager
    {
        public string email;
        public int res;

        public Email() { }

        public Email(string email, int res)
        {
            this.email = email;
            this.res = res;
        }


        public void SensEmail(string email, int res)
        {
            throw new NotImplementedException();
            
        }

    }
}
