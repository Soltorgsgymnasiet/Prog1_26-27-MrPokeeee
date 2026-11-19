using System.ComponentModel.Design;

/// <summary>
/// Returns a string with a single character replaced at the given position.
/// <param name="text">String to be modified.</param>
/// <param name="position">The index where the character will be replaced.</param>
/// <param name="letter">The replacement character.</param>
/// <returns>A string with the given character replaced at the given index.</returns>
/// </summary>
static string ReplaceCharInString(string text, int position, char letter)
{
    text = text.Remove(position, 1);
    text = text.Insert(position, letter.ToString());

    return text;
}
Console.Write($"Hejsan, vill ni Köra spelet eller Stänga av: ");
string köra = Console.ReadLine().ToLower();
string gissarrätt;
string gissning = "";
int liv = 0;

while (köra == "köra")
{
    Console.Write($"Hejsan spelare 1: Välj ett ord för att börja spela: ");
    string färdigt = Console.ReadLine();

    Console.WriteLine("Det finns tre svårighetsgrader?");
    Console.Write("1 = Lätt   2 = Normalt   3 = Svårt");
    Console.Write("Vilken vill du sätta denna runda på: ");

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
    
    Console.Clear();
    Console.WriteLine("Nu kan de andra spelare titta på skärmen och börja spelet ^-^");
    färdigt.ToLower();
    string word = färdigt;
    word = new ('_', färdigt.Length);
    Console.WriteLine(word);
    // tar bort ett liv om ett fel
    for(; ; )
    {
        if (färdigt == word)
        {
            Console.WriteLine("You did it ^-^ ");
        }
        gissning = Console.ReadLine();
        if (gissning.Length == 1)
        {
            for (int i = 0; i < färdigt.Length; i++)
            {
                gissarrätt = "false";
                if (färdigt[i] == gissning[0])
                {
                    färdigt[i] = gissning;
                    gissarrätt = "true";
                }
            }
        }
        else if(gissning != färdigt)
        {
            Console.WriteLine("Fel");
            liv--;
        }
    }
    





        // Kommer fortsätta tills loopen har gått igenom hela loppen

        while (true)
        {

        }
    // int i = 0; i < färdigt.Length; i++
    Console.WriteLine(word);

}


///Skapa ett Hangman spel!
///Be först användaren mata in ett ord.
///Be sedan användaren (eller en annan användare) att mata in en bokstav.
///Kontrollera om bokstav finns i det inmatade ordet.
///Om bokstaven finns, använd ReplaceCharInString metoden för att sätta in bokstaven på rätt plats eller platser.
///Om bokstaven inte finns, ta bort ett liv och informera användaren att gissningen var inkorrekt.
///Repetera tills användaren har gissat ordet korrekt eller fått slut på liv.
///

