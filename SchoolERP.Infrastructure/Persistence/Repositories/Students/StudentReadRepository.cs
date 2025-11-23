using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SchoolERP.Application.Abstractions.Persistence.Students;
using SchoolERP.Application.Common.Pagination;
using SchoolERP.Application.Features.Students.DTOs;
using System.Text;

namespace SchoolERP.Infrastructure.Persistence.Repositories.Students
{
    public class StudentReadRepository : IStudentReadRepository
    {
        private readonly string _connectionString;

        public StudentReadRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new Exception("DefaultConnection not found");
        }

        public async Task<StudentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            using var connection = new SqlConnection(_connectionString);

            const string sql = @"
                SELECT 
                    Id,

                    -- Personal Info
                    PersonalInfo_FirstName AS FirstName,
                    PersonalInfo_LastName AS LastName,
                    PersonalInfo_DateOfBirth AS DateOfBirth,
                    PersonalInfo_Gender AS Gender,

                    -- Contact
                    ContactInfo_Email AS Email,
                    ContactInfo_Phone AS Phone,

                    -- Guardian
                    GuardianInfo_FatherName AS FatherName,
                    GuardianInfo_MotherName AS MotherName,
                    GuardianInfo_GuardianPhone AS GuardianPhone,

                    -- Academic
                    AcademicInfo_RollNumber AS RollNumber,
                    AcademicInfo_GradeLevel AS GradeLevel,

                    -- Address
                    Address_Street AS Street,
                    Address_City AS City,
                    Address_State AS State,
                    Address_ZipCode AS ZipCode

                FROM Students
                WHERE Id = @Id AND DeletedAt IS NULL
            ";

