
using Dapper;
using KYC.API.KycForm.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
namespace KYC.API.KycForm.Services
{
    public class FormServices
    {
        private readonly string? _connectionString;

        public FormServices(IConfiguration configuration)
        {
           _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<bool> CreateKycFormAsync(Form kycForm)
        {
            using var connection = new SqlConnection(_connectionString);
            var rows = await connection.ExecuteAsync(
                 "CreateKycForm",
                 new
                 {
                     kycForm.FullName,
                     kycForm.Email,
                     kycForm.Phone,
                     kycForm.ProvinceId,
                     kycForm.DistrictId,
                     kycForm.MunicipalityId,
                     kycForm.WardNo,
                     kycForm.Tole,
                     kycForm.DOB,
                 },
                 commandType: CommandType.StoredProcedure
             );

            return rows > 0;
        }


        public async Task<IEnumerable<Province>> GetProvincesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Province>(
             "GetProvinces",  
              commandType: CommandType.StoredProcedure
             );
        }

        public async Task<IEnumerable<District>> GetDistrictsByProvinceIdAsync(int provinceId)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<District>(
                "GetDistrictsByProvinceId", 
                new { ProvinceId = provinceId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<Municipality>> GetMunicipalitiesByDistrictIdAsync(int districtId)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Municipality>(
                "GetMunicipalitiesByDistrictId", 
                new { DistrictId = districtId },
                commandType: CommandType.StoredProcedure
            );
        }
    }
        
}
