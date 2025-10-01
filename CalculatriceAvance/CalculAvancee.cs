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
        private IEmailManager emailManager;
        public  CalculAvancee(IAuthentification authentification)

        {
            auth = authentification;
            auth.Login();
        }

        public CalculAvancee(IAuthentification authentification,IEmailManager email)

        {
            auth = authentification;
            auth.Login();
            emailManager = email;

        }

        public int f1(int x,int y) {
            ///having user authentificated
            if (auth.IsAuthentified())
            {
                return x + y;
            }
            else throw new UnauthorizedAccessException("refusing acces");            
            
        }

        public void f2(int x) {
            if (!auth.IsAuthentified())
            {
                 x=x+1;
                emailManager.SensEmail("xalcul terminer", x);
            }
            else throw new Exception("Erreur");
        }
        
        ///having the  user not authentificated
        ///
    }
}
