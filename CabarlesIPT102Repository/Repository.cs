using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;	
using Dapper;
using CabarlesIPT102Repository.Interfaces;


namespace CabarlesIPT102Repository
{
	public class Repository<R> : IRepository<R>	
	{
		private static SqlConnection CreateConnection(
			string connectionString) => new SqlConnection(connectionString);

		public async Task<IEnumerable<R>> AcquireAllAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			)
		{
			using var connection = CreateConnection(connectionString);
			return await connection.QueryAsync<R>(
				procedureName,
				parameters,
				commandType: System.Data.CommandType.StoredProcedure
				);
		}
		public async Task<R> AqquireByIdAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			)
		{
			using var connection = CreateConnection(connectionString);
			return await connection.QueryFirstOrDefault(
				procedureName,
				parameters,
				commandType: System.Data.CommandType.StoredProcedure
				);
		}
		public async Task<bool> CreateAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			)
		{
			using var connection = CreateConnection(connectionString);
			var result = await connection.ExecuteAsync(
				procedureName,
				parameters,
				commandType: System.Data.CommandType.StoredProcedure
				);
			return result > 0;
		}
		public async Task<bool> UpdateAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			)
		{
			using var connection = CreateConnection(connectionString);
			var result = await connection.ExecuteAsync(
				procedureName,
				parameters,
				commandType: System.Data.CommandType.StoredProcedure
				);
			return result > 0;
		}

		public async Task<bool> DeleteAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			)
		{
			using var connection = CreateConnection(connectionString);
			var result = await connection.ExecuteAsync(
				procedureName,
				parameters,
				commandType: System.Data.CommandType.StoredProcedure
				);
			return result > 0;
		}
	}
}
