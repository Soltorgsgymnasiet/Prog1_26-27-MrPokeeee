using System.ComponentModel.Design;
using System.Runtime.InteropServices;

/// <summary>
/// Returns a string with a single character replaced at the given position.
/// <param name="text">String to be modified.</param>
/// <param name="position">The index where the character will be replaced.</param>
/// <param name="letter">The replacement character.</param>
/// <returns>A string with the given character replaced at the given index.</returns>
/// </summary>
Console.Title = "Hänga gubbe";
static string ReplaceCharInString(string text, int position, char letter)
{
    text = text.Remove(position, 1);
    text = text.Insert(position, letter.ToString());

    return text;
}
// Sätter bass adressen
HttpClient sharedClient = new()

{

    BaseAddress = new Uri("https://random-word-api.herokuapp.com/word"),

};



bool gissarrätt = false;
string gissning = "";
int liv = 0;
string spelläge = "";
string färdigt = "";
string word = "";
string fellgissatbokstäver = "";
string gammalfellgissatbosktäver = "";
string köra = "";

while (true)
{
    Console.Clear();
    Console.Write($"Vill du sätta igång spelet?  [J/N] ");
    köra = Console.ReadLine().ToLower();

    if (köra == "j")
    {
        Console.Clear();
        //Console.WriteLine(Hejsan)
        Console.WriteLine("Vilkent gamemode vill du ha? \n\n Ett slumpmessigt ord: 1 \n\n Ditt egna ord: 2 \n");
        spelläge = Console.ReadLine();

        if ("1" == spelläge)
        {
            Console.Clear();
            //Tar ett ord och trimar den så det blir bara ordet 
            färdigt = await sharedClient.GetStringAsync("");
            färdigt = färdigt.Trim('[', ']', '"');

            //Liv segmenetet
            liv = svårhetsgrad();

            // Gör det finnare, samt fixar så man faktiskt kan börja gissa till ordet
            Console.Clear();
            färdigt.ToLower();
            word = färdigt;
            //Gör om ordet till massor av "_" som är lika med antalet bokstäver i ordet sig själv
            word = new('_', färdigt.Length);
            Console.WriteLine(word);

            //Går in till gissnings segmentet
            GissningssDel(ref gissarrätt, ref köra, ref gammalfellgissatbosktäver, ref gissning, ref liv, färdigt, ref word, ref fellgissatbokstäver);
            Console.WriteLine(word);
        }
        else if ("2" == spelläge)
        {
            Console.Write($"Hejsan spelare 1: Välj ett ord för att börja spela: ");
            färdigt = Console.ReadLine();
            Console.Clear();
            //Liv segmentet
            liv = svårhetsgrad();

            // Gör det finnare, samt fixar så man faktiskt kan börja gissa till ordet
            Console.Clear();
            Console.WriteLine("Nu kan de andra spelare titta på skärmen och börja spelet ^-^");
            färdigt.ToLower();
            word = färdigt;
            //Gör om ordet till massor av "_" som är lika med antalet bokstäver i ordet sig själv
            word = new('_', färdigt.Length);
            Console.WriteLine(word);

            //Går in till gissnings segmentet
            GissningssDel(ref gissarrätt, ref köra, ref gammalfellgissatbosktäver, ref gissning, ref liv, färdigt, ref word, ref fellgissatbokstäver);
            Console.WriteLine(word);

        }
        köra = "";
    }
    else if (köra == "n")
    {
        break;
    }


    // Sätter ens liv
    static int svårhetsgrad()
    {
        int liv;
        Console.WriteLine("Det finns tre svårighetsgrader?");
        Console.WriteLine("1 = Lätt [20liv] \n 2 = Normalt [11liv] \n  3 = Svårt [3liv]");
        Console.Write("Vad är dett önskade svårhetsgrad: ");
        //bestämer hur många gånger de kan ha fel innan de förlorar
        String svårhetsgrad = Console.ReadLine();
        switch (svårhetsgrad)
        {
            case "1":
                liv = 20; break;

            case "2":
                liv = 11; break;

            case "3":
                liv = 3; break;

            default:
                Console.Write("Secret level ^-^ ");
                Thread.Sleep(2000);
                Console.WriteLine(" \nGe min kod bara några sekunder.....");
                Thread.Sleep(5000);
                Console.WriteLine("\nUrsäkta, är nytt med sånt här");
                Thread.Sleep(2000);
                Console.Clear();
                liv = 1; break;
        }
        return liv;
    }

    // Här är sjävlaste koden för gissnings bitten av hänga gubbe
    static void GissningssDel(ref bool gissarrätt, ref string köra, ref string gammalfellgissatbosktäver, ref string gissning, ref int liv, string färdigt, ref string word, ref string fellgissatbokstäver)
    {

        for (; ; )
        {
            // Om man lyckasd gissa rätt på ordet så händer detta.
            if (färdigt == word)
            {
                Console.WriteLine("You did it ^-^ ");
                Thread.Sleep(5000);
                gammalfellgissatbosktäver = "";
                fellgissatbokstäver = "";
                break;
            }
            // Bitt kod där den tittar vad man gissar.
            gissning = Console.ReadLine();
            if (gissning.Length == 1)
            {

                // Denna loop håller på tills man har gått igenom varje bokstav i ordet man är efter för att titta om gissningen är rätt

                gissarrätt = false;
                for (int i = 0; i < färdigt.Length; i++)
                {

                    if (färdigt[i] == gissning[0])
                    {
                        // Om bokstaven x i färdigt är lika med gissning så kommer den att byta ut respektive _, i "word" så den får de rätta bokstaven
                        word = ReplaceCharInString(word, i, gissning[0]);
                        Console.Clear();
                        Console.WriteLine($"{word} \n\nDu har {liv} liv \n\nAlla felaktiga bokstäver du har gissat på: {fellgissatbokstäver}");
                        gissarrätt = true;
                    }
                }
                // om ens gissning är fel
                if (gissarrätt == false)
                {
                    liv--;
                    Console.WriteLine(liv);
                    Console.Clear();
                    if (fellgissatbokstäver.Contains(gissning[0]))
                    {
                        Console.WriteLine("Du har redan gissat på det här");
                        gammalfellgissatbosktäver = fellgissatbokstäver;
                    }
                    else
                    {
                        fellgissatbokstäver += gissning;
                        gammalfellgissatbosktäver = fellgissatbokstäver;
                    }
                    Console.WriteLine($"{word} \n\n Du har {liv} liv \n\n Alla felaktiga bokstäver du har gissat på: {gammalfellgissatbosktäver}");
                }

            }
            else if (gissning != färdigt)
            {
                Console.WriteLine("Fel");
                liv--;
                Console.WriteLine($"Du har bara {liv} liv kvar");
            }
            // Om man misslyckas med att gissa till rätt ord
            if (liv == 0)
            {
                Console.Beep();
                Console.Write($"{liv} kvar  Du förlora :3 \n\n Ordet var {färdigt} \n Om 5 sekunder så går du tillbaka till början :3");
                Thread.Sleep(TimeSpan.FromSeconds(5));
                gammalfellgissatbosktäver = "";
                fellgissatbokstäver = "";
                break;
            }
        }
    }
}



///Skapa ett Hangman spel!
///Be först användaren mata in ett ord.
///Be sedan användaren (eller en annan användare) att mata in en bokstav.
///Kontrollera om bokstav finns i det inmatade ordet.
///Om bokstaven finns, använd ReplaceCharInString metoden för att sätta in bokstaven på rätt plats eller platser.
///Om bokstaven inte finns, ta bort ett liv och informera användaren att gissningen var inkorrekt.
///Repetera tills användaren har gissat ordet korrekt eller fått slut på liv.
///

