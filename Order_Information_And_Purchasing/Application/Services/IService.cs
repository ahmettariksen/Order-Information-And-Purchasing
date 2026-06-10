using AutoMapper;
using Order_Information_And_Purchasing.Application.DTO.AuthDTO;
using Order_Information_And_Purchasing.Application.DTO.CustomerDTO;
using Order_Information_And_Purchasing.Application.DTO.OrderDetailDTO;
using Order_Information_And_Purchasing.Application.DTO.OrderDTO;
using Order_Information_And_Purchasing.Application.DTO.ProductDTO;
using Order_Information_And_Purchasing.Common;
using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Application.Services
{
    public interface IService
    {
        //===============
        //**CUSTOMER**
        //===============
        Task<ServiceResponse<Guid>>CreateCustomerAsync(CreateCustomerDTO customer);
        Task<ServiceResponse<List<ResponseCustomerDTO>>> GetAllCustomersAsync();
        Task<ServiceResponse<ResponseCustomerDTO>> GetCustomerByIdAsync(Guid id);
        Task<ServiceResponse<Guid>> UpdateCustomerAsync(Guid id, UpdateCustomerDTO customer);
        Task<ServiceResponse<List<ResponseCustomerDTO>>> GetPagedCustomersAsync(int pageNumber = 1, int pageSize = 10);
        Task<ServiceResponse<Guid>> DeleteCustomerAsync(Guid id);

        //===============
        //**ORDER**
        //===============
        Task<ServiceResponse<Guid>> CreateOrderAsync(CreateOrderDTO order);
        Task<ServiceResponse<List<ResponseOrderDTO>>> GetPagedOrdersWithDetailAsync(int pageNumber = 1, int size = 10);
        Task<ServiceResponse<List<ResponseOrderDTO>>> GetOrdersWithDetailAsync();
        Task<ServiceResponse<ResponseOrderDTO>> GetOrderByIdAsync(Guid id);
        Task<ServiceResponse<Guid>> UpdateOrderAsync(UpdateOrderDTO order);
        Task<ServiceResponse<Guid>> DeleteOrderAsync(Guid id);

        //===============
        //**PRODUCT**
        //===============
        Task<ServiceResponse<Guid>> CreateProductAsync(CreateProductDTO product);
        Task<ServiceResponse<List<ResponseProductDTO>>> GetAllProductsAsync();
        Task<ServiceResponse<List<ResponseProductDTO>>> GetPagedProductsAsync(int pageNumber = 1, int size = 10);
        Task<ServiceResponse<ResponseProductDTO>> GetProductByIdAsync(Guid id);
        Task<ServiceResponse<Guid>> UpdateProductAsync(Guid id, UpdateProductDTO product);
        Task<ServiceResponse<Guid>> DeleteProductAsync(Guid id);

        //===============
        //**AUTH**
        //===============
        Task<ServiceResponse<LoginResponseDTO>> LoginAsync(LoginRequestDTO dto);
    }
}
