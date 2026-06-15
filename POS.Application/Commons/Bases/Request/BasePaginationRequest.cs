namespace POS.Application.Commons.Bases.Request
{
    public class BasePaginationRequest
    {
        public int NumPage { get; set; } = 1; //primera pagina por la que va a empezar la propiedad
        public int NumRecordsPage { get; set; } = 10; //muestra 10 registros por pagina

        private readonly int NumMaxRecordsPage = 50;
        public string Order { get; set; } = "asc";
        public string? Sort { get; set; } = null;
        public int Records
        {
            get => NumRecordsPage;
            set
            {
                NumRecordsPage = (value > NumMaxRecordsPage) ? NumMaxRecordsPage : value;
            }

        }

    }
}
