using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.DTO.ResponseDto;
using EventFlowAPI.Logic.Enums;
using EventFlowAPI.Logic.Errors;
using EventFlowAPI.Logic.Helpers;
using EventFlowAPI.Logic.Mapper;
using EventFlowAPI.Logic.Query;
using EventFlowAPI.Logic.ResultObject;
using EventFlowAPI.Logic.Services.CRUDServices.Interfaces;
using EventFlowAPI.Logic.Services.OtherServices.Interfaces;
using System.Reflection;

namespace EventFlowAPI.Logic.Services.CRUDServices.Services
{
    public sealed class PaymentTypeService(IFileService fileService) : IPaymentTypeService
    {
        private readonly IFileService _fileService = fileService;

        public async Task<Result<IEnumerable<PaymentTypeResponseDto>>> GetAllAsync(PaymentTypeQuery query)
        {
            // Payment types are a fixed list in code, so they are filtered in memory
            IEnumerable<PaymentTypeInfo> records = PaymentTypeCatalogue.All;

            if (!string.IsNullOrEmpty(query.Name))
                records = records.Where(p => p.Name.Contains(query.Name, StringComparison.OrdinalIgnoreCase));

            var sortProperty = string.IsNullOrEmpty(query.SortBy) ? null :
                typeof(PaymentTypeInfo).GetProperty(query.SortBy, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (sortProperty != null)
            {
                records = query.SortDirection == SortDirection.DESC
                    ? records.OrderByDescending(p => sortProperty.GetValue(p))
                    : records.OrderBy(p => sortProperty.GetValue(p));
            }

            if (query.PageNumber != null && query.PageSize != null)
                records = records.Skip((int)((query.PageNumber - 1) * query.PageSize)).Take((int)query.PageSize);

            var response = records.Select(MapAsDto).ToList();
            return await Task.FromResult(Result<IEnumerable<PaymentTypeResponseDto>>.Success(response));
        }

        public async Task<Result<PaymentTypeResponseDto>> GetOneAsync(int id)
        {
            if (id < 0)
                return await Task.FromResult(Result<PaymentTypeResponseDto>.Failure(Error.RouteParamOutOfRange));

            var record = PaymentTypeCatalogue.All.FirstOrDefault(paymentType => paymentType.Id == id);
            if (record == null)
                return await Task.FromResult(Result<PaymentTypeResponseDto>.Failure(Error.NotFound));

            return await Task.FromResult(Result<PaymentTypeResponseDto>.Success(MapAsDto(record)));
        }

        public async Task<Result<BlobResponseDto>> GetImageAsync(int id)
        {
            if (id < 0)
                return Result<BlobResponseDto>.Failure(Error.RouteParamOutOfRange);

            var record = PaymentTypeCatalogue.All.FirstOrDefault(paymentType => paymentType.Id == id);
            if (record == null)
                return Result<BlobResponseDto>.Failure(Error.NotFound);

            return await _fileService.GetEntityPhoto(record);
        }

        private PaymentTypeResponseDto MapAsDto(PaymentTypeInfo entity)
        {
            var responseDto = entity.ToResponse();
            responseDto.PhotoEndpoint = $"/PaymentTypes/{responseDto.Id}/image";
            return responseDto;
        }
    }
}
