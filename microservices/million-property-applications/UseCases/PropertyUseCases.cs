using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using million_property_applications.DTO;
using million_property_applications.Models;
using million_property_domain.Entities;
using million_property_domain.IRepositories;
using million_property_domain.Services;
using million_property_domain.ValueObjects;
using million_property_infrastructure.Repositories;

namespace million_property_applications.UseCases
{
    public sealed class PropertyUseCases
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IOwnerRepository _ownerRepository;
        private readonly PropertyService _service;

        public PropertyUseCases(IPropertyRepository? propertyRepository = null, IOwnerRepository? ownerRepository = null)
        {
            _propertyRepository = propertyRepository ?? new PropertyRepository();
            _ownerRepository = ownerRepository ?? new OwnerRepository();
            _service = new PropertyService(_propertyRepository, _ownerRepository);
        }

        // Obtener todas las propiedades
        public async Task<Response<List<PropertyDTO>>> GetAllByOwnerAsync(Guid ownerId, CancellationToken ct = default)
        {
            try
            {
                var ownerIdObj = new OwnerId(ownerId);
                var properties = await _service.ListAsync(new PropertyFilters(OwnerId: ownerIdObj), ct: ct);
                var dtos = properties.Select(MapToDto).ToList();

                return new Response<List<PropertyDTO>>(dtos)
                {
                    Succeeded = true,
                    Message = "Propiedades obtenidas correctamente."
                };
            }
            catch (Exception ex)
            {
                // Regresamos un Response fallido con el mensaje del error
                return new Response<List<PropertyDTO>>()
                {
                    Succeeded = false,
                    Message = ex.Message,
                    Errors = new[] { ex.GetType().Name }
                };
            }
        }
        public async Task<Response<PropertyDTO>> CreateAsync(PropertyDTO propertyRequest, CancellationToken ct = default)
        {
            if (propertyRequest is null)
                throw new ArgumentNullException(nameof(propertyRequest));
                
            try
            {
                var created = await _service.CreateAsync(
                    name: propertyRequest.Name,
                    address: propertyRequest.Address,
                    price: new Money(propertyRequest.Price, propertyRequest.Currency),
                    codeInternal: propertyRequest.CodeInternal,
                    year: propertyRequest.Year,
                    ownerId: new OwnerId(propertyRequest.OwnerId),
                    ct: ct);

                var dto = MapToDto(created);
                var response = new Response<PropertyDTO>(dto)
                {
                    Succeeded = true,
                    Message = "Property creado correctamente."
                };
                return response;
            }
            catch (Exception ex)
            {
                // Regresamos un Response fallido con el mensaje del error
                return new Response<PropertyDTO>()
                {
                    Succeeded = false,
                    Message = ex.Message,
                    Errors = new[] { ex.GetType().Name }
                };
            }
        }

        public async Task<Response<PropertyDTO>> AddImagesAsync(Guid propertyId, List<PropertyImageDTO> images, CancellationToken ct = default)
        {
            if (images is null || images.Count == 0)
                throw new ArgumentNullException(nameof(images));

            try
            {
                var propertyIdObj = new PropertyId(propertyId);
                var items = images.Select(i => (File: i.File, Enabled: i.Enabled)).ToList();

                var property = await _service.AddImagesAsync(propertyIdObj, items, ct);

                var dto = MapToDto(property);
                var response = new Response<PropertyDTO>(dto)
                {
                    Succeeded = true,
                    Message = "Imágenes agregadas correctamente."
                };
                return response;
            }
            catch (Exception ex)
            {
                // Regresamos un Response fallido con el mensaje del error
                return new Response<PropertyDTO>()
                {
                    Succeeded = false,
                    Message = ex.Message,
                    Errors = new[] { ex.GetType().Name }
                };
            }
        }

