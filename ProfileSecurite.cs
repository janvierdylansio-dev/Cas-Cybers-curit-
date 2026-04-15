// See https://aka.ms/new-console-template for more information


class ProfilSecurite
{
    public string Compte_Verrouillé { get; set; }
    public DateTime Date_de_verrouillage { get; set; }
    public DateTime Dernière_Connexion { get; set; }
    public int ID { get; set; }
    public bool MfaActive { get; set; }
    public string NbTentativeEchouer { get; set; }
    public string Niveau_Acces { get; set; }

    public ProfilSecurite(string Compte_Verrouillé, DateTime Date_de_verrouillage, DateTime Dernière_Connexion, int ID, bool MfaActive, string NbTentativeEchouer, string Niveau_Acces)
    {
        this.Compte_Verrouillé = Compte_Verrouillé;
        this.Date_de_verrouillage = Date_de_verrouillage;
        this.ID = ID;
        this.NbTentativeEchouer = NbTentativeEchouer;
        this.MfaActive = MfaActive;
        this.Niveau_Acces = Niveau_Acces;

    }
    public string Tostring()
    { return $" [ProfilSecurite] Compte_Verrouillé{Compte_Verrouillé} Date_de_verrouillé={Date_de_verrouillage} ID={ID} MfaActive={MfaActive} NbTentativeEchouer={NbTentativeEchouer} Niveau_Acces={Niveau_Acces}"; }
}
