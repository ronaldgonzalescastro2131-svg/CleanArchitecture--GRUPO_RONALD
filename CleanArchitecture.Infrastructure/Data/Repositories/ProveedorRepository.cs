using CleanArchitecture.Application.Interface;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Infrastructure.Data;

namespace CleanArchitecture.Infrastructure.Data.Repositories
{
	public class ProveedorRepository : RepositoryBase<Proveedor>, IProveedorRepository
	{
		public ProveedorRepository(ApplicationDbContext context) : base(context)
		{
		}
	}
}

