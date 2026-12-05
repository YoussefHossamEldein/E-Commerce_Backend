using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;
        public BasketService(IBasketRepository basketRepository,IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }

        public async Task<Result<BasketDto>> CreateOrUpdateBasket(BasketDto basket, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            var customerBasket = _mapper.Map<BasketDto, CustomerBasket>(basket);
            var result = await _basketRepository.CreateOrUpdateBasketAsync(customerBasket, timeToLive, ct);
            return result != null ? Result<BasketDto>.Ok(basket) : Result<BasketDto>.Fail(Error.Failure("Failed to create or update basket"));
        }

        public async Task<Result<bool>> DeleteBasket(string basketId, CancellationToken ct = default)
        {
            var result = await _basketRepository.DeleteBasket(basketId, ct);
            return result ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("BasketNotDeleted","Basket could not be deleted"));
        }

        public async Task<Result<BasketDto>> GetBasket(string basketId, CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId, ct);
            return basket != null ? Result<BasketDto>.Ok(_mapper.Map<CustomerBasket, BasketDto>(basket))
                           : Result<BasketDto>.Fail(Error.Failure("Basket not found"));
        }
    }
}
