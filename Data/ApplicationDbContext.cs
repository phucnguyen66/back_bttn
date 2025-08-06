using Microsoft.EntityFrameworkCore;

namespace HRM_PNS_V2.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext()
		{
		}
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{
		}
		//thêm phần model các bảng
	}
}
