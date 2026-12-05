using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public ProductService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);
            var brandDtos = _mapper.Map<IReadOnlyList<ProductBrand>, IReadOnlyList<BrandDto>>(brands);
            return Result<IReadOnlyList<BrandDto>>.Ok(brandDtos);
        }

        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(queryParams);

            var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec, ct);
            var mappedProducts = _mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductDto>>(products);
            var countOfAllProducts = await _unitOfWork.GetRepository<Product, int>().CountAsync(new ProductCountSpecifications(queryParams), ct);
            var result = new PaginatedResult<ProductDto>( queryParams.PageSize, queryParams.PageIndex, countOfAllProducts, mappedProducts);
            return Result<PaginatedResult<ProductDto>>.Ok(result);
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);
            var typesDtos = _mapper.Map<IReadOnlyList<ProductType>,IReadOnlyList< TypeDto >> (types);
            return Result<IReadOnlyList<TypeDto>>.Ok(typesDtos);
        }

        public async Task<Result<ProductDto?>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec, ct);
            if (product == null)
            {
                return Result<ProductDto?>.Fail(Error.Failure("Product not found"));
            }
            var mappedProduct = _mapper.Map<Product, ProductDto>(product);
            return Result<ProductDto>.Ok(mappedProduct);
        }
    }
}
