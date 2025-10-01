using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatriceAvance
{
    public class CalculAvancee
    {
        private IAuthentification auth;
        public  CalculAvancee(IAuthentification authentification)

        {
            auth = authentification;
            auth.Login();
        }

        public int f1(int x,int y) {
            ///having user authentificated
            if (auth.IsAuthentified())
            {
                return x + y;
            }
            else throw new UnauthorizedAccessException("refusing acces");            
            
        }
        
        ///having the  user not authentificated
        ///
    }
}
