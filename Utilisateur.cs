using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cas_Cybersécurité
{
    public class Utilisateur
    {
        public DateTime date_de_creaction { get; set; }
        public string Email { get; set; }
        public int ID { get; set; }
        public string Mot_de_passe { get; set; }
        public string Nom { get; set; }
        public int Securiteld { get; set; }

        public Utilisateur(DateTime date_de_creaction, string Email, int ID, string Mot_de_passe, string Nom, int Securiteld)
        {
            this.date_de_creaction = date_de_creaction;
            this.Email = Email;
            this.ID = ID;
            this.Mot_de_passe = Mot_de_passe;
            this.Nom = Nom;
            this.Securiteld = Securiteld;

        }
        public Utilisateur() { }

        public string Tosrting()
        { return $"[Utilisateur] datde_creaction={date_de_creaction} Mot_de_passe={Mot_de_passe} Nom={Nom} Securiteld={Securiteld}"; }
    }
}
