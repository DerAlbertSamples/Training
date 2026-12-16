using Training.Web.Entities;

namespace Training.Web.Infrastructure.Mappings
{
    public static class ComponentMapper
    {
        public static Adresse ToAdresse(Adresse source)
        {
            if (source == null)
                return null;

            return new Adresse {Straße = source.Straße, PLZ = source.PLZ, Ort = source.Ort};
        }

        public static Contact ToContact(Contact source)
        {
            if (source == null)
                return null;

            return new Contact {EMail = source.EMail, Homepage = source.Homepage};
        }

        public static void CopyAdresse(Adresse source, Adresse destination)
        {
            if (source == null)
                return;

            destination.Straße = source.Straße;
            destination.PLZ = source.PLZ;
            destination.Ort = source.Ort;
        }

        public static void CopyContact(Contact source, Contact destination)
        {
            if (source == null)
                return;

            destination.EMail = source.EMail;
            destination.Homepage = source.Homepage;
        }
    }
}
