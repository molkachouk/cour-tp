using CalculatriceAvance;
using NSubstitute;

namespace TestCalculAvancee
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            var auth = new FakeAuth();
            var calc = new CalculAvancee(auth);
            ///////////////
            var result = calc.f1(5,2);
            Assert.AreEqual(7, result);


        }

        [Test]
        public void TestavecMock()
        {
            var auth = Substitute.For<IAuthentification>();
            auth.IsAuthentified().Returns(true);
            var calc = new CalculAvancee(auth);
            ///////////////
            var result = calc.f1(5, 2);
            Assert.AreEqual(7, result);


        }
        [Test]
        public void TestavecMock2()
        {
            var auth = Substitute.For<IAuthentification>();
            auth.IsAuthentified().Returns(false);
            var calc = new CalculAvancee(auth);
            ///////////////
            var result = calc.f1(5, 2);
            Assert.AreEqual(7, result);
            

        }

        [Test]
        public void TestavecMockf2_AuthOKAndegal_return2()
        {
            int resultat = 0;


            var auth = Substitute.For<IAuthentification>();
            auth.IsAuthentified().Returns(false);
            var email = Substitude.For<IEmailManger>();
            email.SendEmail(Arg.Any<string>(),Arg.Do<int>(x=>resultat=x));

            var calc = new CalculAvancee(auth,email);
            ///////////////
            //var result = calc.f1(5, 2);
            calc.f2(1);
            //Assert.AreEqual(7, result);
            Assert.That(resultat, Is.EqualTo(2));


        }
    }
}