            return await connection.QueryFirstOrDefaultAsync<StudentDto>(
                sql, new { Id = id });
        }

        public async Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            using var connection = new SqlConnection(_connectionString);

            const string sql = @"
                SELECT 
                    Id,
                    PersonalInfo_FirstName AS FirstName,
                    PersonalInfo_LastName AS LastName,
                    PersonalInfo_DateOfBirth AS DateOfBirth,
                    PersonalInfo_Gender AS Gender,
                    ContactInfo_Email AS Email,
                    ContactInfo_Phone AS Phone,
                    GuardianInfo_FatherName AS FatherName,
                    GuardianInfo_MotherName AS MotherName,
                    GuardianInfo_GuardianPhone AS GuardianPhone,
                    AcademicInfo_RollNumber AS RollNumber,
                    AcademicInfo_GradeLevel AS GradeLevel,
                    Address_Street AS Street,
                    Address_City AS City,
                    Address_State AS State,
                    Address_ZipCode AS ZipCode
                FROM Students
                WHERE DeletedAt IS NULL
            ";

            var result = await connection.QueryAsync<StudentDto>(sql);
            return result.ToList();
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
        {
            using var connection = new SqlConnection(_connectionString);

            const string sql = "SELECT COUNT(1) FROM Students WHERE Id = @Id AND DeletedAt IS NULL";

            var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id });

            return count > 0;
        }

        public async Task<PagedResult<StudentDto>> GetPagedAsync(
                                                                 int pageNumber,
                                                                 int pageSize,
                                                                 CancellationToken cancellationToken)
        {
            using var connection = new SqlConnection(_connectionString);

            var skip = (pageNumber - 1) * pageSize;

            const string sql = @"
        SELECT 
            Id,
            PersonalInfo_FirstName AS FirstName,
            PersonalInfo_LastName AS LastName,
            PersonalInfo_DateOfBirth AS DateOfBirth,
            PersonalInfo_Gender AS Gender,
            ContactInfo_Email AS Email,
            ContactInfo_Phone AS Phone,
            GuardianInfo_FatherName AS FatherName,
            GuardianInfo_MotherName AS MotherName,
            GuardianInfo_GuardianPhone AS GuardianPhone,
            AcademicInfo_RollNumber AS RollNumber,
            AcademicInfo_GradeLevel AS GradeLevel,
            Address_Street AS Street,
            Address_City AS City,
            Address_State AS State,
            Address_ZipCode AS ZipCode
        FROM Students
        WHERE DeletedAt IS NULL
        ORDER BY CreatedAt DESC
        OFFSET @Skip ROWS
        FETCH NEXT @PageSize ROWS ONLY;

        SELECT COUNT(1)
        FROM Students
        WHERE DeletedAt IS NULL;
    ";

            using var multi = await connection.QueryMultipleAsync(
                sql, new { Skip = skip, PageSize = pageSize });

            var items = (await multi.ReadAsync<StudentDto>()).ToList();
            var totalCount = await multi.ReadSingleAsync<int>();

            return new PagedResult<StudentDto>(items, pageNumber, pageSize, totalCount);
        }

        public async Task<PagedResult<StudentDto>> GetAdvancedAsync(
                                                                    QueryFilters filters,
                                                                    SortOptions sort,
                                                                    int pageNumber,
                                                                    int pageSize,
                                                                    CancellationToken cancellationToken)
        {
            using var connection = new SqlConnection(_connectionString);

            var skip = (pageNumber - 1) * pageSize;

            // Allowed sorting columns (to prevent injection)
            var allowedSorts = new HashSet<string>
    {
        "CreatedAt", "FirstName", "LastName", "Email", "GradeLevel"
    };

            var sortBy = allowedSorts.Contains(sort.SortBy ?? "")
                ? sort.SortBy
                : "CreatedAt";

            var orderDirection = sort.Desc ? "DESC" : "ASC";

            // Base query
            var sqlBuilder = new StringBuilder(@"
        SELECT 
            Id,
            PersonalInfo_FirstName AS FirstName,
            PersonalInfo_LastName AS LastName,
            PersonalInfo_DateOfBirth AS DateOfBirth,
            PersonalInfo_Gender AS Gender,
            ContactInfo_Email AS Email,
            ContactInfo_Phone AS Phone,
            GuardianInfo_FatherName AS FatherName,
            GuardianInfo_MotherName AS MotherName,
            GuardianInfo_GuardianPhone AS GuardianPhone,
            AcademicInfo_RollNumber AS RollNumber,
            AcademicInfo_GradeLevel AS GradeLevel,
            Address_Street AS Street,
            Address_City AS City,
            Address_State AS State,
            Address_ZipCode AS ZipCode,
            CreatedAt
        FROM Students
        WHERE DeletedAt IS NULL
    ");

            // Dynamic filters
            if (!string.IsNullOrEmpty(filters.Search))
            {
                sqlBuilder.Append(@"
            AND (
                PersonalInfo_FirstName LIKE @Search OR
                PersonalInfo_LastName LIKE @Search OR
                ContactInfo_Email LIKE @Search OR
                ContactInfo_Phone LIKE @Search
            )
        ");
            }

            if (filters.Gender.HasValue)
                sqlBuilder.Append(" AND PersonalInfo_Gender = @Gender");

            if (filters.GradeLevel.HasValue)
                sqlBuilder.Append(" AND AcademicInfo_GradeLevel = @GradeLevel");

            if (!string.IsNullOrEmpty(filters.City))
                sqlBuilder.Append(" AND Address_City = @City");

            if (!string.IsNullOrEmpty(filters.State))
                sqlBuilder.Append(" AND Address_State = @State");

            if (filters.CreatedFrom.HasValue)
                sqlBuilder.Append(" AND CreatedAt >= @CreatedFrom");

            if (filters.CreatedTo.HasValue)
                sqlBuilder.Append(" AND CreatedAt <= @CreatedTo");

            // Add sorting + pagination
            sqlBuilder.Append($@"
        ORDER BY {sortBy} {orderDirection}
        OFFSET @Skip ROWS
        FETCH NEXT @PageSize ROWS ONLY;

        SELECT COUNT(*)
        FROM Students
        WHERE DeletedAt IS NULL
    ");

            // Add same filters to count query
            if (!string.IsNullOrEmpty(filters.Search))
                sqlBuilder.Append(" AND (PersonalInfo_FirstName LIKE @Search OR PersonalInfo_LastName LIKE @Search)");

            if (filters.Gender.HasValue)
                sqlBuilder.Append(" AND PersonalInfo_Gender = @Gender");

            if (filters.GradeLevel.HasValue)
                sqlBuilder.Append(" AND AcademicInfo_GradeLevel = @GradeLevel");

            var sql = sqlBuilder.ToString();

            var parameters = new
            {
                Search = $"%{filters.Search}%",
                filters.Gender,
                filters.GradeLevel,
                filters.City,
                filters.State,
                filters.CreatedFrom,
                filters.CreatedTo,
                Skip = skip,
                PageSize = pageSize
            };

            using var multi = await connection.QueryMultipleAsync(sql, parameters);

            var items = (await multi.ReadAsync<StudentDto>()).ToList();
            var totalCount = await multi.ReadSingleAsync<int>();

            return new PagedResult<StudentDto>(items, pageNumber, pageSize, totalCount);
        }


    }
}
