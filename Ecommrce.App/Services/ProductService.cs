using AutoMapper;
using Ecommerce.Domin.Contracts;
using Ecommerce.Domin.Entities.Products;
using Ecommrce.App.Common;
using Ecommrce.App.Contracts;
using Ecommrce.App.DTOs.ProductDtos;
using Ecommrce.App.Specification;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommrce.App.Services
{
    public class ProductService : IProductService 
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);
            var data = _mapper.Map<IReadOnlyList<BrandDto>>(brands);
            return Result<IReadOnlyList<BrandDto>>.Ok(data);
        }

        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        {
            var spec = new ProductWithBrandAndTypeSpec(queryParams);
            var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec ,ct);
            var data = _mapper.Map<IReadOnlyList<ProductDto>>(products);
            var countSpec = new ProductCountSpecification(queryParams);
            var CountOfAllProducts = await _unitOfWork.GetRepository<Product , int>().CountAsync(countSpec);
            var result =  new PaginatedResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, CountOfAllProducts, data);
            return Result<PaginatedResult<ProductDto>>.Ok(result);
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);
            var data = _mapper.Map<IReadOnlyList<TypeDto>>(types);
            return Result<IReadOnlyList<TypeDto>>.Ok(data);
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var spec = new ProductWithBrandAndTypeSpec(id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec, ct);
            if (product == null)
                return Result<ProductDto>.Fail(Error.NotFound("Product not found", $"Product with the given id {id} does not exist."));
            return Result<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
        }
    }
}
