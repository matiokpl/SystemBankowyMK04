using System;
using System.Collections.Generic;

class HistoriaOperacji
{
    private List<string> wpisy = new List<string>();

    public void Dodaj(string opis)
    {
        wpisy.Add(opis);
    }

    public void Pokaz()
    {
        if (wpisy.Count == 0)
        {
            Console.WriteLine("  Brak operacji.");
        }
        foreach (string wpis in wpisy)
        {
            Console.WriteLine("  " + wpis);
        }
    }
}

class KontoBankowe
{
    private string numerKonta;
    protected string wlasciciel;
    protected decimal saldo;
    protected HistoriaOperacji historia;

    public KontoBankowe(string numer, string wlasciciel, decimal saldoPoczatkowe)
    {
        this.numerKonta = numer;
        this.wlasciciel = wlasciciel;
        if (saldoPoczatkowe < 0)
        {
            saldoPoczatkowe = 0;
        }
        this.saldo = saldoPoczatkowe;
        this.historia = new HistoriaOperacji();
    }

    public string PobierzNumerKonta()
    {
        return numerKonta;
    }

    public decimal PobierzSaldo()
    {
        return saldo;
    }

    public virtual string PokazTyp()
    {
        return "Konto zwykle";
    }

    public virtual void PokazDane()
    {
        Console.WriteLine("Typ: " + PokazTyp());
        Console.WriteLine("Numer konta: " + numerKonta);
        Console.WriteLine("Wlasciciel: " + wlasciciel);
        Console.WriteLine("Saldo: " + saldo + " zl");
    }

    public void Wplata(decimal kwota)
    {
        if (kwota <= 0)
        {
            Console.WriteLine("Blad: kwota musi byc wieksza od 0.");
            return;
        }
        saldo = saldo + kwota;
        historia.Dodaj("Wplata: +" + kwota + " zl, saldo: " + saldo + " zl");
    }

    public void Wyplata(decimal kwota)
    {
        if (kwota <= 0)
        {
            Console.WriteLine("Blad: kwota musi byc wieksza od 0.");
            return;
        }
        if (kwota > saldo)
        {
            Console.WriteLine("Blad: za malo srodkow na koncie.");
            return;
        }
        saldo = saldo - kwota;
        historia.Dodaj("Wyplata: -" + kwota + " zl, saldo: " + saldo + " zl");
    }

    public void Przelew(KontoBankowe odbiorca, decimal kwota)
    {
        if (odbiorca == this)
        {
            Console.WriteLine("Blad: nie mozna zrobic przelewu na wlasne konto.");
            return;
        }
        if (kwota <= 0)
        {
            Console.WriteLine("Blad: kwota musi byc wieksza od 0.");
            return;
        }
        if (kwota > saldo)
        {
            Console.WriteLine("Blad: za malo srodkow na przelew.");
            return;
        }

        saldo = saldo - kwota;
        odbiorca.saldo = odbiorca.saldo + kwota;

        historia.Dodaj("Przelew wychodzacy: -" + kwota + " zl do konta " + odbiorca.numerKonta);
        odbiorca.historia.Dodaj("Przelew przychodzacy: +" + kwota + " zl z konta " + this.numerKonta);
    }

    public void PokazHistorie()
    {
        Console.WriteLine("Historia konta " + numerKonta + " (" + wlasciciel + "):");
        historia.Pokaz();
    }
}

class KontoOszczednosciowe : KontoBankowe
{
    private decimal oprocentowanie;

    public KontoOszczednosciowe(string numer, string wlasciciel, decimal saldoPoczatkowe, decimal oprocentowanie)
        : base(numer, wlasciciel, saldoPoczatkowe)
    {
        UstawOprocentowanie(oprocentowanie);
    }

    public void UstawOprocentowanie(decimal nowe)
    {
        if (nowe < 0)
        {
            Console.WriteLine("Blad: oprocentowanie nie moze byc ujemne.");
            return;
        }
        oprocentowanie = nowe;
    }

    public void NaliczOdsetki()
    {
        decimal odsetki = saldo * oprocentowanie / 100;
        saldo = saldo + odsetki;
        historia.Dodaj("Odsetki: +" + odsetki + " zl, saldo: " + saldo + " zl");
    }

    public override string PokazTyp()
    {
        return "Konto oszczednosciowe";
    }

