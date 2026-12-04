using AutoMapper;
using C3.Core.DTOs;
using C3.Core.Entities;

namespace C3.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreatePrendaDto, Prenda>();
        CreateMap<CreateClienteDto, Cliente>();
        CreateMap<CreatePedidoDto, Pedido>();
        CreateMap<CreateEnvioDto, Envio>();
        CreateMap<CreateLineaPedidoDto, LineaPedido>();
    }
}