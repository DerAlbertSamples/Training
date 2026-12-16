using Training.Web.Entities;
using Training.Web.Models;

namespace Training.Web.Infrastructure.Mappings
{
    public static class PersonMapper
    {
        public static Person ToPerson(EditPersonCreateModel model)
        {
            return new Person {Anrede = model.Anrede, Vorname = model.Vorname, Nachname = model.Nachname};
        }

        public static void Apply(EditPersonEditModel model, Person person)
        {
            person.Anrede = model.Anrede;
            person.Vorname = model.Vorname;
            person.Nachname = model.Nachname;
            ComponentMapper.CopyAdresse(model.Adresse, person.Adresse);
            ComponentMapper.CopyContact(model.Contact, person.Contact);
        }

        public static EditPersonEditModel ToEditModel(Person person)
        {
            var model = new EditPersonEditModel {Id = person.Id, Anrede = person.Anrede, Vorname = person.Vorname, Nachname = person.Nachname};
            ComponentMapper.CopyAdresse(person.Adresse, model.Adresse);
            ComponentMapper.CopyContact(person.Contact, model.Contact);
            return model;
        }

        public static EditPersonDetailsModel ToDetailsModel(Person person)
        {
            var model = new EditPersonDetailsModel {Id = person.Id, Anrede = person.Anrede, Vorname = person.Vorname, Nachname = person.Nachname};
            ComponentMapper.CopyAdresse(person.Adresse, model.Adresse);
            ComponentMapper.CopyContact(person.Contact, model.Contact);
            return model;
        }

        public static EditPersonDeleteModel ToDeleteModel(Person person)
        {
            return new EditPersonDeleteModel {Id = person.Id, Anrede = person.Anrede, Vorname = person.Vorname, Nachname = person.Nachname};
        }
    }
}
