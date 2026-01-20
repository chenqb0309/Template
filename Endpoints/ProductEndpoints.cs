using FastEndpoints;
using Template.Core.DTOs;
using Template.Core.Entities;
using Template.Core.Interfaces;

namespace Template.Endpoints;

/// <summary>
/// 取得所有產品
/// </summary>
public class GetProductsEndpoint : EndpointWithoutRequest<List<ProductDto>>
{
    private readonly IRepository<Product> _productRepository;

    public GetProductsEndpoint(IRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public override void Configure()
    {
        Get("/api/products");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "取得所有產品";
            s.Description = "取得產品清單";
            s.Responses[200] = "成功";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var products = await _productRepository.GetAllAsync(ct);
        
        var productDtos = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            Category = p.Category,
            IsActive = p.IsActive
        }).ToList();

        Response = productDtos;
    }
}

/// <summary>
/// 根據ID取得產品
/// </summary>
public class GetProductByIdEndpoint : Endpoint<GetProductByIdRequest, ProductDto>
{
    private readonly IRepository<Product> _productRepository;

    public GetProductByIdEndpoint(IRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public override void Configure()
    {
        Get("/api/products/{id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "根據ID取得產品";
            s.Responses[200] = "成功";
            s.Responses[404] = "找不到產品";
        });
    }

    public override async Task HandleAsync(GetProductByIdRequest req, CancellationToken ct)
    {
        var product = await _productRepository.GetByIdAsync(req.Id, ct);

        if (product == null)
        {
            HttpContext.Response.StatusCode = 404;
            return;
        }

        var productDto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            Category = product.Category,
            IsActive = product.IsActive
        };

        Response = productDto;
    }
}

public class GetProductByIdRequest
{
    public Guid Id { get; set; }
}

/// <summary>
/// 建立產品
/// </summary>
public class CreateProductEndpoint : Endpoint<CreateProductRequest, ProductDto>
{
    private readonly IRepository<Product> _productRepository;

    public CreateProductEndpoint(IRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public override void Configure()
    {
        Post("/api/products");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "建立新產品";
            s.Responses[201] = "建立成功";
            s.Responses[400] = "請求參數錯誤";
        });
    }

    public override async Task HandleAsync(CreateProductRequest req, CancellationToken ct)
    {
        var product = new Product
        {
            Name = req.Name,
            Description = req.Description,
            Price = req.Price,
            StockQuantity = req.StockQuantity,
            Category = req.Category,
            CreatedBy = "System"
        };

        var created = await _productRepository.AddAsync(product, ct);

        var productDto = new ProductDto
        {
            Id = created.Id,
            Name = created.Name,
            Description = created.Description,
            Price = created.Price,
            StockQuantity = created.StockQuantity,
            Category = created.Category,
            IsActive = created.IsActive
        };

        HttpContext.Response.StatusCode = 201;
        Response = productDto;
    }
}
