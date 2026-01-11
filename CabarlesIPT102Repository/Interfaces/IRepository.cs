using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;	


namespace CabarlesIPT102Repository.Interfaces
{
	public interface IRepository <R>
	{
		Task<IEnumerable<R>> AcquireAllAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			);

		Task<R> AqquireByIdAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			);

		Task<bool> CreateAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			);
		Task<bool> UpdateAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			);
		Task<bool> DeleteAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			);

	}
}
