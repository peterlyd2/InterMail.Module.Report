using System;

namespace InterMail.Module.WismoReport.Repository
{
    public sealed class IncompleteWismoReportDataException : Exception
    {
        public IncompleteWismoReportDataException()
            : base("Rapporten kan ikke genereres: et eller flere produktionsjobs mangler kampagne-ID eller brand. Udfyld de manglende oplysninger og prøv igen.")
        {
        }
    }
}