    public override void PokazDane()
    {
        base.PokazDane();
        Console.WriteLine("Oprocentowanie: " + oprocentowanie + "%");
    }
}

class KontoFirmowe : KontoBankowe
{
    private string nazwaFirmy;
    private string nip;

    public KontoFirmowe(string numer, string wlasciciel, decimal saldoPoczatkowe, string nazwaFirmy, string nip)
        : base(numer, wlasciciel, saldoPoczatkowe)
    {
        this.nazwaFirmy = nazwaFirmy;
        this.nip = nip;
    }

    public void PokazDaneFirmy()
    {
        Console.WriteLine("Firma: " + nazwaFirmy + ", NIP: " + nip);
    }

    public void PobierzOplate(decimal kwota)
    {
        if (kwota <= 0)
        {
            Console.WriteLine("Blad: oplata musi byc wieksza od 0.");
            return;
        }
        if (kwota > saldo)
        {
            Console.WriteLine("Blad: za malo srodkow na oplate.");
            return;
        }
        saldo = saldo - kwota;
        historia.Dodaj("Oplata: -" + kwota + " zl, saldo: " + saldo + " zl");
    }

    public override string PokazTyp()
    {
        return "Konto firmowe";
    }

    public override void PokazDane()
    {
        base.PokazDane();
        PokazDaneFirmy();
    }
}

class Bank
{
    private List<KontoBankowe> konta = new List<KontoBankowe>();

    public void DodajKonto(KontoBankowe konto)
    {
        konta.Add(konto);
    }

    public KontoBankowe ZnajdzKonto(string numer)
    {
        foreach (KontoBankowe k in konta)
        {
            if (k.PobierzNumerKonta() == numer)
            {
                return k;
            }
        }
        return null;
    }

    public decimal SumaSrodkow()
    {
        decimal suma = 0;
        foreach (KontoBankowe k in konta)
        {
            suma = suma + k.PobierzSaldo();
        }
        return suma;
    }

    public KontoBankowe KontoZNajwyzszymSaldem()
    {
        KontoBankowe najlepsze = null;
        foreach (KontoBankowe k in konta)
        {
            if (najlepsze == null || k.PobierzSaldo() > najlepsze.PobierzSaldo())
            {
                najlepsze = k;
            }
        }
        return najlepsze;
    }

