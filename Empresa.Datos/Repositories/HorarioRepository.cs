using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Empresa.Entidades;
using Empresa.Datos.Models;

namespace Empresa.Datos.Repositories
{
    public class HorarioRepository
    {
        private readonly DataStore _dataStore;

        public HorarioRepository(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<Horario> ObtenerPorEmpresa(int empresaId)
        {
            return _dataStore.Horarios.Where(h => h.EmpresaId == empresaId).ToList();
        }

        public Horario Agregar(Horario horario)
        {
            horario.IdHorario = _dataStore.Horarios.Count + 1;
            _dataStore.Horarios.Add(horario);
            return horario;
        }

        public bool EliminarPorEmpresa(int empresaId)
        {
            var horarios = ObtenerPorEmpresa(empresaId);
            foreach (var horario in horarios)
            {
                _dataStore.Horarios.Remove(horario);
            }
            return true;
        }
    }
}