        public async Task<Response<List<PropertyDTO>>> SearchAsync(
            string? name = null,
            string? address = null,
            string? codeInternal = null,
            int? year = null,
            int? yearFrom = null,
            int? yearTo = null,
            decimal? priceMin = null,
            decimal? priceMax = null,
            Guid? ownerId = null,
            int? skip = null,
            int? take = null,
            CancellationToken ct = default)
        {
            try
            {
                // Normalizar año exacto a rango
                if (year.HasValue)
                {
                    yearFrom ??= year.Value;
                    yearTo ??= year.Value;
                }

                var filters = new PropertyFilters(
                    NameContains: name,
                    AddressContains: address,
                    CodeInternal: codeInternal,
                    YearFrom: yearFrom,
                    YearTo: yearTo,
                    PriceMin: priceMin,
                    PriceMax: priceMax,
                    OwnerId: ownerId.HasValue ? new OwnerId(ownerId.Value) : (OwnerId?)null
                );

                var list = await _service.ListAsync(filters, skip, take, ct);
                var dtos = list.Select(MapToDto).ToList();

                return new Response<List<PropertyDTO>>(dtos)
                {
                    Succeeded = true,
                    Message = "Propiedades filtradas obtenidas correctamente."
                };
            }
            catch (Exception ex)
            {
                return new Response<List<PropertyDTO>>()
                {
                    Succeeded = false,
                    Message = ex.Message,
                    Errors = new[] { ex.GetType().Name }
                };
            }
        }

        public async Task<Response<PropertyDTO>> ChangePriceAsync(Guid propertyId, decimal price, string currency, CancellationToken ct = default)
        {
            try
            {
                var propertyIdObj = new PropertyId(propertyId);
                var money = new Money(price, currency);

                var property = await _service.ChangePriceAsync(propertyIdObj, money, ct);

                var dto = MapToDto(property);
                return new Response<PropertyDTO>(dto)
                {
                    Succeeded = true,
                    Message = "Precio actualizado correctamente."
                };
            }
            catch (Exception ex)
            {
                return new Response<PropertyDTO>()
                {
                    Succeeded = false,
                    Message = ex.Message,
                    Errors = new[] { ex.GetType().Name }
                };
            }
        }

        public async Task<Response<PropertyDTO>> UpdateAsync(
            Guid propertyId,
            string? name,
            string? address,
            int? year,
            Guid? ownerId,
            string? codeInternal,
            decimal? price,
            string? currency,
            CancellationToken ct = default)
        {
            try
            {
                var propertyIdObj = new PropertyId(propertyId);

                // Opcional: cambiar precio si viene informado completamente
                if (price.HasValue && !string.IsNullOrWhiteSpace(currency))
                {
                    await _service.ChangePriceAsync(propertyIdObj, new Money(price.Value, currency!), ct);
                }

                var newOwner = ownerId.HasValue ? new OwnerId(ownerId.Value) : (OwnerId?)null;

                var property = await _service.UpdateAsync(
                    propertyId: propertyIdObj,
                    name: name,
                    address: address,
                    year: year,
                    newOwnerId: newOwner,
                    codeInternal: codeInternal,
                    ct: ct);

                var dto = MapToDto(property);
                return new Response<PropertyDTO>(dto)
                {
                    Succeeded = true,
                    Message = "Property actualizada correctamente."
                };
            }
            catch (Exception ex)
            {
                return new Response<PropertyDTO>()
                {
                    Succeeded = false,
                    Message = ex.Message,
                    Errors = new[] { ex.GetType().Name }
                };
            }
        }

        private static PropertyDTO MapToDto(Property p)
        {
            var images = p.Images.Select(i => new PropertyImageDTO(
                Id: i.Id.Value,
                File: i.File,
                Enabled: i.Enabled
            )).ToList();

            return new PropertyDTO(
                Id: p.Id.Value,
                Name: p.Name,
                Address: p.Address,
                Price: p.Price.Amount,
                Currency: p.Price.Currency,
                CodeInternal: p.CodeInternal,
                Year: p.Year,
                OwnerId: p.OwnerId.Value,
                Images: images
            );
        }
    }
}
