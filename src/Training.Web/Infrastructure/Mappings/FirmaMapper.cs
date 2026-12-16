using System.Linq;
using Training.Web.Entities;
using Training.Web.Models;

namespace Training.Web.Infrastructure.Mappings
{
    public static class FirmaMapper
    {
        public static Firma ToFirma(EditFirmaCreateModel model)
        {
            return new Firma {Name1 = model.Name1, Name2 = model.Name2};
        }

        public static void Apply(EditFirmaEditModel model, Firma firma)
        {
            firma.Name1 = model.Name1;
            firma.Name2 = model.Name2;
            firma.Adresse = ComponentMapper.ToAdresse(model.Adresse);
            firma.Contact = ComponentMapper.ToContact(model.Contact);
        }

        public static EditFirmaIndexModel ToIndexModel(Firma firma)
        {
            return new EditFirmaIndexModel {Id = firma.Id, Name1 = firma.Name1, Name2 = firma.Name2};
        }

        public static EditFirmaDeleteModel ToDeleteModel(Firma firma)
        {
            return new EditFirmaDeleteModel {Id = firma.Id, Name1 = firma.Name1, Name2 = firma.Name2};
        }

        public static EditFirmaEditModel ToEditModel(Firma firma)
        {
            return new EditFirmaEditModel
                {
                    Id = firma.Id,
                    Name1 = firma.Name1,
                    Name2 = firma.Name2,
                    Adresse = ComponentMapper.ToAdresse(firma.Adresse),
                    Contact = ComponentMapper.ToContact(firma.Contact)
                };
        }

        public static EditFirmaDetailsModel ToDetailsModel(Firma firma)
        {
            return new EditFirmaDetailsModel
                {
                    Id = firma.Id,
                    Name1 = firma.Name1,
                    Name2 = firma.Name2,
                    Adresse = ComponentMapper.ToAdresse(firma.Adresse),
                    Contact = ComponentMapper.ToContact(firma.Contact),
                    Abteilungen = firma.Abteilungen.Select(a => ToAbteilungModel(a)).ToList()
                };
        }

        static EditFirmaDetailsModel.AbteilungModel ToAbteilungModel(Abteilung abteilung)
        {
            return new EditFirmaDetailsModel.AbteilungModel
                {
                    Id = abteilung.Id,
                    Name = abteilung.Name,
                    Personen = abteilung.Personen.Select(p => ToPersonModel(p)).ToList()
                };
        }

        static EditFirmaDetailsModel.PersonModel ToPersonModel(Person person)
        {
            return new EditFirmaDetailsModel.PersonModel
                {
                    Id = person.Id,
                    Vorname = person.Vorname,
                    Nachname = person.Nachname
                };
        }
    }
}
