using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Order_Information_And_Purchasing.Application.DTO.AuthDTO;
using Order_Information_And_Purchasing.Application.DTO.CustomerDTO;
using Order_Information_And_Purchasing.Application.DTO.OrderDTO;
using Order_Information_And_Purchasing.Application.DTO.ProductDTO;
using Order_Information_And_Purchasing.Common;
using Order_Information_And_Purchasing.Infrastructure.UnitOfWork;
using Order_Information_And_Purchasing.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography.Xml;
using System.Text;

namespace Order_Information_And_Purchasing.Application.Services
{
    public class Service : IService
    {
        protected readonly IUnitOfWork _unit;
        protected readonly IMapper _mapper;
        protected readonly IConfiguration _configuration;

        public Service(IUnitOfWork unit, IMapper mapper, IConfiguration configuration)
        {
            _unit = unit;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<ServiceResponse<Guid>> CreateCustomerAsync(CreateCustomerDTO customer)
        {
            //Front-end den gelen bilgileri(kullanıcının arayüzde girdiği bilgiler=>customer nesnesi) onu alıp customer entity' si ile eşler.
            var newCustomer = _mapper.Map<Customer>(customer);
            newCustomer.CreatedAt = DateTime.UtcNow;
            newCustomer.MemberShip = Customer.Status_MemberShip.Active;
            newCustomer.IsDeleted = false;

            await _unit.CustomerUOW.AddAsync(newCustomer);
            await _unit.SaveChangesAsync();

            //Result pattern ile durum mesajı gönderiyoruz.
            return ServiceResponse<Guid>.Success(newCustomer.Id, "Customer created successfully");
        }

        public async Task<ServiceResponse<Guid>> CreateOrderAsync(CreateOrderDTO order)
        {
            //Önce kullanıcı kayıtlı mı diye kontrol edilir. Sisteme kayıtlı olmayan kullanıcı sipariş oluşturamaz.
            var customer = await _unit.CustomerUOW.GetByIdAsync(order.CustomerId);
            if (customer == null || customer.IsDeleted)
            {
                return ServiceResponse<Guid>.Fail("Sipariş oluşturulamadı : Müşteri kaydı sistemde kayıtlı değil");
            }

            var newOrderId = Guid.NewGuid();
            var newOrder = new Order
            {
                Id = newOrderId,
                CustomerId = order.CustomerId,
                CreatedAt = DateTime.UtcNow,
                OrderStatus = Order.Status.PendingPayment,
                IsDeleted = false,
                TotalPrice = 0,
                OrderDetails = new List<OrderDetail>()
            };
            foreach (var item in order.OrderDetailItems)
            {
                var product = await _unit.ProductUOW.GetByIdAsync(item.ProductId);
                if (product == null || product.IsDeleted)
                {
                    return ServiceResponse<Guid>.Fail($"Product not found : {item.ProductId}");
                }
                newOrder.OrderDetails.Add(new OrderDetail
                {
                    Id = Guid.NewGuid(),
                    OrderId = newOrderId,
                    UnitPrice = product.ProductPrice,
                    ProductName = product.ProductName,
                    Quantity = item.Quantity,
                    IsDeleted = false,
                });
                newOrder.TotalPrice += product.ProductPrice * item.Quantity;
            }
            await _unit.OrderUOW.AddAsync(newOrder);
            await _unit.SaveChangesAsync();

            return ServiceResponse<Guid>.Success(newOrder.Id, "Order created successfully");
        }

        public async Task<ServiceResponse<Guid>> CreateProductAsync(CreateProductDTO product)
        {
            var newProduct = _mapper.Map<Product>(product);
            newProduct.CreatedAt = DateTime.UtcNow;
            newProduct.ProductStatus = Product.Status.Active;
            newProduct.IsDeleted = false;

            await _unit.ProductUOW.AddAsync(newProduct);
            await _unit.SaveChangesAsync();

            return ServiceResponse<Guid>.Success(newProduct.Id, "Product created successfully");
        }

        public async Task<ServiceResponse<Guid>> DeleteCustomerAsync(Guid id)
        {
            var deleteCustomer = await _unit.CustomerUOW.GetByIdAsync(id);

            if (deleteCustomer == null || deleteCustomer.IsDeleted)
                return ServiceResponse<Guid>.Fail("Customer not found.");

            deleteCustomer.IsDeleted = true;
            deleteCustomer.MemberShip = Customer.Status_MemberShip.Passive;
            deleteCustomer.UpdatedAt = DateTime.UtcNow;

            await _unit.SaveChangesAsync();

            return ServiceResponse<Guid>.Success(deleteCustomer.Id, "Customer deleted successfully.");
        }

        public async Task<ServiceResponse<Guid>> DeleteOrderAsync(Guid id)
        {
            var deleteOrder = await _unit.OrderUOW.GetByIdAsync(id);

            if (deleteOrder == null || deleteOrder.IsDeleted)
                return ServiceResponse<Guid>.Fail("Order not found.");

            deleteOrder.IsDeleted = true;
            deleteOrder.OrderStatus = Order.Status.Cancelled;
            deleteOrder.UpdatedAt = DateTime.UtcNow;

            await _unit.SaveChangesAsync();

            return ServiceResponse<Guid>.Success(deleteOrder.Id, "Order deleted successfully.");
        }

        public async Task<ServiceResponse<Guid>> DeleteProductAsync(Guid id)
        {
            var deleteProduct = await _unit.ProductUOW.GetByIdAsync(id);

            if (deleteProduct == null || deleteProduct.IsDeleted)
                return ServiceResponse<Guid>.Fail("Product not found");

            deleteProduct.IsDeleted = true;
            deleteProduct.ProductStatus = Product.Status.Passive;
            deleteProduct.UpdatedAt = DateTime.UtcNow;

            await _unit.SaveChangesAsync();

            return ServiceResponse<Guid>.Success(deleteProduct.Id, "Product deleted successfully");
        }

        public async Task<ServiceResponse<List<ResponseCustomerDTO>>> GetAllCustomersAsync()
        {
            var customers = await _unit.CustomerUOW.GetAll().Where(x => !x.IsDeleted).ToListAsync();

            var mapped = _mapper.Map<List<ResponseCustomerDTO>>(customers);

            return ServiceResponse<List<ResponseCustomerDTO>>.Success(mapped, "The list of users has been successfully displayed");
        }

        public async Task<ServiceResponse<List<ResponseProductDTO>>> GetAllProductsAsync()
        {
            var products = await _unit.ProductUOW.GetAll().Where(x => !x.IsDeleted).ToListAsync();

            var mapped = _mapper.Map<List<ResponseProductDTO>>(products);

            return ServiceResponse<List<ResponseProductDTO>>.Success(mapped, "The list of products has been successfully displayed");

        }

        public async Task<ServiceResponse<ResponseCustomerDTO>> GetCustomerByIdAsync(Guid id)
        {
            var customer = await _unit.CustomerUOW.GetByIdAsync(id);

            if (customer == null || customer.IsDeleted)
                return ServiceResponse<ResponseCustomerDTO>.Fail("Customer not found");

            var mapped = _mapper.Map<ResponseCustomerDTO>(customer);

            return ServiceResponse<ResponseCustomerDTO>.Success(mapped, "User information is listed based on the ID number you entered ");
        }

        public async Task<ServiceResponse<ResponseOrderDTO>> GetOrderByIdAsync(Guid id)
        {
            var order = await _unit.OrderUOW.GetOrderWithDetailByIdAsync(id);

            if (order == null || order.IsDeleted)
                return ServiceResponse<ResponseOrderDTO>.Fail("Order not found");

            var mapped = _mapper.Map<ResponseOrderDTO>(order);

            return ServiceResponse<ResponseOrderDTO>.Success(mapped, "Order information is listed based on the ID number you entered");
        }

        public async Task<ServiceResponse<List<ResponseOrderDTO>>> GetOrdersWithDetailAsync()
        {
            var orders = await _unit.OrderUOW.GetAllOrdersWithDetails().Where(x => !x.IsDeleted).ToListAsync();

            if (!orders.Any())
                return ServiceResponse<List<ResponseOrderDTO>>.Fail("Order not found");

            var mapped = _mapper.Map<List<ResponseOrderDTO>>(orders);

            return ServiceResponse<List<ResponseOrderDTO>>.Success(mapped, "All orders are listed along with their details");
        }

        public async Task<ServiceResponse<List<ResponseCustomerDTO>>> GetPagedCustomersAsync(int pageNumber = 1, int pageSize = 10)
        {
            var pageQuery = _unit.CustomerUOW.GetAll().Where(x => !x.IsDeleted);
            var totalRecord = await pageQuery.CountAsync();
            var data = await pageQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var mapped = _mapper.Map<List<ResponseCustomerDTO>>(data);

            return ServiceResponse<List<ResponseCustomerDTO>>.Success(mapped, $"Totals {totalRecord} records {mapped.Count} listed");
        }

        public async Task<ServiceResponse<List<ResponseOrderDTO>>> GetPagedOrdersWithDetailAsync(int pageNumber = 1, int size = 10)
        {
            var pageQuery = _unit.OrderUOW.GetAllOrdersWithDetails().Where(x => !x.IsDeleted);
            var totalRecord = await pageQuery.CountAsync();
            var pageOrders = await pageQuery
                .Skip((pageNumber - 1) * size)
                .Take(size)
                .ToListAsync();

            if (pageOrders == null || !pageOrders.Any())
                return ServiceResponse<List<ResponseOrderDTO>>.Fail("Orders not found");

            var mapped = _mapper.Map<List<ResponseOrderDTO>>(pageOrders);

            return ServiceResponse<List<ResponseOrderDTO>>.Success(mapped, $"Totals {totalRecord} records {mapped.Count} listed");
        }

        public async Task<ServiceResponse<List<ResponseProductDTO>>> GetPagedProductsAsync(int pageNumber = 1, int size = 10)
        {
            var pageQuery = _unit.ProductUOW.GetAll().Where(x => !x.IsDeleted);
            var totalRecord = await pageQuery.CountAsync();
            var pageProducts = await pageQuery
                .Skip((pageNumber - 1) * size)
                .Take(size)
                .ToListAsync();

            var mapped = _mapper.Map<List<ResponseProductDTO>>(pageProducts);

            return ServiceResponse<List<ResponseProductDTO>>.Success(mapped, $"Totals {totalRecord} records {mapped.Count} listed");
        }

        public async Task<ServiceResponse<ResponseProductDTO>> GetProductByIdAsync(Guid id)
        {
            var product = await _unit.ProductUOW.GetByIdAsync(id);
            if (product == null || product.IsDeleted)
                return ServiceResponse<ResponseProductDTO>.Fail("Product not found");

            var mapped = _mapper.Map<ResponseProductDTO>(product);

            return ServiceResponse<ResponseProductDTO>.Success(mapped, "Product information is listed based on the ID number you entered");
        }

        public async Task<ServiceResponse<LoginResponseDTO>> LoginAsync(LoginRequestDTO dto)
        {
            //Username ile Mail aynı olmalı onun kontrolü yapılıyor
            var customer = await _unit.CustomerUOW.GetAll().FirstOrDefaultAsync(x => x.EmailAddress == dto.Username && !x.IsDeleted);

            if (customer == null)
                return ServiceResponse<LoginResponseDTO>.Fail("The username and email do not match");

            if (customer.MemberShip == Customer.Status_MemberShip.Passive)
                return ServiceResponse<LoginResponseDTO>.Fail("Your membership is suspended or passive.");

            if (dto.Password != "123456")
                return ServiceResponse<LoginResponseDTO>.Fail("The username or password is incorrect");

            //Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, customer.Id.ToString()),
                new Claim(ClaimTypes.Email,customer.EmailAddress),
                new Claim(ClaimTypes.Role,"Customer")
            };

            // Key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Token:SecurityKey"]!));

            // Credentials
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Expire
            var expireDate = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Token:Expiration"]));

            // Token
            var token = new JwtSecurityToken(
                issuer: _configuration["Token:Issuer"],
                audience: _configuration["Token:Audience"],
                claims: claims,
                expires: expireDate,
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            // Response DTO
            var response = new LoginResponseDTO
            {
                Token = tokenString,
                Expiration = expireDate,
                Username = customer.EmailAddress,
                Role = "Customer"
            };

            return ServiceResponse<LoginResponseDTO>.Success(response, "Login successful.");
        }

        public async Task<ServiceResponse<Guid>> UpdateCustomerAsync(Guid id, UpdateCustomerDTO customer)
        {
            var updateCustomer = await _unit.CustomerUOW.GetByIdAsync(id);

            if (updateCustomer == null || updateCustomer.IsDeleted)
                return ServiceResponse<Guid>.Fail("Customer not found.");

            _mapper.Map(customer, updateCustomer);
            if (customer.BirthDate.HasValue)
                updateCustomer.BirthDate = customer.BirthDate.Value.Date;

            updateCustomer.UpdatedAt = DateTime.UtcNow;

            await _unit.SaveChangesAsync();

            return ServiceResponse<Guid>.Success(id, "Customer updated.");
        }

        public async Task<ServiceResponse<Guid>> UpdateOrderAsync(UpdateOrderDTO order)
        {
            var updateOrder = await _unit.OrderUOW.GetByIdAsync(order.OrderId);

            if (updateOrder == null || updateOrder.IsDeleted)
                return ServiceResponse<Guid>.Fail("Order not found.");

            updateOrder.OrderStatus = order.newStatus;
            updateOrder.UpdatedAt = DateTime.UtcNow;

            await _unit.SaveChangesAsync();

            return ServiceResponse<Guid>.Success(updateOrder.Id, "Order updated.");
        }

        public async Task<ServiceResponse<Guid>> UpdateProductAsync(Guid id, UpdateProductDTO product)
        {
            var updateproduct = await _unit.ProductUOW.GetByIdAsync(id);

            if (updateproduct == null || updateproduct.IsDeleted)
                return ServiceResponse<Guid>.Fail("Product not found.");

            _mapper.Map(product, updateproduct);

            updateproduct.UpdatedAt = DateTime.UtcNow;

            await _unit.SaveChangesAsync();

            return ServiceResponse<Guid>.Success(updateproduct.Id, "Product updated.");
        }
    }
}
