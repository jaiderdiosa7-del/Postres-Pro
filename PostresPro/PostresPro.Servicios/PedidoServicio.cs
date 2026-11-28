using System;
using System.Collections.Generic;
using System.Linq;
using PostresPro.Datos.Repositorios;
using PostresPro.Modelos;

namespace PostresPro.Servicios
{
    public class PedidoServicio
    {
        private PedidoRepositorio repositorio = new PedidoRepositorio();
        private ClienteServicio servicioClientes = new ClienteServicio();

        public string? Agregar(Pedido pedido)
        {
            var cliente = servicioClientes.Listar()
                .FirstOrDefault(c => c.Id == pedido.ClienteId);

            if (cliente == null || !cliente.Activo)
            {
                return "El cliente seleccionado no existe o está inactivo.";
            }

            if (pedido.Estado != "Pendiente")
            {
                return "Un pedido nuevo debe iniciar en estado Pendiente.";
            }

            if (string.IsNullOrWhiteSpace(pedido.NombrePostre))
            {
                return "El nombre del postre es obligatorio.";
            }

            if (string.IsNullOrWhiteSpace(pedido.Descripcion))
            {
                return "La descripción del pedido es obligatoria.";
            }

            if (pedido.Cantidad <= 0)
            {
                return "La cantidad debe ser mayor que cero.";
            }

            if (pedido.PrecioUnitario <= 0)
            {
                return "El precio debe ser mayor que cero.";
            }

            pedido.Total = pedido.Cantidad * pedido.PrecioUnitario;

            repositorio.Agregar(pedido);

            return null;
        }

        public List<Pedido> Listar()
        {
            return repositorio.Listar();
        }

        public Pedido? Buscar(int id)
        {
            return repositorio.Buscar(id);
        }

        public string? Actualizar(Pedido pedido)
        {
            var cliente = servicioClientes.Listar()
                .FirstOrDefault(c => c.Id == pedido.ClienteId);

            if (cliente == null || !cliente.Activo)
            {
                return "El cliente seleccionado no existe o está inactivo.";
            }

            if (pedido.Estado != "Pendiente" &&
                pedido.Estado != "En preparación" &&
                pedido.Estado != "Entregado")
            {
                return "El estado seleccionado no es válido.";
            }

            if (string.IsNullOrWhiteSpace(pedido.NombrePostre))
            {
                return "El nombre del postre es obligatorio.";
            }

            if (string.IsNullOrWhiteSpace(pedido.Descripcion))
            {
                return "La descripción del pedido es obligatoria.";
            }

            if (pedido.Cantidad <= 0)
            {
                return "La cantidad debe ser mayor que cero.";
            }

            if (pedido.PrecioUnitario <= 0)
            {
                return "El precio debe ser mayor que cero.";
            }

            pedido.Total = pedido.Cantidad * pedido.PrecioUnitario;

            repositorio.Actualizar(pedido);

            return null;
        }

        public void Eliminar(int id)
        {
            repositorio.Eliminar(id);
        }

        public int TotalPedidos()
        {
            return repositorio.Listar().Count;
        }

        public int ContarPorEstado(string estado)
        {
            return repositorio.Listar()
                .Count(p => p.Estado == estado);
        }

        public decimal TotalVentas()
        {
            return repositorio.Listar()
                .Where(p => p.Estado == "Entregado")
                .Sum(p => p.Total);
        }
    }
}