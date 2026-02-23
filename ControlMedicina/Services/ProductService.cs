// Services/ProductService.cs
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ControlMedicina.Models;
using Blazored.LocalStorage;

namespace ControlMedicina.Services;

public class ProductService
{
    private readonly ILocalStorageService _localStorage;
    private List<Producto> _productos = new();
    private List<RegistroToma> _registrosToma = new();

    public ProductService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public async Task CargarDatosAsync()
    {
        var savedProductos = await _localStorage.GetItemAsync<List<Producto>>("productos");
        if (savedProductos != null && savedProductos.Count > 0)
        {
            _productos = savedProductos;
        }
        else
        {
            _productos = new List<Producto>
            {
                new Producto 
                { 
                    Id = Guid.NewGuid(), 
                    Nombre = "Vitamina/Pastilla", 
                    Tipo = TipoProducto.Pastilla, 
                    ColorHex = "#ff6b6b", 
                    FrecuenciaDias = 2, 
                    FechaInicio = DateTime.Today 
                },
                new Producto 
                { 
                    Id = Guid.NewGuid(), 
                    Nombre = "Shampoo Anticaspa", 
                    Tipo = TipoProducto.Shampoo, 
                    ColorHex = "#4ecdc4", 
                    FrecuenciaDias = 1, 
                    FechaInicio = DateTime.Today 
                }
            };
            await GuardarProductosAsync();
        }

        var savedRegistros = await _localStorage.GetItemAsync<List<RegistroToma>>("registros");
        if (savedRegistros != null)
        {
            _registrosToma = savedRegistros;
        }
    }

    private async Task GuardarProductosAsync() => await _localStorage.SetItemAsync("productos", _productos);
    private async Task GuardarRegistrosAsync() => await _localStorage.SetItemAsync("registros", _registrosToma);

    public IEnumerable<Producto> ObtenerProductos() => _productos;
    
    public IEnumerable<RegistroToma> ObtenerRegistros() => _registrosToma;

    public async Task AgregarProductoAsync(Producto producto)
    {
        if (producto.Id == Guid.Empty)
        {
            producto.Id = Guid.NewGuid();
        }
        if (producto.FechaInicio == default)
        {
            producto.FechaInicio = DateTime.Today;
        }
        _productos.Add(producto);
        await GuardarProductosAsync();
    }

    public async Task ActualizarProductoAsync(Producto productoEditado)
    {
        var index = _productos.FindIndex(p => p.Id == productoEditado.Id);
        if (index != -1)
        {
            _productos[index] = productoEditado;
            await GuardarProductosAsync();
        }
    }

    public async Task EliminarProductoAsync(Guid id)
    {
        var producto = _productos.Find(p => p.Id == id);
        if (producto != null)
        {
            _productos.Remove(producto);
            await GuardarProductosAsync();
        }
    }

    public async Task RegistrarTomaAsync(Guid productoId, DateTime? fechaToma = null)
    {
        _registrosToma.Add(new RegistroToma
        {
            Id = Guid.NewGuid(),
            ProductoId = productoId,
            Fecha = fechaToma ?? DateTime.Now
        });
        await GuardarRegistrosAsync();
    }

    public bool TocaHoy(Producto p)
    {
        return TocaEnFecha(p, DateTime.Today);
    }

    public bool TocaEnFecha(Producto p, DateTime fecha)
    {
        int diasTranscurridos = (fecha.Date - p.FechaInicio.Date).Days;
        if (diasTranscurridos < 0) return false;
        return diasTranscurridos % p.FrecuenciaDias == 0;
    }
}
