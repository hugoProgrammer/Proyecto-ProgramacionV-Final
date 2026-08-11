using AppGestionClientes.Servicio.Cliente;
using System;
using System.Collections.Generic;
using System.Text;
namespace AppProyecto.Services
{
    public class ClienteService
    {
        private List<Cliente>clientes= new();
        private int SiguienteId = 1;
        public ClienteService()
        {
            Agregar(new Cliente
            {
                Nombre = "Pedro Picapiedra Gutierrez",
                correo = "PedroPicapiedra@hotmail.com",
                Telefono = "23456789",
                Cedula = "123456789",
            });

            Agregar(new Cliente
            {
                Nombre = "Sancho Panza Santamaria",
                correo = "sanchoPanza@hotmail.com",
                Telefono = "12345678",
                Cedula = "987654321",
            });

            Agregar(new Cliente
            {
                Nombre = "Juan Perez Perez",
                correo = "juanPerez@hotmail.com",
                Telefono = "34567890",
                Cedula = "112233445",
            });


        }

        public void Agregar(Cliente cliente) 
        {
            cliente.Id = SiguienteId++;
            clientes.Add(cliente);
        }

        public List<Cliente>ObtenerTodos() 
        {
            return clientes;

        }

        public Cliente? ObtenerPorId(int Id) 
        {
            return clientes.FirstOrDefault(c => c.Id == Id);
        }

        public Cliente? ObtenerPorCedula(string cedula)
        {
            return clientes.FirstOrDefault(c => c.Cedula == cedula);
        }

        public void Actualizar(Cliente cliente)
        {

            var existente = ObtenerPorId(cliente.Id);
            if (existente is null) return;

            existente.Nombre = cliente.Nombre;
            existente.correo = cliente.correo;
            existente.Telefono = cliente.Telefono;
            existente.Cedula = cliente.Cedula;
        }

        public void Eliminar(int Id) 
        {
            var existente = ObtenerPorId(Id);
            if (existente is not null)
            {
                clientes.Remove(existente);
            }
        }

        public List<Cliente> Buscar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return ObtenerTodos();

            texto = texto.ToLower();
            return clientes
                .Where(c => c.Nombre.ToLower().Contains(texto) || c.Cedula.Contains(texto))
                .ToList();
        }

    }
}
