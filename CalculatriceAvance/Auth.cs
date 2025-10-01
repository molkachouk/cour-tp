using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatriceAvance
{
    public class Auth : IAuthentification
    {
        public User user ;
        public bool isOk = false;

        public Auth()
        {
        }

        public Auth(User user)
        {
            this.user = user;
        }

        public bool IsAuthentified()
        {
            throw new NotImplementedException();
            return isOk;
        }

        public bool Login()
        {
            throw new NotImplementedException();
            isOk = false;
        }
    }
}
