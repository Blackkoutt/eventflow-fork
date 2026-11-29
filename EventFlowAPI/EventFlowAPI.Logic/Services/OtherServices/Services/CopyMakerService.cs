using EventFlowAPI.DB.Entities;
using EventFlowAPI.Logic.Errors;
using EventFlowAPI.Logic.ResultObject;
using EventFlowAPI.Logic.Services.OtherServices.Interfaces;
using EventFlowAPI.Logic.UnitOfWork;

namespace EventFlowAPI.Logic.Services.OtherServices.Services
{
    public class CopyMakerService(IUnitOfWork unitOfWork) : ICopyMakerService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Result<Hall>> MakeCopyOfHall(int hallId)
        {
            var hallEntity = await _unitOfWork.Halls.GetByIdAsync(hallId);

            if (hallEntity == null || !hallEntity.IsVisible)
                return Result<Hall>.Failure(HallError.NotFound);

            var hallCopy = await _unitOfWork.Halls.AddCopyAsync(hallEntity);
            await _unitOfWork.SaveChangesAsync();

            return Result<Hall>.Success(hallCopy);
        }
    }
}
