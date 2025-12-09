using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Araba araba = new Araba();
           ElektirikliAraba elektirikliAraba = new ElektirikliAraba ();
            Motorsıklet motorsıklet = new Motorsıklet ();
        }

    }
    public interface IElektrikliArac
    {
        double BataryaKapasıtesı { get; set; }
        double IElektrikliArac { get; set; }
        int BataryaDurumunugoster();
        double ŞarjSuresıHesapla();
    }
    public abstract class Arac
    {
        string Model { get; set; }
        string Marka { get; set; }
        int Yil { get; set; }
        string Plaka { get; set; }
        double GünlükKıraBedeli { get; set; }



        // Abstract Metodlar
        public abstract double KiraUcretiHesapla(int gun);
        public abstract void AracBilgileriniGoster();
        public abstract string AracTipiGetir();



    }

   public class Araba : Arac
    {

        string Model { get; set; }
        string Marka { get; set; }
        int Yil { get; set; }
        string Plaka { get; set; }
        double GünlükKıraBedeli { get; set; }
        int kapisayisi { get; set; }
        string vitestipi { get; set; }

        public override void AracBilgileriniGoster()
        {
            throw new NotImplementedException();
        }

        public override string AracTipiGetir()
        {
            throw new NotImplementedException();
        }

        public override double KiraUcretiHesapla(int gun)
        {
            return GünlükKıraBedeli * gun * 0.95;
        }
    }
    public class ElektirikliAraba : Araba, IElektrikliArac
    {
        public double BataryaKapasıtesı { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public double IElektrikliArac { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public int BataryaDurumunugoster()
        {
            throw new NotImplementedException();
        }

        public double ŞarjSuresıHesapla()
        {
            return BataryaKapasıtesı / 100;
        }
    }
    class Motorsıklet : Arac
    {
        public string Marka { get; set; }
        public string Model { get; set; }
        public int Yil { get; set; }
        public string Plaka { get; set; }
        public double GünlükKiraBedeli { get; set; }
        public string VitesTipi { get; set; }
        public int MotorHacmi { get; set; }
        public bool YanCantaVarmı { get; set; }
        public int GünlükKıraBedeli { get; private set; }

        public override double KiraUcretiHesapla(int gun)
        {
            return GünlükKıraBedeli * gun * 0.95;
        }


        public override void AracBilgileriniGoster()
        {
            throw new NotImplementedException();
        }

        public override string AracTipiGetir()
        {
            throw new NotImplementedException();
        }
        // yan canta gelicek



    }
}