    public void PokazWszystkieKonta()
    {
        foreach (KontoBankowe k in konta)
        {
            k.PokazDane();
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main()
    {
        KontoBankowe[] konta = new KontoBankowe[5];
        konta[0] = new KontoBankowe("PL001", "Jan Kowalski", 1000);
        konta[1] = new KontoOszczednosciowe("PL002", "Anna Nowak", 5000, 3);
        konta[2] = new KontoFirmowe("PL003", "Piotr Wisniewski", 12000, "Wisniewski Sp. z o.o.", "1234567890");
        konta[3] = new KontoOszczednosciowe("PL004", "Ewa Zielinska", 2500, 2);
        konta[4] = new KontoFirmowe("PL005", "Marek Lis", 800, "Lis Uslugi", "9876543210");

        Console.WriteLine("===== DANE KONT =====");
        foreach (KontoBankowe konto in konta)
        {
            konto.PokazDane();
            Console.WriteLine();
        }

        Console.WriteLine("===== OPERACJE =====");
        konta[0].Wplata(500);
        konta[1].Wplata(1000);
        konta[2].Wplata(2500);

        konta[0].Wyplata(200);
        konta[3].Wyplata(300);

        konta[0].Przelew(konta[1], 300);
        konta[2].Przelew(konta[4], 1500);

        KontoOszczednosciowe oszczednosciowe = (KontoOszczednosciowe)konta[1];
        oszczednosciowe.NaliczOdsetki();

        KontoFirmowe firmowe = (KontoFirmowe)konta[2];
        firmowe.PobierzOplate(100);

        Console.WriteLine("--- Proby blednych operacji ---");
        konta[0].Wyplata(999999);
        konta[0].Przelew(konta[0], 50);
        konta[1].Wplata(-10);
        oszczednosciowe.UstawOprocentowanie(-5);
        Console.WriteLine("-------------------------------");

        Console.WriteLine();
        konta[0].PokazHistorie();
        Console.WriteLine();
        konta[1].PokazHistorie();
        Console.WriteLine();

        Bank bank = new Bank();
        foreach (KontoBankowe k in konta)
        {
            bank.DodajKonto(k);
        }
        Menu(bank);

        Console.WriteLine("Nacisnij dowolny klawisz, aby zamknac...");
        Console.ReadKey();
    }

    static void Menu(Bank bank)
    {
        bool dziala = true;

        while (dziala)
        {
            Console.WriteLine();
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1 - Pokaz wszystkie konta");
            Console.WriteLine("2 - Znajdz konto po numerze");
            Console.WriteLine("3 - Wplata");
            Console.WriteLine("4 - Wyplata");
            Console.WriteLine("5 - Przelew");
            Console.WriteLine("6 - Nalicz odsetki");
            Console.WriteLine("7 - Pobierz oplate (konto firmowe)");
            Console.WriteLine("8 - Historia konta");
            Console.WriteLine("9 - Suma srodkow w banku");
            Console.WriteLine("10 - Konto z najwyzszym saldem");
            Console.WriteLine("0 - Koniec");
            Console.Write("Wybierz: ");
            string wybor = Console.ReadLine();

            if (wybor == "1")
            {
                bank.PokazWszystkieKonta();
            }
            else if (wybor == "2")
            {
                KontoBankowe k = PytajOKonto(bank, "Numer konta: ");
                if (k != null)
                {
                    k.PokazDane();
                }
            }
            else if (wybor == "3")
            {
                KontoBankowe k = PytajOKonto(bank, "Numer konta: ");
                if (k != null)
                {
                    k.Wplata(PytajOKwote("Kwota: "));
                }
            }
            else if (wybor == "4")
            {
                KontoBankowe k = PytajOKonto(bank, "Numer konta: ");
                if (k != null)
                {
                    k.Wyplata(PytajOKwote("Kwota: "));
                }
            }
            else if (wybor == "5")
            {
                KontoBankowe nadawca = PytajOKonto(bank, "Numer konta nadawcy: ");
                if (nadawca != null)
                {
                    KontoBankowe odbiorca = PytajOKonto(bank, "Numer konta odbiorcy: ");
                    if (odbiorca != null)
                    {
                        nadawca.Przelew(odbiorca, PytajOKwote("Kwota: "));
                    }
                }
            }
            else if (wybor == "6")
            {
                KontoBankowe k = PytajOKonto(bank, "Numer konta: ");
                KontoOszczednosciowe o = k as KontoOszczednosciowe;
                if (o != null)
                {
                    o.NaliczOdsetki();
                    Console.WriteLine("Odsetki naliczone.");
                }
                else if (k != null)
                {
                    Console.WriteLine("To nie jest konto oszczednosciowe.");
                }
            }
            else if (wybor == "7")
            {
                KontoBankowe k = PytajOKonto(bank, "Numer konta: ");
                KontoFirmowe f = k as KontoFirmowe;
                if (f != null)
                {
                    f.PobierzOplate(PytajOKwote("Kwota oplaty: "));
                }
                else if (k != null)
                {
                    Console.WriteLine("To nie jest konto firmowe.");
                }
            }
            else if (wybor == "8")
            {
                KontoBankowe k = PytajOKonto(bank, "Numer konta: ");
                if (k != null)
                {
                    k.PokazHistorie();
                }
            }
            else if (wybor == "9")
            {
                Console.WriteLine("Suma srodkow w banku: " + bank.SumaSrodkow() + " zl");
            }
            else if (wybor == "10")
            {
                KontoBankowe najlepsze = bank.KontoZNajwyzszymSaldem();
                Console.WriteLine("Konto z najwyzszym saldem:");
                najlepsze.PokazDane();
            }
            else if (wybor == "0")
            {
                dziala = false;
                Console.WriteLine("Koniec programu.");
            }
            else
            {
                Console.WriteLine("Nie ma takiej opcji.");
            }
        }
    }

    static KontoBankowe PytajOKonto(Bank bank, string tekst)
    {
        Console.Write(tekst);
        string numer = Console.ReadLine();
        KontoBankowe konto = bank.ZnajdzKonto(numer);
        if (konto == null)
        {
            Console.WriteLine("Nie ma takiego konta.");
        }
        return konto;
    }

    static decimal PytajOKwote(string tekst)
    {
        Console.Write(tekst);
        decimal kwota;
        if (decimal.TryParse(Console.ReadLine(), out kwota))
        {
            return kwota;
        }
        Console.WriteLine("To nie jest liczba.");
        return 0;
    }
}

