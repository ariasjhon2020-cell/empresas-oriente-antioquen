using Empresa.Datos.Models;
using Empresa.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Empresa.Datos.Repositories
{
    public class UsuarioRepository
    {
        private readonly DataStore _dataStore;

        public UsuarioRepository(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<Usuario> ObtenerUsuarios()
        {
            return _dataStore.Usuarios;
        }

        public void AgregarUsuario(Usuario usuario)
        {
            _dataStore.Usuarios.Add(usuario);
        }

        public Usuario? ObtenerUsuarioPorCorreo(string correo)
        {
            if (string.IsNullOrEmpty(correo))
                return null;

            return ObtenerUsuarios().FirstOrDefault(u =>
                u.Correo.Trim().Equals(
                    correo.Trim(),
                    StringComparison.OrdinalIgnoreCase
                ));
        }

        public Usuario? ObtenerUsuarioPorId(int id)
        {
            return ObtenerUsuarios()
                .FirstOrDefault(u => u.IdUsuario == id);
        }

        public void GuardarCambios(List<Usuario> usuariosActualizados)
        {
            _dataStore.Usuarios = usuariosActualizados;
        }
    }
}