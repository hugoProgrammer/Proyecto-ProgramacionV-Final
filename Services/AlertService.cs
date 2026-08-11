using System;
using System.Threading.Tasks;

namespace AppProyecto.Services
{
    public enum TipoAlerta
    {
        Info,
        Exito,
        Error,
        Confirmacion
    }

    public class AlertaModel
    {
        public string Titulo { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
        public TipoAlerta Tipo { get; set; } = TipoAlerta.Info;
    }

    public class AlertService
    {
        public event Action<AlertaModel>? OnMostrar;
        public event Action? OnOcultar;

        private TaskCompletionSource<bool>? confirmacionTcs;

        public void MostrarInfo(string mensaje, string titulo = "Información")
        {
            OnMostrar?.Invoke(new AlertaModel { Titulo = titulo, Mensaje = mensaje, Tipo = TipoAlerta.Info });
        }

        public void MostrarExito(string mensaje, string titulo = "Éxito")
        {
            OnMostrar?.Invoke(new AlertaModel { Titulo = titulo, Mensaje = mensaje, Tipo = TipoAlerta.Exito });
        }

        public void MostrarError(string mensaje, string titulo = "Error")
        {
            OnMostrar?.Invoke(new AlertaModel { Titulo = titulo, Mensaje = mensaje, Tipo = TipoAlerta.Error });
        }

        // Muestra un modal de confirmación y espera la respuesta del usuario (Aceptar/Cancelar)
        public Task<bool> ConfirmarAsync(string mensaje, string titulo = "Confirmar")
        {
            confirmacionTcs = new TaskCompletionSource<bool>();

            OnMostrar?.Invoke(new AlertaModel { Titulo = titulo, Mensaje = mensaje, Tipo = TipoAlerta.Confirmacion });

            return confirmacionTcs.Task;
        }

        // Llamado internamente por AlertContainer cuando el usuario responde
        public void Responder(bool resultado)
        {
            confirmacionTcs?.TrySetResult(resultado);
            confirmacionTcs = null;
            OnOcultar?.Invoke();
        }

        public void Cerrar()
        {
            OnOcultar?.Invoke();
        }
    }
}
