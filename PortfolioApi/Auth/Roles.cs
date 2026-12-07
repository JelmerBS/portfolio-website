namespace PortfolioApi.Auth;

// Vaste namen voor de rollen, zodat je nergens een typfout in een string kunt maken.
public static class Roles
{
    public const string Gast = "Gast";       // krijgt iedereen bij registratie
    public const string Editor = "Editor";   // mag projecten en blogposts beheren
    public const string Admin = "Admin";     // mag ook beheren (expliciet in de policy opgenomen)

    public static readonly string[] Alle = { Gast, Editor, Admin };
}

// Naam van de autorisatieregel (policy) voor schrijfacties.
public static class Policies
{
    public const string KanBewerken = "KanBewerken";
}
