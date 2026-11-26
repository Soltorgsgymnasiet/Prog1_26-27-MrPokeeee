using System.ComponentModel.Design;
using System.Runtime.InteropServices;

/// <summary>
/// Returns a string with a single character replaced at the given position.
/// <param name="text">String to be modified.</param>
/// <param name="position">The index where the character will be replaced.</param>
/// <param name="letter">The replacement character.</param>
/// <returns>A string with the given character replaced at the given index.</returns>
/// </summary>
Console.Title= "Hänga gubbe";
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
string användabokstäver = "";
string fellgissatboks = "";
string JaellNej = "";

while (true)
{
    Console.Clear();
    Console.Write($"Vill du sätta igång spelet?  [J/N] ");
    string köra = Console.ReadLine().ToLower();

    if (köra == "j")
    {
        
        Console.WriteLine("Vilkent gamemode vill du ha? \n\n Ett slumpmessigt ord: 1 \n\n Ditt egna ord: 2 \n");
        spelläge = Console.ReadLine();

        if ("1" == spelläge)
        {
            //Tar ett ord och trimar den så det blir bara ordet 
            färdigt = await sharedClient.GetStringAsync("");
            färdigt = färdigt.Trim('[', ']', '"');

            //Liv segmenetet
            liv = svårhetsgrad();

            // Gör det finnare, samt fixar så man faktiskt kan börja gissa till ordet
            Console.Clear();
            färdigt.ToLower();
            word = färdigt;
            word = new('_', färdigt.Length);
            Console.WriteLine(word);

            //Går in till gissnings segmentet
            GissningssDel(ref gissarrätt, ref gissning, ref liv, färdigt, ref word, ref fellgissatboks);
            Console.WriteLine(word);
        }
        else if ("2" == spelläge)
        {
            Console.Write($"Hejsan spelare 1: Välj ett ord för att börja spela: ");
            färdigt = Console.ReadLine();

            //Liv segmentet
            liv = svårhetsgrad();

            // Gör det finnare, samt fixar så man faktiskt kan börja gissa till ordet
            Console.Clear();
            Console.WriteLine("Nu kan de andra spelare titta på skärmen och börja spelet ^-^");
            färdigt.ToLower();
            word = färdigt;
            word = new('_', färdigt.Length);
            Console.WriteLine(word);

            //Går in till gissnings segmentet
            GissningssDel(ref gissarrätt, ref gissning, ref liv, färdigt, ref word, ref fellgissatboks);
            Console.WriteLine(word);
        }
        köra = "";
    }
    else if (köra == "n")
    {
        break;
    }
}

// Sätter ens liv
static int svårhetsgrad()
{
    int liv;
    Console.WriteLine("Det finns tre svårighetsgrader?");
    Console.WriteLine("1 = Lätt   2 = Normalt   3 = Svårt");
    Console.Write("Vad är det mi vill ha: ");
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
            Console.Write("Secret level");
            liv = 1; break;
    }
    return liv;
}

// Här är sjävlaste koden för gissnings bitten av hänga gubbe
static void GissningssDel(ref bool gissarrätt, ref string gissning, ref int liv, string färdigt, ref string word, ref string fellgissatboks)
{
    for (; ; )
    {
        if (färdigt == word)
        {
            Console.WriteLine("You did it ^-^ ");
            break;
        }
        
        gissning = Console.ReadLine();
        if (gissning.Length == 1)
        {

            // Denna loop håller på tills man har gått igenom varje bokstav i ordet man är efter för att titta om gissningen är rätt
            
            gissarrätt = false;
            for (int i = 0; i < färdigt.Length; i++)
            {
                
                if (färdigt[i] == gissning[0])
                {
                    // Om bokstaven x i färdigt är lika med gissning så kommer den att byta ut respektive _ i "word" så den får de rätta bokstaven
                    word = ReplaceCharInString(word, i, gissning[0]);
                    Console.Clear();
                    Console.WriteLine($"{word} \n\n {liv} {fellgissatboks}");
                    gissarrätt = true;
                    
                }
            }
            if (gissarrätt == false)
            {
                liv--;
                Console.WriteLine(liv);
            }
        }
        else if (gissning != färdigt)
        {
            Console.WriteLine("Fel");
            liv--;
            Console.WriteLine($"Du har bara {liv} liv kvar");
        }
        if (liv == 0)
        {
            Console.WriteLine($"{liv} kvar  Du förlora :3");
            break;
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

