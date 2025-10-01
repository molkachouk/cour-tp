





using CalculatriceAvance;
using System.Xml.Linq;

var calculatrice = new CalculAvancee(new Auth(
new User { 
         Id = 1,
         Name = "John",
         Password = "1234",
         Email = "john@gmailcom"
            
        }
    ));
var result = calculatrice.f1(5, 2);

