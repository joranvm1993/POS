namespace POS.Infraestructure.Persistences.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        //Declaracion o matricula de interfaces a nivel de repositorio
        ICategoryRepository Category { get; }
        void SavedChanges();
        Task SaveChangesAsync();

    }
}
