using MediatR;
using SchoolERP.Application.Abstractions.Persistence.Students;
using SchoolERP.Application.Common.Pagination;
using SchoolERP.Application.Features.Students.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolERP.Application.Features.Students.Queries.GetStudentsAdvanced
{
    public class GetStudentsAdvancedQueryHandler
       : IRequestHandler<GetStudentsAdvancedQuery, PagedResult<StudentDto>>
    {
        private readonly IStudentReadRepository _readRepository;

        public GetStudentsAdvancedQueryHandler(
            IStudentReadRepository readRepository)
        {
            _readRepository = readRepository;
        }

        public Task<PagedResult<StudentDto>> Handle(
            GetStudentsAdvancedQuery request,
            CancellationToken cancellationToken)
        {
            return _readRepository.GetAdvancedAsync(
                request.Filters,
                request.Sort,
                request.PageNumber,
                request.PageSize,
                cancellationToken);
        }
    }
}
